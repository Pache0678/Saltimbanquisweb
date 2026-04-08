using MongoDB.Driver;
using HopGalaxy.Api.Models;
using System.Text.Json;
using MongoDB.Bson;

namespace HopGalaxy.Api.Services;

public class MigrationService
{
    private readonly MongoDbService _mongo;
    private readonly StorageService _storage;
    private readonly ILogger<MigrationService> _logger;

    public MigrationService(MongoDbService mongo, StorageService storage, ILogger<MigrationService> logger)
    {
        _mongo = mongo;
        _storage = storage;
        _logger = logger;
    }

    public async Task MigrateAsync()
    {
        try
        {
            if (!_mongo.IsConnected)
            {
                _logger.LogWarning("MongoDB not connected. Skipping migration.");
                return;
            }

            _logger.LogInformation("Starting data migration from JSON to MongoDB...");

            // Migrate Users
            var users = await _storage.GetDataAsync(d => d.Users);
            if (users.Any())
            {
                try
                {
                    var userCount = await _mongo.Users!.CountDocumentsAsync(new BsonDocument());
                    if (userCount == 0)
                    {
                        _logger.LogInformation("Migrating {Count} users...", users.Count);
                        await _mongo.Users!.InsertManyAsync(users);
                    }
                }
                catch (TimeoutException tex)
                {
                    _logger.LogWarning(tex, "Timeout while migrating users. Skipping users migration.");
                }
                catch (MongoConnectionException mce)
                {
                    _logger.LogWarning(mce, "MongoDB connection error while migrating users. Skipping users migration.");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Unexpected error while migrating users. Skipping users migration.");
                }
            }

            // Migrate Bookings
            var bookings = await _storage.GetDataAsync(d => d.Bookings);
            if (bookings.Any())
            {
                try
                {
                    var bookingCount = await _mongo.Bookings!.CountDocumentsAsync(new BsonDocument());
                    if (bookingCount == 0)
                    {
                        _logger.LogInformation("Migrating {Count} bookings...", bookings.Count);
                        var mongoBookings = bookings.Select(b => new Booking
                        {
                            UserEmail = b.UserEmail,
                            CreatedAt = b.CreatedAt,
                            Details = BsonDocument.Parse(b.Details.GetRawText())
                        }).ToList();
                        await _mongo.Bookings!.InsertManyAsync(mongoBookings);
                    }
                }
                catch (TimeoutException tex)
                {
                    _logger.LogWarning(tex, "Timeout while migrating bookings. Skipping bookings migration.");
                }
                catch (MongoConnectionException mce)
                {
                    _logger.LogWarning(mce, "MongoDB connection error while migrating bookings. Skipping bookings migration.");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Unexpected error while migrating bookings. Skipping bookings migration.");
                }
            }

            // Migrate Consents
            var consents = await _storage.GetDataAsync(d => d.Consents);
        if (consents.Any())
        {
            try
            {
                var consentCount = await _mongo.Consents!.CountDocumentsAsync(new BsonDocument());
                if (consentCount == 0)
                {
                    _logger.LogInformation("Migrating {Count} consents...", consents.Count);
                    await _mongo.Consents!.InsertManyAsync(consents);
                }
            }
            catch (TimeoutException tex)
            {
                _logger.LogWarning(tex, "Timeout while migrating consents. Skipping consents migration.");
            }
            catch (MongoConnectionException mce)
            {
                _logger.LogWarning(mce, "MongoDB connection error while migrating consents. Skipping consents migration.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unexpected error while migrating consents. Skipping consents migration.");
            }
        }

            // Seed initial Centers/Tarifas if empty
            await SeedInitialDataAsync();

            // Create Indexes
            await CreateIndexesAsync();

            _logger.LogInformation("Migration completed successfully.");
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "MongoDB connection timeout during migration. Using local storage fallback.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error during migration. Application will continue with limited functionality.");
        }
    }

    private async Task SeedInitialDataAsync()
    {
        try
        {
            if (!_mongo.IsConnected)
            {
                _logger.LogWarning("MongoDB not connected. Skipping seeding initial data.");
                return;
            }

            try
            {
                if (await _mongo.Centers!.CountDocumentsAsync(new BsonDocument()) == 0)
                {
                    _logger.LogInformation("Seeding initial center data...");
                    var centers = new List<Center>
                    {
                        new Center { 
                            Name = "Saltimbanquis club Barajas", 
                            Slug = "barajas", 
                            Address = "Calle Campezo, 3 (Local 6), 28022 Madrid",
                            Phone = "666 06 85 96",
                            Email = "barajas@saltimbanquisclub.com",
                            DefaultCapacity = 50,
                            Schedules = new List<ScheduleRow> {
                                new ScheduleRow { Day = "Lunes - Jueves", Hours = "16:00 - 21:00" },
                                new ScheduleRow { Day = "Viernes", Hours = "16:00 - 22:00" },
                                new ScheduleRow { Day = "Sábado", Hours = "11:00 - 22:00" },
                                new ScheduleRow { Day = "Domingo", Hours = "11:00 - 21:00" }
                            }
                        },
                        new Center { 
                            Name = "Saltimbanquis club Boadilla", 
                            Slug = "boadilla", 
                            Address = "Crta. de Majadahonda, 50, C.C. El Palacio, 28660 Madrid",
                            Phone = "630 69 06 19",
                            Email = "info@saltimbanquisclub.com",
                            DefaultCapacity = 40,
                            Schedules = new List<ScheduleRow> {
                                new ScheduleRow { Day = "Lunes - Jueves", Hours = "16:00 - 20:30" },
                                new ScheduleRow { Day = "Viernes", Hours = "16:00 - 21:30" },
                                new ScheduleRow { Day = "Sábado", Hours = "11:00 - 21:30" },
                                new ScheduleRow { Day = "Domingo", Hours = "11:00 - 20:30" }
                            }
                        }
                    };
                    await _mongo.Centers!.InsertManyAsync(centers);
                }
            }
            catch (TimeoutException tex)
            {
                _logger.LogWarning(tex, "Timeout while seeding centers. Skipping centers seeding.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error seeding centers.");
            }

            var existingTarifas = await _mongo.Tarifas!.Find(_ => true).ToListAsync();
            var tarifasToSeed = new List<Tarifa>
            {
                // Juego libre
                new Tarifa { Name = "Bebé", Category = "juego", Who = "Hasta 2 años", Price = 0, Note = "Acompañado de adulto", Image = "assets/tarifa_bebe.png" },
                new Tarifa { Name = "Infantil", Category = "juego", Who = "3 – 12 años", Price = 8, Unit = "€/hora", Note = "Calcetines incluidos", Image = "assets/tarifa_infantil.png" },
                new Tarifa { Name = "Junior/Adulto", Category = "juego", Who = "13+ años", Price = 10, Unit = "€/hora", Note = "Calcetines incluidos", IsFeatured = true, FeaturedTag = "Más popular", Image = "assets/tarifa_junior.png" },
                // Cumpleaños
                new Tarifa { Name = "Pack Básico", Category = "cumple", Who = "Hasta 10 niños", Price = 150, Note = "1h trampolín + sala + tarta", Image = "assets/servicio_cumpleanos.png", BasePeopleCount = 10, ExtraPrice = 15, IsPack = true, MinQuantity = 10 },
                new Tarifa { Name = "Pack Premium", Category = "cumple", Who = "Hasta 15 niños", Price = 220, Note = "2h trampolín + sala + catering", IsFeatured = true, FeaturedTag = "Recomendado", Image = "assets/servicio_cumpleanos.png", BasePeopleCount = 15, ExtraPrice = 18, IsPack = true, MinQuantity = 15 },
                // Excursiones
                new Tarifa { Name = "Grupo Escolar", Category = "excursion", Who = "Mínimo 20 alumnos", Price = 7, Unit = "€/niño", Note = "Monitor incluido", Image = "assets/servicio_excursiones.png", BasePeopleCount = 0, ExtraPrice = 7, IsPack = true, MinQuantity = 20 },
                new Tarifa { Name = "Grupo Premium", Category = "excursion", Who = "Mínimo 30 personas", Price = 9, Unit = "€/pers.", Note = "Monitor + Snack", IsFeatured = true, FeaturedTag = "Destacado", Image = "assets/servicio_excursiones.png", BasePeopleCount = 0, ExtraPrice = 9, IsPack = true, MinQuantity = 30 },
                // Fiesta privada
                new Tarifa { Name = "Alquiler Privado", Category = "excursion", Who = "Parque en exclusiva", Price = 290, Unit = "€ (Desde)", Note = "Consultar disponibilidad", IsFeatured = true, FeaturedTag = "Exclusivo", Image = "assets/servicio_fiesta_privada.png", BasePeopleCount = 0, ExtraPrice = 0, IsPack = true, MinQuantity = 1 },
            };

            foreach (var defaultTarifa in tarifasToSeed)
            {
                if (defaultTarifa.Category == "cumple" || defaultTarifa.Category == "excursion")
                {
                    defaultTarifa.IsPack = true;
                    if (defaultTarifa.Category == "excursion") defaultTarifa.MinQuantity = 20;
                    else defaultTarifa.MinQuantity = 10;
                }

                var existing = existingTarifas.FirstOrDefault(t => t.Name == defaultTarifa.Name && t.Category == defaultTarifa.Category);
                if (existing != null)
                {
                    var updates = new List<UpdateDefinition<Tarifa>>();
                    
                    if (string.IsNullOrEmpty(existing.Image))
                        updates.Add(Builders<Tarifa>.Update.Set(t => t.Image, defaultTarifa.Image));
                    
                    if (!existing.IsPack && defaultTarifa.IsPack)
                        updates.Add(Builders<Tarifa>.Update.Set(t => t.IsPack, true));
                    
                    if (existing.MinQuantity == 0 || (existing.MinQuantity == 1 && defaultTarifa.MinQuantity > 1))
                        updates.Add(Builders<Tarifa>.Update.Set(t => t.MinQuantity, defaultTarifa.MinQuantity));

                    if (updates.Any())
                    {
                        var combinedUpdate = Builders<Tarifa>.Update.Combine(updates);
                        await _mongo.Tarifas!.UpdateOneAsync(t => t.Id == existing.Id, combinedUpdate);
                        _logger.LogInformation("Updated metadata for {Name}", defaultTarifa.Name);
                    }
                }
                else
                {
                    await _mongo.Tarifas!.InsertOneAsync(defaultTarifa);
                }
            }

            if (await _mongo.Faqs!.CountDocumentsAsync(new BsonDocument()) == 0)
            {
                _logger.LogInformation("Seeding initial FAQs...");
                var faqsToSeed = new List<Faq>
                {
                    new Faq { Order = 1, Question = "¿Es necesario reservar con antelación?", Answer = "Para juego libre puedes venir directamente, aunque recomendamos reservar en fines de semana y festivos. Para cumpleaños, excursiones y fiestas privadas sí es obligatorio reservar con antelación." },
                    new Faq { Order = 2, Question = "¿Se necesitan calcetines especiales?", Answer = "Sí, es obligatorio usar calcetines antideslizantes específicos de trampolín por seguridad. Los puedes comprar en recepción si no los traes." },
                    new Faq { Order = 3, Question = "¿Hay límite de edad o peso?", Answer = "Los bebés menores de 2 años pueden acceder gratis acompañados de un adulto. No hay límite de peso, aunque algunas atracciones pueden tener restricciones específicas por seguridad." },
                    new Faq { Order = 4, Question = "¿Puedo traer comida o bebida?", Answer = "No se permite traer comida o bebida del exterior. Contamos con zona de cafetería y vending para tu comodidad." },
                    new Faq { Order = 5, Question = "¿Cómo organizo un cumpleaños?", Answer = "Contacta con nosotros por teléfono o email y te explicamos los packs disponibles. Necesitamos reservar la fecha con al menos una semana de antelación y confirmar el número de invitados." },
                    new Faq { Order = 6, Question = "¿Qué pasa si llego tarde a mi reserva?", Answer = "Si llegas tarde, el tiempo no se recupera. Te recomendamos llegar 15 minutos antes para registrarte y prepararte." },
                    new Faq { Order = 7, Question = "¿Hay parking disponible?", Answer = "En Boadilla puedes usar el parking del Centro Comercial El Palacio. En Barajas hay parking disponible en la zona de Calle Campezo." }
                };
                await _mongo.Faqs!.InsertManyAsync(faqsToSeed);
            }
        }
        catch (TimeoutException ex)
        {
            _logger.LogWarning(ex, "MongoDB connection timeout during seeding.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error seeding initial data.");
        }
    private async Task CreateIndexesAsync()
    {
        try
        {
            if (!_mongo.IsConnected) return;

            _logger.LogInformation("Creating database indexes...");

            // Users Index
            var userEmailIndexModel = new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Email),
                new CreateIndexOptions { Unique = true }
            );
            await _mongo.Users!.Indexes.CreateOneAsync(userEmailIndexModel);

            // Centers Index
            var centerSlugIndexModel = new CreateIndexModel<Center>(
                Builders<Center>.IndexKeys.Ascending(c => c.Slug),
                new CreateIndexOptions { Unique = true }
            );
            await _mongo.Centers!.Indexes.CreateOneAsync(centerSlugIndexModel);

            // Bookings Index
            var bookingEmailIndexModel = new CreateIndexModel<Booking>(
                Builders<Booking>.IndexKeys.Ascending(b => b.UserEmail)
            );
            await _mongo.Bookings!.Indexes.CreateOneAsync(bookingEmailIndexModel);

            // Tarifas Index
            var tarifaCategoryIndexModel = new CreateIndexModel<Tarifa>(
                Builders<Tarifa>.IndexKeys.Ascending(t => t.Category)
            );
            await _mongo.Tarifas!.Indexes.CreateOneAsync(tarifaCategoryIndexModel);

            _logger.LogInformation("Database indexes created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error creating database indexes. Some features might be slower but the application will continue.");
        }
    }
}

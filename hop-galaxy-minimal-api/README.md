# HopGalaxy Minimal API

API REST para HopGalaxy - Reservas y gestión de parques de trampolines.

## Requisitos

- .NET 10.0 SDK
- MongoDB 5.0+ o Docker
- Visual Studio Code / Visual Studio

## Configuración

### 1. MongoDB - Opción A: Usar Docker (Recomendado)

Si tienes Docker instalado, simplemente ejecuta:

```powershell
docker-compose up -d
```

Esto iniciará MongoDB en `localhost:27017` automáticamente.

### 2. MongoDB - Opción B: MongoDB Compass Local

Si ya tienes MongoDB instalado localmente:

1. Asegúrate de que el servicio MongoDB esté corriendo:
   ```powershell
   # Windows (Command Prompt como Admin)
   net start MongoDB
   
   # O si usas MongoDB como servicio
   Start-Service MongoDB
   ```

2. Verifica la conexión en MongoDB Compass: `mongodb://localhost:27017`

3. Si necesitas crear la base de datos manualmente en Compass:
   - Crear BD: `HopGalaxy`
   - Las colecciones se crearán automáticamente en la primera ejecución

### 3. Configuración de la API

El archivo `appsettings.json` contiene:
```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017"
  },
  "DatabaseName": "HopGalaxy"
}
```

Si MongoDB está en otro servidor, actualiza la conexión.

## Ejecución

```powershell
cd hop-galaxy-minimal-api
dotnet run
```

La API estará disponible en: `https://localhost:5001` / `http://localhost:5000`

Swagger UI: `http://localhost:5000/swagger`

## Endpoints Principales

### Autenticación
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Registro
- `GET /api/auth/profile/{email}` - Obtener perfil
- `POST /api/auth/profile` - Actualizar perfil
- `POST /api/auth/request-password-reset` - Recuperar contraseña

### Reservas
- `GET /api/bookings/{email}` - Obtener reservas del usuario
- `POST /api/bookings` - Crear reserva

### Datos Públicos
- `GET /api/centers` - Listar todos los centros
- `GET /api/centers/{slug}` - Obtener centro por slug
- `GET /api/tarifas` - Listar todas las tarifas
- `GET /api/tarifas/{category}` - Filtrar tarifas por categoría

### Admin CRUD
- `POST /api/admin/tarifas` - Crear tarifa
- `PUT /api/admin/tarifas/{id}` - Actualizar tarifa
- `DELETE /api/admin/tarifas/{id}` - Eliminar tarifa
- `PUT /api/admin/centers/{id}` - Actualizar centro

## Solución de Problemas

### MongoDB no se conecta

**Error:** "No se puede establecer una conexión... 10061"

**Soluciones:**

1. **Usar Docker (Más fácil):**
   ```powershell
   docker-compose up -d
   # Espera 10 segundos y luego
   dotnet run
   ```

2. **Verificar MongoDB local:**
   ```powershell
   # Verificar si MongoDB está corriendo
   Get-Process mongod
   
   # Si no está corriendo, iniciar el servicio
   net start MongoDB
   ```

3. **Verificar MongoDB Compass:**
   - Abre MongoDB Compass
   - Intenta conectar a `mongodb://localhost:27017`
   - Si conecta en Compass pero no en la API, revisa `appsettings.json`

4. **Cambiar puerto si está ocupado:**
   - Edita `appsettings.json`: `"mongodb://localhost:27018"`
   - Si usas Docker: `docker-compose.yml` puerto 27017→27018

### La API inicia pero MongoDB muestra warnings

**Esto es normal.** La API puede ejecutarse sin MongoDB:
- Los endpoints que requieren datos funcionarán con la BD vacía
- Los endpoints de lectura devolverán listas vacías
- Los endpoints de escritura fallarán gracefully

### MongoDB en el puerto incorrecto

Verifica que MongoDB está en el puerto correcto:

```powershell
# Buscar procesos MongoDB
netstat -ano | findstr :27017

# O usar MongoDB Compass para verificar
```

## Estructura del Proyecto

```
hop-galaxy-minimal-api/
├── Program.cs                 # Punto de entrada + Endpoints
├── Models/
│   └── DataModels.cs         # Modelos de datos (User, Booking, etc.)
├── Services/
│   ├── MongoDbService.cs     # Conexión a MongoDB
│   ├── MigrationService.cs   # Migración de datos
│   ├── EmailService.cs       # Envío de emails
│   ├── StorageService.cs     # Almacenamiento JSON local
│   └── GSBaseService.cs      # Servicio externo (no usado)
├── appsettings.json          # Configuración
└── HopGalaxy.Api.csproj      # Proyecto .NET
```

## Dependencias

- MongoDB.Driver
- Microsoft.AspNetCore.OpenApi
- Swashbuckle.AspNetCore

## CORS

Está configurado para aceptar requests desde:
- `http://localhost:4200` (Web)
- `http://localhost:4201` (Admin)

Cambiar en `appsettings.json` sección `App:FrontendUrl`

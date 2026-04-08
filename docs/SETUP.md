# 🚀 Setup - HopGalaxy Minimal API

## El Problema

La aplicación no puede conectarse a MongoDB en `localhost:27017`. Esto puede ser porque:

- MongoDB no está instalado
- El servicio MongoDB no está corriendo
- MongoDB está en otro puerto

## ✅ Las 3 Soluciones (Elige una)

### Opción 1️⃣: Docker (RECOMENDADO - Más Fácil)

**Requisito:** Tener Docker instalado

```powershell
# PowerShell
.\start-mongodb.ps1

# O Command Prompt
start-mongodb.bat

# O manual (desde la carpeta raíz)
docker-compose up -d
cd hop-galaxy-minimal-api
dotnet run
```

**Ventajas:**
- ✅ No necesitas instalar MongoDB
- ✅ MongoDB está completamente aislado
- ✅ Fácil de limpiar cuando termines

**Verificar que funciona:**
- MongoDB Compass: `mongodb://localhost:27017`
- API: `http://localhost:5000/swagger`

---

### Opción 2️⃣: MongoDB Local Instalado

Si ya tienes MongoDB instalado:

```powershell
# Verificar si está corriendo
Get-Process mongod

# Si no está corriendo, iniciar
net start MongoDB
# O si es servicio
Start-Service MongoDB

# Luego ejecutar la API
cd hop-galaxy-minimal-api
dotnet run
```

**Verificar MongoDB en Compass:**
- Conectar a: `mongodb://localhost:27017`
- Crear BD: `HopGalaxy` (si no existe)

---

### Opción 3️⃣: MongoDB en otro servidor

Editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://tu-servidor:27017"
  },
  "DatabaseName": "HopGalaxy"
}
```

Luego:

```powershell
cd hop-galaxy-minimal-api
dotnet run
```

---

## 🔍 Verificación

Después de iniciar, debería ver en la consola:

```
info: HopGalaxy.Api.Services.MongoDbService[0]
      Successfully connected to MongoDB at mongodb://localhost:27017
```

Si ves esto, ¡está funcionando! 🎉

**API disponible en:**
- Swagger UI: http://localhost:5000/swagger
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

---

## ⚠️ Si MongoDB no conecta (pero la API inicia igual)

La API tiene modo "fallback":

```
warn: HopGalaxy.Api.Services.MongoDbService[0]
      Failed to connect to MongoDB. Using fallback mode.
```

Esto significa:
- ✅ La API está corriendo
- ✅ Los endpoints públicos funcionan
- ❌ No puedes guardar/leer datos de la BD
- ❌ Los endpoints que requieren datos fallarán

**Solución:** Revisar que MongoDB esté en el puerto correcto o usar Docker.

---

## 📝 Logs útiles

### Ver logs de Docker MongoDB:
```powershell
docker logs hop_galaxy_mongodb
```

### Detener MongoDB:
```powershell
docker-compose down
```

### Ver si MongoDB está corriendo:
```powershell
docker ps | grep mongo
```

---

## 🎯 Quick Start (RECOMENDADO)

1. Abre PowerShell en la carpeta raíz del proyecto
2. Ejecuta:
   ```powershell
   .\start-mongodb.ps1
   ```
3. Espera a que diga "MongoDB está corriendo correctamente"
4. Abre http://localhost:5000/swagger

**¡Listo!** 🚀

---

## 📱 Contacto

Si tienes problemas:

1. Verifica que Docker está corriendo
2. Verifica que el puerto 27017 está disponible
3. Revisa los logs: `docker logs hop_galaxy_mongodb`
4. Intenta limpiar y reiniciar: `docker-compose down && docker-compose up -d`

# Hop Galaxy - Proyecto de Gestión de Reservas

Este proyecto es una plataforma completa para la gestión de centros de ocio Hop Galaxy, incluyendo reserva de juego libre, cumpleaños y excursiones.

## 🚀 Arquitectura del Proyecto

El sistema está dividido en módulos independientes y profesionales:

- **[hop-galaxy-minimal-api](./hop-galaxy-minimal-api/)**: API Backend desarrollada con .NET 8 (Minimal APIs). Gestiona la persistencia en MongoDB y la lógica de negocio.
- **[hop-galaxy-web](./hop-galaxy-web/)**: Portal principal para clientes desarrollado en Angular. Permite realizar reservas y gestionar el área personal.
- **[hop-galaxy-admin](./hop-galaxy-admin/)**: Panel de administración desarrollado en Angular para la gestión de centros, tarifas y FAQs.

## 📂 Organización de Carpetas

- `/docs`: Documentación detallada del proyecto (Setup, Cambios, Guías).
- `/scripts`: Scripts de automatización y ayuda al arranque.
- `/hop-galaxy-*`: Código fuente de los diferentes módulos.

## 🚦 Inicio Rápido

Para arrancar el entorno completo de desarrollo:

1. Abre una terminal de PowerShell en la raíz.
2. Ejecuta el script de arranque:
   ```powershell
   .\scripts\start-mongodb.ps1
   ```
3. La API estará disponible en `http://localhost:5050/swagger`.
4. Los frontends se pueden arrancar con `npm start` en sus respectivas carpetas.

---

Para más detalles, consulta [QUICKSTART.md](./docs/QUICKSTART.md) y [SETUP.md](./docs/SETUP.md).

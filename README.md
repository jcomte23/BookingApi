# Booking API 🏨

[![English](https://img.shields.io/badge/Language-English-blue)](README.en.md)

Booking API es una aplicación RESTful construida con **.NET 10**, diseñada para gestionar la reserva de habitaciones de un hotel. La API ofrece un CRUD completo de habitaciones, validaciones mediante Data Annotations y utiliza **PostgreSQL** como motor de base de datos a través de **Entity Framework Core**.

## Características Principales

- **CRUD de Habitaciones**: Crear, leer, actualizar y eliminar habitaciones.
- **Data Transfer Objects (DTOs)**: Desacoplamiento de la base de datos de los datos expuestos a los clientes.
- **Validaciones**: Atributos y Data Annotations para asegurar la integridad de la información (ej. límites de capacidad, nombres y precios válidos).
- **Entity Framework Core**: Code-First approach y herramientas de migración configuradas de manera local (manifiesto de .NET tools).
- **PostgreSQL**: Base de datos relacional sólida y de alto rendimiento.
- **Scalar / OpenAPI**: Interfaz gráfica moderna y automática para interactuar con la API.

## Requisitos Previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)
- Un IDE como Rider, Visual Studio o VS Code.

## Configuración y Ejecución

1. **Clonar el repositorio**:
   ```bash
   git clone <tu-repositorio>
   cd BookingApi
   ```

2. **Configurar la Base de Datos**:
   Abre el archivo `appsettings.Development.json` y actualiza la cadena de conexión (`DefaultConnection`) con tus credenciales locales de PostgreSQL.

3. **Restaurar Herramientas Locales e Instalar Paquetes**:
   ```bash
   dotnet tool restore
   dotnet restore
   ```

4. **Aplicar Migraciones**:
   Para crear las tablas en tu base de datos ejecuta:
   ```bash
   dotnet ef database update
   ```
   *(Si el comando falla, asegúrate de haber corrido `dotnet tool restore` primero).*

5. **Ejecutar la API**:
   ```bash
   dotnet run
   ```
   
   La API estará disponible en `http://localhost:5054`. Puedes acceder a la interfaz interactiva navegando a `http://localhost:5054/scalar/v1`.

## Estructura del Proyecto

- `Controllers/`: Manejan las solicitudes HTTP.
- `DTOs/`: Objetos de Transferencia de Datos.
- `Models/`: Las entidades del dominio.
- `Data/`: Contiene el `BookingDbContext`.

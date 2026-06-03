# Booking API 🏨

[![Español](https://img.shields.io/badge/Idioma-Español-green)](README.md)

Booking API is a RESTful application built with **.NET 10**, designed to manage hotel room bookings. The API provides a fully-featured Room CRUD, validations using Data Annotations, and uses **PostgreSQL** as the database engine via **Entity Framework Core**.

## Key Features

- **Room CRUD**: Create, read, update, and delete rooms.
- **Data Transfer Objects (DTOs)**: Decoupling the database schema from the data exposed to clients.
- **Validations**: Attributes and Data Annotations to ensure data integrity (e.g., capacity limits, valid names and prices).
- **Entity Framework Core**: Code-First approach and locally configured migration tools (.NET tool manifest).
- **PostgreSQL**: Robust and high-performance relational database.
- **Scalar / OpenAPI**: Modern, automatic graphical interface to interact with the API endpoints.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)
- An IDE such as Rider, Visual Studio, or VS Code.

## Setup and Execution

1. **Clone the repository**:
   ```bash
   git clone <your-repository>
   cd BookingApi
   ```

2. **Database Configuration**:
   Open the `appsettings.Development.json` file and update the connection string (`DefaultConnection`) with your local PostgreSQL credentials.

3. **Restore Local Tools and Install Packages**:
   ```bash
   dotnet tool restore
   dotnet restore
   ```

4. **Apply Migrations**:
   To create the tables in your database, run:
   ```bash
   dotnet ef database update
   ```
   *(If the command fails, make sure you ran `dotnet tool restore` first).*

5. **Run the API**:
   ```bash
   dotnet run
   ```
   
   The API will be available at `http://localhost:5054`. You can access the interactive interface by navigating to `http://localhost:5054/scalar/v1`.

## Project Structure

- `Controllers/`: Handle HTTP requests.
- `DTOs/`: Data Transfer Objects.
- `Models/`: Domain entities.
- `Data/`: Contains the Entity Framework Core `BookingDbContext`.

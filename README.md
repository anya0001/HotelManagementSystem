# Hotel Management System

A C# Windows Forms desktop application for managing hotel rooms, guests, staff, bookings, and payments.

## Technology

- C# / .NET 8
- Windows Forms
- SQL Server Express LocalDB
- Microsoft.Data.SqlClient

## Run the project

1. Install Visual Studio 2022 with the **.NET desktop development** workload.
2. Install **SQL Server Express LocalDB** (Visual Studio Installer may offer it under Individual components).
3. Open `database/01_CreateSchema.sql` in SSMS connected to `(localdb)\MSSQLLocalDB` and execute it.
4. Open `HotelManagementSystem.sln`.
5. Restore NuGet packages and run the `HotelManagementSystem` project.

See [database/README.md](database/README.md) for database setup details.

## Course concepts

The project demonstrates classes and objects, encapsulation, constructors, method overloading, inheritance, polymorphism, namespaces, static members, exception handling, file I/O, delegates, events, properties, LINQ, Windows Forms, and threads. Database design includes tables, constraints, indexes, a view, and a stored procedure.

## Project structure

- `src/HotelManagementSystem/Domain` — business entities and enums.
- `src/HotelManagementSystem/Data` — database connection and data access.
- `src/HotelManagementSystem/Services` — business rules.
- `database` — SQL Server schema and setup instructions.

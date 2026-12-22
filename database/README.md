# Database setup (SQL Server LocalDB)

The desktop application connects to this local SQL Server instance:

`(localdb)\MSSQLLocalDB`

## 1. Install the database engine

Install **SQL Server Express LocalDB**. It is often available through Visual Studio Installer under Individual components. SQL Server Management Studio (SSMS) is optional but makes running and inspecting the script easier.

## 2. Create the database

Open SSMS, connect to `(localdb)\MSSQLLocalDB`, open `01_CreateSchema.sql`, and execute the whole script.

The script creates `HotelManagementDb`, its tables and constraints, indexes, a booking summary view, and the booking stored procedure.

## 3. Run the application

Open `HotelManagementSystem.sln` in Visual Studio and run the project. The application uses Windows Integrated Authentication; no database username or password is required.

If LocalDB is installed but the instance has not been started, open Command Prompt and run:

```powershell
sqllocaldb start MSSQLLocalDB
```

To check whether the instance exists:

```powershell
sqllocaldb info
```

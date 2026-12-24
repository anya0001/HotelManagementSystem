# Hotel Management System

A beginner-friendly C# Windows Forms project for an OOP course.

## Run

1. Open `HotelManagementSystem.csproj` in Visual Studio.
2. Make sure the **.NET desktop development** workload is installed.
3. Press F5.

No SQL Server, LocalDB, database setup, or third-party NuGet package is required. The application saves its information to `hotelData.json` automatically.

## Forms Designer

Each form has two files:
- `MainForm.cs` and `MainForm.Designer.cs`
- `RoomsForm.cs` and `RoomsForm.Designer.cs`
- `GuestsForm.cs` and `GuestsForm.Designer.cs`
- `BookingsForm.cs` and `BookingsForm.Designer.cs`

Open a form in Visual Studio and choose **View Designer** to edit its controls visually.

## Course concepts shown

Classes and objects, constructors, method overloading (constructors), inheritance, polymorphism, properties, static members, exception handling, file input/output, events, delegates, LINQ, and Windows Forms.

The project intentionally uses local file storage instead of SQL because the project instructions were changed to avoid database installation.

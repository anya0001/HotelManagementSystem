# Database setup

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Open and execute `01_CreateSchema.sql`.
4. The script creates the `HotelManagementDb` database, core tables, constraints, indexes, a booking summary view, and a booking stored procedure.

The application is not connected to this database yet. Database access will be implemented as a separate stage so the domain classes and SQL responsibilities stay clear.

## Main relationships

- One guest can have many bookings.
- One room can appear in many bookings over time.
- One staff member can create many bookings.
- One booking can have many payments.

The stored procedure checks date overlap before creating a booking.
/*
    Hotel Management System - SQL Server database
    Run this script in SQL Server Management Studio (SSMS).
*/

IF DB_ID(N'HotelManagementDb') IS NULL
BEGIN
    CREATE DATABASE HotelManagementDb;
END
GO

USE HotelManagementDb;
GO

CREATE TABLE dbo.Rooms
(
    RoomId INT IDENTITY(1,1) CONSTRAINT PK_Rooms PRIMARY KEY,
    RoomNumber NVARCHAR(10) NOT NULL,
    RoomType NVARCHAR(20) NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL,
    Capacity INT NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Rooms_IsActive DEFAULT (1),

    CONSTRAINT UQ_Rooms_RoomNumber UNIQUE (RoomNumber),
    CONSTRAINT CK_Rooms_Price CHECK (PricePerNight >= 0),
    CONSTRAINT CK_Rooms_Capacity CHECK (Capacity > 0),
    CONSTRAINT CK_Rooms_Type CHECK
        (RoomType IN (N'Single', N'Double', N'Twin', N'Family', N'Suite'))
);
GO

CREATE TABLE dbo.Guests
(
    GuestId INT IDENTITY(1,1) CONSTRAINT PK_Guests PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(30) NOT NULL,
    Email NVARCHAR(254) NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Guests_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO

CREATE TABLE dbo.StaffMembers
(
    StaffId INT IDENTITY(1,1) CONSTRAINT PK_StaffMembers PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(30) NOT NULL,
    Position NVARCHAR(50) NOT NULL,
    HireDate DATE NOT NULL CONSTRAINT DF_StaffMembers_HireDate DEFAULT (CONVERT(date, GETDATE())),
    IsActive BIT NOT NULL CONSTRAINT DF_StaffMembers_IsActive DEFAULT (1)
);
GO

CREATE TABLE dbo.Bookings
(
    BookingId INT IDENTITY(1,1) CONSTRAINT PK_Bookings PRIMARY KEY,
    GuestId INT NOT NULL,
    RoomId INT NOT NULL,
    CreatedByStaffId INT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Bookings_Status DEFAULT (N'Reserved'),
    TotalAmount DECIMAL(12,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Bookings_CreatedAt DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT FK_Bookings_Guests FOREIGN KEY (GuestId) REFERENCES dbo.Guests(GuestId),
    CONSTRAINT FK_Bookings_Rooms FOREIGN KEY (RoomId) REFERENCES dbo.Rooms(RoomId),
    CONSTRAINT FK_Bookings_StaffMembers FOREIGN KEY (CreatedByStaffId) REFERENCES dbo.StaffMembers(StaffId),
    CONSTRAINT CK_Bookings_Dates CHECK (CheckOutDate > CheckInDate),
    CONSTRAINT CK_Bookings_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Bookings_Status CHECK
        (Status IN (N'Reserved', N'CheckedIn', N'CheckedOut', N'Cancelled'))
);
GO

CREATE TABLE dbo.Payments
(
    PaymentId INT IDENTITY(1,1) CONSTRAINT PK_Payments PRIMARY KEY,
    BookingId INT NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    PaymentDate DATETIME2 NOT NULL CONSTRAINT DF_Payments_PaymentDate DEFAULT (SYSUTCDATETIME()),
    PaymentMethod NVARCHAR(20) NOT NULL,

    CONSTRAINT FK_Payments_Bookings FOREIGN KEY (BookingId) REFERENCES dbo.Bookings(BookingId),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK
        (PaymentMethod IN (N'Cash', N'Card', N'Transfer'))
);
GO


/* Initial demo data: inserted only when the tables are empty. */
IF NOT EXISTS (SELECT 1 FROM dbo.Rooms)
BEGIN
    INSERT INTO dbo.Rooms (RoomNumber, RoomType, PricePerNight, Capacity, IsActive)
    VALUES
        (N'101', N'Single', 85.00, 1, 1),
        (N'102', N'Double', 120.00, 2, 1),
        (N'201', N'Family', 185.00, 4, 1),
        (N'301', N'Suite', 260.00, 2, 1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Guests)
BEGIN
    INSERT INTO dbo.Guests (FullName, PhoneNumber, Email)
    VALUES (N'Alex Morgan', N'+995 555 010101', N'alex@example.com'),
           (N'Maria Smith', N'+995 555 020202', N'maria@example.com');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.StaffMembers)
BEGIN
    INSERT INTO dbo.StaffMembers (FullName, PhoneNumber, Position)
    VALUES (N'Jordan Lee', N'+995 555 030303', N'Receptionist');
END;
GO

CREATE INDEX IX_Bookings_Room_Dates
    ON dbo.Bookings(RoomId, CheckInDate, CheckOutDate)
    INCLUDE (Status);
GO

CREATE INDEX IX_Bookings_GuestId
    ON dbo.Bookings(GuestId);
GO

CREATE INDEX IX_Payments_BookingId
    ON dbo.Payments(BookingId);
GO

CREATE OR ALTER FUNCTION dbo.fn_CalculateBookingTotal
(
    @RoomId INT,
    @CheckInDate DATE,
    @CheckOutDate DATE
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    DECLARE @TotalAmount DECIMAL(12,2);

    SELECT @TotalAmount =
        DATEDIFF(DAY, @CheckInDate, @CheckOutDate) * PricePerNight
    FROM dbo.Rooms
    WHERE RoomId = @RoomId;

    RETURN ISNULL(@TotalAmount, 0);
END;
GO

CREATE OR ALTER VIEW dbo.v_BookingSummary
AS
SELECT
    b.BookingId,
    g.FullName AS GuestName,
    g.PhoneNumber,
    r.RoomNumber,
    r.RoomType,
    b.CheckInDate,
    b.CheckOutDate,
    DATEDIFF(DAY, b.CheckInDate, b.CheckOutDate) AS NumberOfNights,
    b.TotalAmount,
    b.Status
FROM dbo.Bookings AS b
INNER JOIN dbo.Guests AS g ON g.GuestId = b.GuestId
INNER JOIN dbo.Rooms AS r ON r.RoomId = b.RoomId;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CreateBooking
    @GuestId INT,
    @RoomId INT,
    @CheckInDate DATE,
    @CheckOutDate DATE,
    @CreatedByStaffId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @CheckOutDate <= @CheckInDate
        THROW 50001, 'Check-out date must be later than check-in date.', 1;

    BEGIN TRANSACTION;

    DECLARE @PricePerNight DECIMAL(10,2);
    DECLARE @TotalAmount DECIMAL(12,2);

    SELECT @PricePerNight = PricePerNight
    FROM dbo.Rooms WITH (UPDLOCK, HOLDLOCK)
    WHERE RoomId = @RoomId AND IsActive = 1;

    IF @PricePerNight IS NULL
        THROW 50002, 'Room does not exist or is inactive.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Guests WHERE GuestId = @GuestId)
        THROW 50003, 'Guest does not exist.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Bookings WITH (UPDLOCK, HOLDLOCK)
        WHERE RoomId = @RoomId
          AND Status IN (N'Reserved', N'CheckedIn')
          AND @CheckInDate < CheckOutDate
          AND @CheckOutDate > CheckInDate
    )
        THROW 50004, 'Room is already booked for the selected dates.', 1;

    SET @TotalAmount = dbo.fn_CalculateBookingTotal(@RoomId, @CheckInDate, @CheckOutDate);

    INSERT INTO dbo.Bookings
        (GuestId, RoomId, CreatedByStaffId, CheckInDate, CheckOutDate, TotalAmount)
    VALUES
        (@GuestId, @RoomId, @CreatedByStaffId, @CheckInDate, @CheckOutDate, @TotalAmount);

    DECLARE @NewBookingId INT = CONVERT(INT, SCOPE_IDENTITY());

    COMMIT TRANSACTION;

    SELECT @NewBookingId AS BookingId, @TotalAmount AS TotalAmount;
END;
GO

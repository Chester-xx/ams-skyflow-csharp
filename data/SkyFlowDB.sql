USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SkyFlowDB')
BEGIN
    CREATE DATABASE SkyFlowDB;
END
GO

USE SkyFlowDB;
GO

IF OBJECT_ID('AuditLog', 'U') IS NOT NULL DROP TABLE AuditLog;
IF OBJECT_ID('Notification', 'U') IS NOT NULL DROP TABLE Notification;
IF OBJECT_ID('Baggage', 'U') IS NOT NULL DROP TABLE Baggage;
IF OBJECT_ID('FlightLog', 'U') IS NOT NULL DROP TABLE FlightLog;
IF OBJECT_ID('Booking', 'U') IS NOT NULL DROP TABLE Booking;
IF OBJECT_ID('FlightAssignment','U') IS NOT NULL DROP TABLE FlightAssignment;
IF OBJECT_ID('Crew', 'U') IS NOT NULL DROP TABLE Crew;
IF OBJECT_ID('Flight', 'U') IS NOT NULL DROP TABLE Flight;
IF OBJECT_ID('Passenger', 'U') IS NOT NULL DROP TABLE Passenger;
IF OBJECT_ID('Aircraft', 'U') IS NOT NULL DROP TABLE Aircraft;
IF OBJECT_ID('Airport', 'U') IS NOT NULL DROP TABLE Airport;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','GateAgent')),
    Email NVARCHAR(100),
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Airport (
    AirportID INT PRIMARY KEY IDENTITY(1,1),
    AirportCode NVARCHAR(10) NOT NULL UNIQUE,
    AirportName NVARCHAR(100),
    City NVARCHAR(50),
    Country NVARCHAR(50)
);
GO

CREATE TABLE Aircraft (
    AircraftID INT PRIMARY KEY IDENTITY(1,1),
    AircraftType NVARCHAR(50),
    RegistrationNumber NVARCHAR(20) NOT NULL UNIQUE,
    Manufacturer NVARCHAR(50),
    Capacity INT NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Active'
);
GO

CREATE TABLE Passenger (
    PassengerID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    PassportNumber NVARCHAR(20),
    DateOfBirth DATE,
    Nationality NVARCHAR(50),
    ContactNumber NVARCHAR(20)
);
GO

CREATE TABLE Flights (
    FlightID INT PRIMARY KEY IDENTITY(1,1),
    FlightNumber NVARCHAR(10) NOT NULL UNIQUE,
    Origin NVARCHAR(50) NOT NULL,
    Destination NVARCHAR(50) NOT NULL,
    DepartureTime DATETIME NOT NULL,
    ArrivalTime DATETIME,
    Capacity INT NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled','Boarding','Departed','Cancelled')),
    CurrentOccupancy INT DEFAULT 0,
    GateAgentID INT FOREIGN KEY REFERENCES Users(UserID)
);
GO

CREATE TABLE Booking (
    BookingID INT PRIMARY KEY IDENTITY(1,1),
    FlightID INT NOT NULL FOREIGN KEY REFERENCES Flights(FlightID),
    PassengerID INT NOT NULL FOREIGN KEY REFERENCES Passenger(PassengerID),
    SeatNumber NVARCHAR(10),
    BookingStatus NVARCHAR(20) DEFAULT 'Booked' CHECK (BookingStatus IN ('Booked','CheckedIn','Boarded','Cancelled')),
    BookingDate DATETIME DEFAULT GETDATE(),
    CheckInTime DATETIME,
    BoardingTime DATETIME
);
GO

CREATE TABLE Crew (
    CrewID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    CrewType NVARCHAR(30),
    LicenseNumber NVARCHAR(50),
    YearsOfExperience INT,
    Status NVARCHAR(20) DEFAULT 'Active'
);
GO

CREATE TABLE FlightAssignment (
    AssignmentID INT PRIMARY KEY IDENTITY(1,1),
    FlightID INT NOT NULL FOREIGN KEY REFERENCES Flights(FlightID),
    AircraftID INT NOT NULL FOREIGN KEY REFERENCES Aircraft(AircraftID),
    PilotID INT FOREIGN KEY REFERENCES Users(UserID),
    CoPilotID INT FOREIGN KEY REFERENCES Users(UserID),
    AssignedDate DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE FlightLog (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    FlightID INT NOT NULL FOREIGN KEY REFERENCES Flights(FlightID),
    Action  NVARCHAR(50),
    PerformedBy INT FOREIGN KEY REFERENCES Users(UserID),
    PerformedAt DATETIME DEFAULT GETDATE(),
    Details NVARCHAR(500)
);
GO

CREATE TABLE Baggage (
    BaggageID INT PRIMARY KEY IDENTITY(1,1),
    BookingID INT NOT NULL FOREIGN KEY REFERENCES Booking(BookingID),
    Weight DECIMAL(5,2),
    BaggageTag NVARCHAR(20),
    Status NVARCHAR(20)  DEFAULT 'Checked'
);
GO

CREATE TABLE Notification (
    NotificationID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Message NVARCHAR(500),
    Type NVARCHAR(30),
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE AuditLog (
    AuditID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    Action NVARCHAR(100),
    TableName NVARCHAR(50),
    RecordID INT,
    OldValues NVARCHAR(MAX),
    NewValues NVARCHAR(MAX),
    Timestamp DATETIME DEFAULT GETDATE()
);
GO

INSERT INTO Users (Username, PasswordHash, Role, Email, FirstName, LastName)
VALUES
('admin', '6G94qKPK8LYNjnTllCqm2G3BUM08AzOK7yW30tfjrMc=', 'Admin', 'admin@skyflow.co.za', 'System', 'Admin'),
('agent01', 'wyBsqVSklTwcG4K0FnvQl96rDiKCB+OzKWI342nznTQ=', 'GateAgent', 'agent01@skyflow.co.za', 'Neroshen', 'Govender'),
('agent02', 'wyBsqVSklTwcG4K0FnvQl96rDiKCB+OzKWI342nznTQ=', 'GateAgent', 'agent02@skyflow.co.za', 'Priya', 'Naidoo');

INSERT INTO Airport (AirportCode, AirportName, City, Country)
VALUES
('JHB', 'OR Tambo International', 'Johannesburg', 'South Africa'),
('CPT', 'Cape Town International', 'Cape Town', 'South Africa'),
('DBN', 'King Shaka International', 'Durban', 'South Africa'),
('PLZ', 'Chief Dawid Stuurman Airport', 'Port Elizabeth','South Africa');

INSERT INTO Aircraft (AircraftType, RegistrationNumber, Manufacturer, Capacity, Status)
VALUES
('Boeing 737', 'ZS-SJA', 'Boeing', 180, 'Active'),
('Airbus A320', 'ZS-SFB', 'Airbus', 150, 'Active'),
('Boeing 787', 'ZS-SXC', 'Boeing', 240, 'Active');

INSERT INTO Flights (FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentID)
VALUES
('SF102', 'CPT', 'JHB', '2025-06-01 08:30:00', '2025-06-01 10:30:00', 180, 'Boarding',  3, 2),
('SF221', 'DBN', 'CPT', '2025-06-01 10:15:00', '2025-06-01 12:00:00', 150, 'Scheduled', 2, 3),
('SF305', 'JHB', 'PLZ', '2025-06-01 13:45:00', '2025-06-01 15:30:00', 240, 'Scheduled', 1, 2);

INSERT INTO Passenger (UserID, PassportNumber, DateOfBirth, Nationality, ContactNumber)
VALUES
(2, 'PASSPORT12345', '1990-03-15', 'South African', '0821234567'),
(3, 'PASSPORT67890', '1985-07-22', 'South African', '0839876543');

INSERT INTO Booking (FlightID, PassengerID, SeatNumber, BookingStatus, BookingDate)
VALUES
(1, 1, '12A', 'CheckedIn', '2025-05-20 09:00:00'),
(1, 2, '14B', 'Booked', '2025-05-20 09:30:00'),
(2, 1, '5C', 'Booked', '2025-05-21 11:00:00'),
(3, 2, '22D', 'Booked', '2025-05-22 14:00:00');
GO
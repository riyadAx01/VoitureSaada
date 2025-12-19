-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'VoitureSaada')
BEGIN
    CREATE DATABASE VoitureSaada;
END
GO

USE VoitureSaada;
GO

-- Users Table (Admins and Clients)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL, -- Storing mock or hashed password
        Email NVARCHAR(100),
        Role NVARCHAR(20) NOT NULL DEFAULT 'User', -- 'Admin', 'User'
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );

    -- Insert Default Admin (admin0x0A / admin123)
    -- In real app, hash this. For demo/mock as requested:
    INSERT INTO Users (Username, PasswordHash, Role, Email) 
    VALUES ('admin0x0A', 'admin123', 'Admin', 'admin@voituresaada.com');

    -- Default Client
    INSERT INTO Users (Username, PasswordHash, Role, Email)
    VALUES ('RiyadClient', '123456789', 'Client', 'riyadxelb@gmail.com');
END
GO

-- Collections Table (Categories)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Collections')
BEGIN
    CREATE TABLE Collections (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL,
        Description NVARCHAR(255)
    );

    INSERT INTO Collections (Name, Description) VALUES 
    ('Mid-Range', 'Affordable daily drivers'),
    ('Cheap', 'Budget friendly options'),
    ('Automatic', 'Automatic transmission vehicles'),
    ('Manual', 'Manual transmission vehicles'),
    ('Dacia', 'Dacia collection'),
    ('Nissan', 'Nissan collection');
END
GO

-- Cars Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Cars')
BEGIN
    CREATE TABLE Cars (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Brand NVARCHAR(50) NOT NULL,
        Model NVARCHAR(50) NOT NULL,
        PricePerDay DECIMAL(18, 2) NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Available', -- 'Available', 'Rented', 'Maintenance'
        CollectionId INT FOREIGN KEY REFERENCES Collections(Id),
        ImagePath NVARCHAR(255),
        VideoPath NVARCHAR(255)
    );

    -- Mock Data
    INSERT INTO Cars (Brand, Model, PricePerDay, Status, CollectionId, ImagePath) VALUES
    ('Dacia', 'Logan', 250.00, 'Available', (SELECT TOP 1 Id FROM Collections WHERE Name = 'Dacia'), 'dacia_logan.jpg'),
    ('Dacia', 'Sandero', 300.00, 'Available', (SELECT TOP 1 Id FROM Collections WHERE Name = 'Dacia'), 'dacia_sandero.jpg'),
    ('Nissan', 'Micra', 350.00, 'Available', (SELECT TOP 1 Id FROM Collections WHERE Name = 'Nissan'), 'nissan_micra.jpg'),
    ('Peugeot', '208', 400.00, 'Rented', (SELECT TOP 1 Id FROM Collections WHERE Name = 'Mid-Range'), 'peugeot_208.jpg'),
    ('Renault', 'Clio 4', 300.00, 'Available', (SELECT TOP 1 Id FROM Collections WHERE Name = 'Mid-Range'), 'renault_clio.jpg');
END
GO

-- Reservations Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reservations')
BEGIN
    CREATE TABLE Reservations (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT FOREIGN KEY REFERENCES Users(Id),
        CarId INT FOREIGN KEY REFERENCES Cars(Id),
        StartDate DATETIME2 NOT NULL,
        EndDate DATETIME2 NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Pending', -- 'Pending', 'Verified', 'Completed'
        PdfPath NVARCHAR(255)
    );
END
GO

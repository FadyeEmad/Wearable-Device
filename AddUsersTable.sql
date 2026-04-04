-- =============================================
-- Add Users Table for Authentication
-- Run this in SQL Server Management Studio
-- =============================================

USE WearableDevice;
GO

-- Drop table if exists (for fresh install)
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
    DROP TABLE dbo.Users;
GO

-- Create Users Table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Patient', 'Doctor', 'Supervisor', 'Admin')),
    
    -- Account Status
    IsActive BIT NOT NULL DEFAULT 0,
    IsEmailConfirmed BIT NOT NULL DEFAULT 0,
    ApprovedAt DATETIME NULL,
    ApprovedBy INT NULL,
    
    -- Foreign Keys (Optional - based on role)
    PatientId INT NULL,
    DoctorId INT NULL,
    SupervisorId INT NULL,
    
    -- Token Management
    RefreshToken NVARCHAR(500) NULL,
    RefreshTokenExpiryTime DATETIME NULL,
    
    -- Audit Fields
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    LastLogin DATETIME NULL,
    CreatedBy NVARCHAR(100) NULL,
    UpdatedAt DATETIME NULL,
    UpdatedBy NVARCHAR(100) NULL,
    
    -- Foreign Key Constraints
    CONSTRAINT FK_Users_Patient FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE SET NULL,
    CONSTRAINT FK_Users_Doctor FOREIGN KEY (DoctorId) REFERENCES Doctor(Id) ON DELETE SET NULL,
    CONSTRAINT FK_Users_Supervisor FOREIGN KEY (SupervisorId) REFERENCES Supervisor(Id) ON DELETE SET NULL
);
GO

-- Create Indexes for Performance
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Users_RefreshToken ON Users(RefreshToken);
CREATE INDEX IX_Users_IsActive ON Users(IsActive);
GO

PRINT '✅ Users table created successfully';
GO

-- =============================================
-- Insert Default Admin User
-- Password: Admin@123
-- Hash: SHA256 of "Admin@123"
-- =============================================
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, IsEmailConfirmed, ApprovedAt, CreatedAt)
VALUES (
    'Admin', 
    'admin@wearable.com', 
    'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', -- SHA256 hash of "Admin@123"
    'Admin', 
    1, -- IsActive = true
    1, -- IsEmailConfirmed = true
    GETDATE(), 
    GETDATE()
);
GO

PRINT '✅ Default Admin user created successfully';
PRINT 'Email: admin@wearable.com';
PRINT 'Password: Admin@123';
GO

-- =============================================
-- Sample Users for Testing (Optional)
-- Password for all: Test@123
-- Hash: 8bb6118f8fd6935ad0876a3be34a717d32708ffd
-- =============================================

-- Patient User
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, PatientId, CreatedAt)
VALUES ('patient1', 'patient1@test.com', 'kpJMW+gLlqBzJqr8ROf9iWJLdEA9xNBgOVxb5w9MO7w=', 'Patient', 1, 1, GETDATE());

-- Doctor User
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, DoctorId, CreatedAt)
VALUES ('doctor1', 'doctor1@test.com', 'kpJMW+gLlqBzJqr8ROf9iWJLdEA9xNBgOVxb5w9MO7w=', 'Doctor', 1, 1, GETDATE());

-- Supervisor User
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, SupervisorId, CreatedAt)
VALUES ('supervisor1', 'supervisor1@test.com', 'kpJMW+gLlqBzJqr8ROf9iWJLdEA9xNBgOVxb5w9MO7w=', 'Supervisor', 1, 1, GETDATE());

GO

PRINT '✅ Sample test users created (Password: Test@123)';
GO

-- =============================================
-- Verify Installation
-- =============================================
SELECT 
    COUNT(*) AS TotalUsers,
    SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveUsers,
    SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS PendingUsers
FROM Users;
GO

SELECT 
    Id, 
    Username, 
    Email, 
    Role, 
    IsActive,
    CreatedAt
FROM Users;
GO

PRINT '✅✅✅ Database setup completed successfully! ✅✅✅';
GO

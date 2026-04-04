-- ============================================
-- Complete Test Data for Wearable Device System
-- Copy & Paste in SQL Server Management Studio
-- ============================================

USE WearableDevice;
GO

-- تنظيف البيانات القديمة (اختياري)
-- DELETE FROM LogAlerts;
-- DELETE FROM Alerts;
-- DELETE FROM SensorReadings;
-- DELETE FROM SensorConfigs;
-- DELETE FROM Sensors;
-- DELETE FROM Supervisor;
-- DELETE FROM WearableDevice;
-- DELETE FROM Patients;
-- DELETE FROM Doctor;
-- DELETE FROM ConfigurationProfile;
-- GO

-- ============================================
-- 1. Insert Doctors
-- ============================================
SET IDENTITY_INSERT Doctor ON;

INSERT INTO Doctor (Id, Name, Phone, Specialization) VALUES
(1, 'Dr. Ahmed Mohamed', '01001234567', 'Cardiology'),
(2, 'Dr. Sara Hassan', '01012345678', 'Internal Medicine'),
(3, 'Dr. Khaled Ali', '01098765432', 'Family Medicine'),
(4, 'Dr. Mona Ibrahim', '01087654321', 'Endocrinology'),
(5, 'Dr. Youssef Mahmoud', '01076543210', 'Neurology');

SET IDENTITY_INSERT Doctor OFF;
GO

PRINT '✅ Doctors inserted successfully';
GO

-- ============================================
-- 2. Insert Patients
-- ============================================
SET IDENTITY_INSERT Patients ON;

INSERT INTO Patients (Id, Name, Age, Gender, Address, Phone, DoctorId) VALUES
(1, 'Mohamed Ahmed', 45, 'Male', 'Cairo, Nasr City', '01123456789', 1),
(2, 'Fatma Hassan', 38, 'Female', 'Giza, Dokki', '01234567890', 1),
(3, 'Omar Mahmoud', 52, 'Male', 'Alexandria, Smouha', '01145678901', 2),
(4, 'Nour Ibrahim', 29, 'Female', 'Cairo, Maadi', '01156789012', 3),
(5, 'Ali Sayed', 61, 'Male', 'Cairo, Heliopolis', '01167890123', 2),
(6, 'Heba Fathy', 35, 'Female', 'Giza, Mohandessin', '01178901234', 4),
(7, 'Karim Youssef', 42, 'Male', 'Alexandria, Miami', '01189012345', 3),
(8, 'Salma Hassan', 55, 'Female', 'Cairo, Zamalek', '01190123456', 5);

SET IDENTITY_INSERT Patients OFF;
GO

PRINT '✅ Patients inserted successfully';
GO

-- ============================================
-- 3. Insert Wearable Devices
-- ============================================
SET IDENTITY_INSERT WearableDevice ON;

INSERT INTO WearableDevice (Id, DeviceSerial, PatientId) VALUES
(1, 'DEV-001-2024', 1),
(2, 'DEV-002-2024', 2),
(3, 'DEV-003-2024', 3),
(4, 'DEV-004-2024', 4),
(5, 'DEV-005-2024', 5),
(6, 'DEV-006-2024', 6),
(7, 'DEV-007-2024', 7),
(8, 'DEV-008-2024', 8);

SET IDENTITY_INSERT WearableDevice OFF;
GO

PRINT '✅ Wearable Devices inserted successfully';
GO

-- ============================================
-- 4. Insert Sensors
-- ============================================
SET IDENTITY_INSERT Sensors ON;

-- Device 1 (Mohamed Ahmed) - 4 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(1, 'Heart Rate', 'bpm', 1),
(2, 'Body Temperature', '°C', 1),
(3, 'Blood Oxygen', '%', 1),
(4, 'Blood Pressure Systolic', 'mmHg', 1);

-- Device 2 (Fatma Hassan) - 3 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(5, 'Heart Rate', 'bpm', 2),
(6, 'Body Temperature', '°C', 2),
(7, 'Blood Oxygen', '%', 2);

-- Device 3 (Omar Mahmoud) - 4 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(8, 'Heart Rate', 'bpm', 3),
(9, 'Body Temperature', '°C', 3),
(10, 'Blood Oxygen', '%', 3),
(11, 'Blood Pressure Systolic', 'mmHg', 3);

-- Device 4 (Nour Ibrahim) - 3 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(12, 'Heart Rate', 'bpm', 4),
(13, 'Body Temperature', '°C', 4),
(14, 'Blood Oxygen', '%', 4);

-- Device 5 (Ali Sayed) - 4 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(15, 'Heart Rate', 'bpm', 5),
(16, 'Body Temperature', '°C', 5),
(17, 'Blood Oxygen', '%', 5),
(18, 'Blood Pressure Systolic', 'mmHg', 5);

-- Device 6 (Heba Fathy) - 3 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(19, 'Heart Rate', 'bpm', 6),
(20, 'Body Temperature', '°C', 6),
(21, 'Blood Oxygen', '%', 6);

-- Device 7 (Karim Youssef) - 3 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(22, 'Heart Rate', 'bpm', 7),
(23, 'Body Temperature', '°C', 7),
(24, 'Blood Oxygen', '%', 7);

-- Device 8 (Salma Hassan) - 4 sensors
INSERT INTO Sensors (Id, Name, Unit, DeviceId) VALUES
(25, 'Heart Rate', 'bpm', 8),
(26, 'Body Temperature', '°C', 8),
(27, 'Blood Oxygen', '%', 8),
(28, 'Blood Pressure Systolic', 'mmHg', 8);

SET IDENTITY_INSERT Sensors OFF;
GO

PRINT '✅ Sensors inserted successfully';
GO

-- ============================================
-- 5. Insert Configuration Profiles
-- ============================================
SET IDENTITY_INSERT ConfigurationProfile ON;

INSERT INTO ConfigurationProfile (Id, ProfileName) VALUES
(1, 'Standard Adult Profile'),
(2, 'Elderly Profile'),
(3, 'Cardiac Patient Profile'),
(4, 'Diabetes Patient Profile');

SET IDENTITY_INSERT ConfigurationProfile OFF;
GO

PRINT '✅ Configuration Profiles inserted successfully';
GO

-- ============================================
-- 6. Insert Sensor Configurations
-- ============================================
SET IDENTITY_INSERT SensorConfigs ON;

-- Heart Rate Sensors (Normal: 60-100 bpm)
INSERT INTO SensorConfigs (Id, MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(1, 60, 100, 1, 1),   -- Device 1
(2, 60, 100, 1, 5),   -- Device 2
(3, 60, 100, 1, 8),   -- Device 3
(4, 60, 100, 1, 12),  -- Device 4
(5, 55, 95, 2, 15),   -- Device 5 (Elderly)
(6, 60, 100, 1, 19),  -- Device 6
(7, 60, 100, 1, 22),  -- Device 7
(8, 55, 95, 2, 25);   -- Device 8 (Elderly)

-- Body Temperature Sensors (Normal: 36.1-37.2 °C)
INSERT INTO SensorConfigs (Id, MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(9, 36.1, 37.2, 1, 2),   -- Device 1
(10, 36.1, 37.2, 1, 6),  -- Device 2
(11, 36.1, 37.2, 1, 9),  -- Device 3
(12, 36.1, 37.2, 1, 13), -- Device 4
(13, 36.0, 37.3, 2, 16), -- Device 5
(14, 36.1, 37.2, 1, 20), -- Device 6
(15, 36.1, 37.2, 1, 23), -- Device 7
(16, 36.0, 37.3, 2, 26); -- Device 8

-- Blood Oxygen Sensors (Normal: 95-100%)
INSERT INTO SensorConfigs (Id, MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(17, 95, 100, 1, 3),   -- Device 1
(18, 95, 100, 1, 7),   -- Device 2
(19, 95, 100, 1, 10),  -- Device 3
(20, 95, 100, 1, 14),  -- Device 4
(21, 92, 100, 2, 17),  -- Device 5 (Elderly)
(22, 95, 100, 1, 21),  -- Device 6
(23, 95, 100, 1, 24),  -- Device 7
(24, 92, 100, 2, 27);  -- Device 8 (Elderly)

-- Blood Pressure Systolic (Normal: 90-120 mmHg)
INSERT INTO SensorConfigs (Id, MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(25, 90, 120, 1, 4),   -- Device 1
(26, 90, 120, 1, 11),  -- Device 3
(27, 90, 130, 3, 18),  -- Device 5 (Cardiac)
(28, 90, 120, 1, 28);  -- Device 8

SET IDENTITY_INSERT SensorConfigs OFF;
GO

PRINT '✅ Sensor Configurations inserted successfully';
GO

-- ============================================
-- 7. Insert Supervisors
-- ============================================
SET IDENTITY_INSERT Supervisor ON;

INSERT INTO Supervisor (Id, Name, Phone, Role, PatientId) VALUES
(1, 'Ahmed Family', '01087654321', 'Son', 1),
(2, 'Hassan Family', '01076543210', 'Husband', 2),
(3, 'Mahmoud Son', '01065432109', 'Son', 3),
(4, 'Ibrahim Sister', '01054321098', 'Sister', 4),
(5, 'Sayed Daughter', '01043210987', 'Daughter', 5),
(6, 'Fathy Husband', '01032109876', 'Husband', 6),
(7, 'Youssef Wife', '01021098765', 'Wife', 7),
(8, 'Hassan Son', '01010987654', 'Son', 8);

SET IDENTITY_INSERT Supervisor OFF;
GO

PRINT '✅ Supervisors inserted successfully';
GO

-- ============================================
-- 8. Insert Sample Sensor Readings (Last 24 hours)
-- ============================================
SET IDENTITY_INSERT SensorReadings ON;

DECLARE @BaseTime DATETIME = DATEADD(HOUR, -24, GETDATE());

-- Patient 1 readings (Mohamed Ahmed)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
-- Heart Rate
(1, 72.5, DATEADD(HOUR, -23, @BaseTime), 1),
(2, 75.0, DATEADD(HOUR, -22, @BaseTime), 1),
(3, 68.5, DATEADD(HOUR, -21, @BaseTime), 1),
(4, 78.0, DATEADD(HOUR, -20, @BaseTime), 1),
(5, 82.5, DATEADD(HOUR, -19, @BaseTime), 1),
-- Temperature
(6, 36.5, DATEADD(HOUR, -23, @BaseTime), 2),
(7, 36.7, DATEADD(HOUR, -22, @BaseTime), 2),
(8, 36.6, DATEADD(HOUR, -21, @BaseTime), 2),
-- Oxygen
(9, 98.0, DATEADD(HOUR, -23, @BaseTime), 3),
(10, 97.5, DATEADD(HOUR, -22, @BaseTime), 3),
(11, 98.5, DATEADD(HOUR, -21, @BaseTime), 3),
-- Blood Pressure
(12, 115.0, DATEADD(HOUR, -23, @BaseTime), 4),
(13, 118.0, DATEADD(HOUR, -22, @BaseTime), 4);

-- Patient 2 readings (Fatma Hassan)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(14, 68.0, DATEADD(HOUR, -23, @BaseTime), 5),
(15, 71.5, DATEADD(HOUR, -22, @BaseTime), 5),
(16, 36.8, DATEADD(HOUR, -23, @BaseTime), 6),
(17, 97.0, DATEADD(HOUR, -23, @BaseTime), 7);

-- Patient 3 readings (Omar Mahmoud)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(18, 85.0, DATEADD(HOUR, -23, @BaseTime), 8),
(19, 88.5, DATEADD(HOUR, -22, @BaseTime), 8),
(20, 37.0, DATEADD(HOUR, -23, @BaseTime), 9),
(21, 96.5, DATEADD(HOUR, -23, @BaseTime), 10),
(22, 125.0, DATEADD(HOUR, -23, @BaseTime), 11);

-- Patient 4 readings (Nour Ibrahim)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(23, 65.0, DATEADD(HOUR, -23, @BaseTime), 12),
(24, 67.5, DATEADD(HOUR, -22, @BaseTime), 12),
(25, 36.5, DATEADD(HOUR, -23, @BaseTime), 13),
(26, 99.0, DATEADD(HOUR, -23, @BaseTime), 14);

-- Patient 5 readings (Ali Sayed - Elderly with some alerts)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(27, 52.0, DATEADD(HOUR, -23, @BaseTime), 15),  -- LOW
(28, 58.0, DATEADD(HOUR, -22, @BaseTime), 15),
(29, 37.5, DATEADD(HOUR, -23, @BaseTime), 16),  -- HIGH
(30, 91.0, DATEADD(HOUR, -23, @BaseTime), 17);

-- Patient 6 readings (Heba Fathy)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(31, 70.0, DATEADD(HOUR, -23, @BaseTime), 19),
(32, 36.9, DATEADD(HOUR, -23, @BaseTime), 20),
(33, 98.0, DATEADD(HOUR, -23, @BaseTime), 21);

-- Patient 7 readings (Karim Youssef)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(34, 75.5, DATEADD(HOUR, -23, @BaseTime), 22),
(35, 36.8, DATEADD(HOUR, -23, @BaseTime), 23),
(36, 97.5, DATEADD(HOUR, -23, @BaseTime), 24);

-- Patient 8 readings (Salma Hassan - Elderly)
INSERT INTO SensorReadings (Id, Value, TimeStamp, SensorId) VALUES
(37, 62.0, DATEADD(HOUR, -23, @BaseTime), 25),
(38, 36.7, DATEADD(HOUR, -23, @BaseTime), 26),
(39, 94.0, DATEADD(HOUR, -23, @BaseTime), 27),
(40, 110.0, DATEADD(HOUR, -23, @BaseTime), 28);

SET IDENTITY_INSERT SensorReadings OFF;
GO

PRINT '✅ Sensor Readings inserted successfully';
GO

-- ============================================
-- 9. Insert Sample Alerts
-- ============================================
SET IDENTITY_INSERT Alerts ON;

DECLARE @AlertTime DATETIME = DATEADD(HOUR, -5, GETDATE());

INSERT INTO Alerts (Id, SensorId, CurrentValue, AlertType, CreatedAt, PatientId, SensorReadingId) VALUES
(1, 15, 52.0, 'LOW', DATEADD(HOUR, -23, @AlertTime), 5, 27),
(2, 16, 37.5, 'HIGH', DATEADD(HOUR, -23, @AlertTime), 5, 29),
(3, 11, 125.0, 'HIGH', DATEADD(HOUR, -20, @AlertTime), 3, 22);

SET IDENTITY_INSERT Alerts OFF;
GO

PRINT '✅ Alerts inserted successfully';
GO

-- ============================================
-- 10. Insert LogAlerts
-- ============================================
SET IDENTITY_INSERT LogAlerts ON;

INSERT INTO LogAlerts (Id, SensorId, DeviceId, ReadingValue, MinNormal, MaxNormal, AlertType, CreatedAt, PatientId, AlertId) VALUES
(1, 15, 5, 52.0, 55.0, 95.0, 'LOW', DATEADD(HOUR, -23, @AlertTime), 5, 1),
(2, 16, 5, 37.5, 36.0, 37.3, 'HIGH', DATEADD(HOUR, -23, @AlertTime), 5, 2),
(3, 11, 3, 125.0, 90.0, 120.0, 'HIGH', DATEADD(HOUR, -20, @AlertTime), 3, 3);

SET IDENTITY_INSERT LogAlerts OFF;
GO

PRINT '✅ LogAlerts inserted successfully';
GO

-- ============================================
-- Verification Queries
-- ============================================
PRINT '';
PRINT '========================================';
PRINT 'DATABASE SUMMARY';
PRINT '========================================';

SELECT 'Doctors' as TableName, COUNT(*) as Count FROM Doctor
UNION ALL
SELECT 'Patients', COUNT(*) FROM Patients
UNION ALL
SELECT 'Devices', COUNT(*) FROM WearableDevice
UNION ALL
SELECT 'Sensors', COUNT(*) FROM Sensors
UNION ALL
SELECT 'SensorConfigs', COUNT(*) FROM SensorConfigs
UNION ALL
SELECT 'Supervisors', COUNT(*) FROM Supervisor
UNION ALL
SELECT 'SensorReadings', COUNT(*) FROM SensorReadings
UNION ALL
SELECT 'Alerts', COUNT(*) FROM Alerts
UNION ALL
SELECT 'LogAlerts', COUNT(*) FROM LogAlerts;

PRINT '';
PRINT '✅ All test data inserted successfully!';
PRINT '========================================';
PRINT 'You can now test the API endpoints';
PRINT '========================================';
GO

-- ============================================
-- Quick Test Queries
-- ============================================
PRINT '';
PRINT '-- Sample test queries:';
PRINT '-- 1. View all patients with their doctors:';
PRINT 'SELECT p.Id, p.Name as PatientName, p.Age, d.Name as DoctorName FROM Patients p JOIN Doctor d ON p.DoctorId = d.Id;';
PRINT '';
PRINT '-- 2. View latest readings for Patient 1:';
PRINT 'SELECT TOP 5 sr.Value, sr.TimeStamp, s.Name as SensorName, s.Unit FROM SensorReadings sr JOIN Sensors s ON sr.SensorId = s.Id WHERE s.DeviceId = 1 ORDER BY sr.TimeStamp DESC;';
PRINT '';
PRINT '-- 3. View all alerts:';
PRINT 'SELECT a.Id, p.Name as PatientName, s.Name as SensorName, a.CurrentValue, a.AlertType, a.CreatedAt FROM Alerts a JOIN Patients p ON a.PatientId = p.Id JOIN Sensors s ON a.SensorId = s.Id;';
GO

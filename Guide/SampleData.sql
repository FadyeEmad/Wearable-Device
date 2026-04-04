-- Sample Data for Wearable Device Monitoring System
-- Run this after migrations to populate database with test data

USE WearableDevice;
GO

-- Insert Doctors
INSERT INTO Doctor (Name, Phone, Specialization) VALUES
('Dr. Ahmed Mohamed', '01001234567', 'Cardiology'),
('Dr. Sara Hassan', '01012345678', 'Internal Medicine'),
('Dr. Khaled Ali', '01098765432', 'Family Medicine');

-- Insert Patients
INSERT INTO Patients (Name, Age, Gender, Address, Phone, DoctorId) VALUES
('Mohamed Ahmed', 45, 'Male', 'Cairo, Nasr City', '01123456789', 1),
('Fatma Hassan', 38, 'Female', 'Giza, Dokki', '01234567890', 1),
('Omar Mahmoud', 52, 'Male', 'Alexandria, Smouha', '01145678901', 2),
('Nour Ibrahim', 29, 'Female', 'Cairo, Maadi', '01156789012', 3);

-- Insert Wearable Devices
INSERT INTO WearableDevice (DeviceSerial, PatientId) VALUES
('DEV-001-2024', 1),
('DEV-002-2024', 2),
('DEV-003-2024', 3),
('DEV-004-2024', 4);

-- Insert Sensors for Device 1 (Mohamed Ahmed)
INSERT INTO Sensors (Name, Unit, DeviceId) VALUES
('Heart Rate', 'bpm', 1),
('Body Temperature', '°C', 1),
('Blood Oxygen', '%', 1),
('Blood Pressure Systolic', 'mmHg', 1);

-- Insert Sensors for Device 2 (Fatma Hassan)
INSERT INTO Sensors (Name, Unit, DeviceId) VALUES
('Heart Rate', 'bpm', 2),
('Body Temperature', '°C', 2),
('Blood Oxygen', '%', 2);

-- Insert Sensors for Device 3 (Omar Mahmoud)
INSERT INTO Sensors (Name, Unit, DeviceId) VALUES
('Heart Rate', 'bpm', 3),
('Body Temperature', '°C', 3),
('Blood Oxygen', '%', 3),
('Blood Pressure Systolic', 'mmHg', 3);

-- Insert Sensors for Device 4 (Nour Ibrahim)
INSERT INTO Sensors (Name, Unit, DeviceId) VALUES
('Heart Rate', 'bpm', 4),
('Body Temperature', '°C', 4),
('Blood Oxygen', '%', 4);

-- Insert Configuration Profile
INSERT INTO ConfigurationProfile (ProfileName) VALUES
('Standard Adult Profile'),
('Elderly Profile'),
('Cardiac Patient Profile');

-- Insert Sensor Configurations
-- Heart Rate Sensors (Normal: 60-100 bpm)
INSERT INTO SensorConfigs (MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(60, 100, 1, 1),  -- Device 1 Heart Rate
(60, 100, 1, 5),  -- Device 2 Heart Rate
(60, 100, 1, 8),  -- Device 3 Heart Rate
(60, 100, 1, 12); -- Device 4 Heart Rate

-- Body Temperature Sensors (Normal: 36.1-37.2 °C)
INSERT INTO SensorConfigs (MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(36.1, 37.2, 1, 2),  -- Device 1 Temperature
(36.1, 37.2, 1, 6),  -- Device 2 Temperature
(36.1, 37.2, 1, 9),  -- Device 3 Temperature
(36.1, 37.2, 1, 13); -- Device 4 Temperature

-- Blood Oxygen Sensors (Normal: 95-100%)
INSERT INTO SensorConfigs (MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(95, 100, 1, 3),  -- Device 1 Oxygen
(95, 100, 1, 7),  -- Device 2 Oxygen
(95, 100, 1, 10), -- Device 3 Oxygen
(95, 100, 1, 14); -- Device 4 Oxygen

-- Blood Pressure Systolic (Normal: 90-120 mmHg)
INSERT INTO SensorConfigs (MinValue, MaxValue, ConfigurationProfileId, SensorId) VALUES
(90, 120, 1, 4),  -- Device 1 BP
(90, 120, 1, 11); -- Device 3 BP

-- Insert Supervisors
INSERT INTO Supervisor (Name, Phone, Role, PatientId) VALUES
('Ahmed Family', '01087654321', 'Family Member', 1),
('Hassan Family', '01076543210', 'Family Member', 2),
('Mahmoud Son', '01065432109', 'Son', 3),
('Ibrahim Sister', '01054321098', 'Sister', 4);

GO

-- Verify Data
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
SELECT 'Supervisors', COUNT(*) FROM Supervisor;
GO

PRINT 'Sample data inserted successfully!';
PRINT 'Now you can send MQTT messages to test the system.';
PRINT '';
PRINT 'Example MQTT message:';
PRINT '{"sensor_id": 1, "reading": 75.5, "time": "2024-02-15T10:30:00"}';

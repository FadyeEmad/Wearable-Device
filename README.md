# 🏥 Wearable Device Medical Monitoring System

## 📋 **نظرة عامة:**

نظام متكامل لمراقبة الأجهزة الطبية القابلة للارتداء مع:
- 🔐 JWT Authentication & Authorization
- 📡 MQTT Real-time Data Reception
- 🚨 Alert System
- 👥 Role-Based Access Control (4 Roles)
- 🧹 Automatic Data Cleanup
- 📊 Comprehensive Dashboards
- 🔄 SignalR Real-time Updates

---

## 🏗️ **البنية المعمارية:**

```
Wearable Device/
├── Device.Core/              # Domain Layer
│   ├── Models/              # Entities (Patient, Doctor, Sensor, User, etc.)
│   ├── Services/            # Service Interfaces
│   ├── Settings/            # Configuration Classes
│   └── Repositories/        # Repository Interfaces
│
├── Device.Repository/        # Data Access Layer
│   ├── Data/
│   │   ├── DeviceDbcontext.cs
│   │   ├── Configurations/
│   │   └── Migrations/
│   └── GenericRepository.cs
│
├── Device.Service/          # Business Logic Layer
│   └── Services/
│       ├── AuthService.cs
│       ├── TokenService.cs
│       └── AlertService.cs
│
└── Wearable Device/         # API Layer
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── AdminController.cs
    │   ├── PatientController.cs
    │   ├── DoctorController.cs
    │   └── SupervisorController.cs
    │
    ├── Services/
    │   ├── MqttSubscriberService.cs
    │   ├── DataCleanupService.cs
    │   └── AlertService.cs
    │
    ├── Hubs/
    │   └── SensorReadingHub.cs
    │
    ├── wwwroot/             # Frontend Dashboards
    │   ├── patient-dashboard.html
    │   ├── doctor-dashboard.html
    │   └── supervisor-dashboard.html
    │
    └── Program.cs
```

---

## 🗄️ **Database Schema:**

### **Tables:**
- `Users` - Authentication & Authorization
- `Patients` - Patient Information
- `Doctor` - Doctor Information
- `Supervisor` - Supervisor Information
- `WearableDevice` - Device Information
- `Sensors` - Sensor Configuration
- `SensorConfigs` - Sensor Normal Ranges
- `SensorReadings` - Sensor Data (auto-deleted after 24h)
- `Alerts` - Active Alerts
- `LogAlerts` - Alert Archive (permanent)

---

## 🚀 **Quick Start:**

### **المتطلبات:**
- .NET 6.0 SDK
- SQL Server
- Visual Studio 2022 / VS Code
- Mosquitto MQTT Broker (optional for testing)

### **1. Clone Repository:**
```bash
git clone <repository-url>
cd "Wearable Device"
```

### **2. Database Setup:**
```sql
-- في SQL Server Management Studio
-- 1. إنشاء Database
CREATE DATABASE WearableDevice;
GO

-- 2. تشغيل Migrations الموجودة
-- (افتح Package Manager Console في Visual Studio)
Update-Database

-- 3. تشغيل Users Table Migration
-- افتح AddUsersTable.sql وشغّله
```

### **3. Configuration:**

**تحديث Connection String في `appsettings.json`:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=WearableDevice;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**⚠️ مهم:** غيّر `SecretKey` في JwtSettings!

### **4. Install NuGet Packages:**
```bash
dotnet restore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
```

### **5. Run:**
```bash
dotnet run
```

**أو من Visual Studio:** اضغط F5

---

## 🔐 **Authentication:**

### **Default Admin Account:**
```
Email: admin@wearable.com
Password: Admin@123
```

### **Test Accounts:**
```
Patient:    patient1@test.com    / Test@123
Doctor:     doctor1@test.com     / Test@123
Supervisor: supervisor1@test.com / Test@123
```

---

## 📡 **API Endpoints:**

### **Authentication:**
- `POST /api/Auth/register` - Register new user
- `POST /api/Auth/login` - Login
- `POST /api/Auth/refresh` - Refresh token
- `POST /api/Auth/revoke` - Logout
- `GET /api/Auth/me` - Current user info

### **Admin Dashboard:**
- `GET /api/Admin/users/pending` - Pending users
- `POST /api/Admin/users/approve/{id}` - Approve user
- `POST /api/Admin/users` - Create user
- `GET /api/Admin/sensors` - All sensors
- `POST /api/Admin/sensors` - Create sensor
- `GET /api/Admin/stats` - System statistics
- `GET /api/Admin/activity` - Recent activity

### **Patient:**
- `GET /api/Patient/{id}` - Patient info
- `GET /api/Patient/{id}/doctor` - Doctor info
- `GET /api/Patient/{id}/readings` - Sensor readings
- `GET /api/Patient/{id}/alerts` - Alerts
- `GET /api/Patient/{id}/stats` - Statistics

### **Doctor:**
- `GET /api/Doctor/{id}/patients` - All patients
- `GET /api/Doctor/{doctorId}/patients/{patientId}/readings` - Patient readings
- `GET /api/Doctor/{id}/all-alerts` - All alerts
- `GET /api/Doctor/{id}/priority-patients` - High priority

### **Supervisor:**
- `GET /api/Supervisor/{id}/patient` - Supervised patient
- `GET /api/Supervisor/{id}/patient-readings` - Readings
- `GET /api/Supervisor/{id}/patient-alerts` - Alerts

**📚 Full API Documentation:** `/swagger` (when running)

---

## 👥 **Roles & Permissions:**

| Feature | Patient | Doctor | Supervisor | Admin |
|---------|---------|--------|------------|-------|
| View own data | ✅ | - | - | ✅ |
| View doctor info | ✅ | ✅ | - | ✅ |
| View assigned patients | - | ✅ | - | ✅ |
| View supervised patient | - | - | ✅ | ✅ |
| Manage users | - | - | - | ✅ |
| Manage sensors | - | - | - | ✅ |
| System statistics | - | - | - | ✅ |

---

## 📡 **MQTT Integration:**

### **Configuration:**
في `MqttSubscriberService.cs` السطر 36:
```csharp
.WithTcpServer("localhost", 1883)  // غيّر للـ MQTT Broker بتاعك
```

### **Message Format:**
```json
{
  "sensor_id": 1,
  "reading": 75.0,
  "time": "2024-03-26T10:00:00"
}
```

### **Topic:**
```
sensors/test
```

---

## 🧹 **Auto Data Cleanup:**

**الإعدادات الافتراضية:**
- يشتغل كل: **ساعة**
- يحذف القراءات الأقدم من: **24 ساعة**
- يحتفظ بـ: **القراءات المرتبطة بـ Alerts**

**للتعديل:** افتح `DataCleanupService.cs`
```csharp
private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(1);
private readonly TimeSpan _dataRetentionPeriod = TimeSpan.FromHours(24);
```

---

## 🎨 **Frontend Dashboards:**

### **Patient Dashboard:**
```
http://localhost:5079/patient-dashboard.html
```

### **Doctor Dashboard:**
```
http://localhost:5079/doctor-dashboard.html
```

### **Supervisor Dashboard:**
```
http://localhost:5079/supervisor-dashboard.html
```

**📝 Note:** هذه Dashboards تستخدم SignalR للتحديثات الفورية

---

## 🧪 **Testing:**

### **1. Using Swagger:**
```
http://localhost:5079/swagger
```

### **2. Using cURL:**

**Login:**
```bash
curl -X POST "http://localhost:5079/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@wearable.com",
    "password": "Admin@123"
  }'
```

**Get System Stats (Admin only):**
```bash
curl -X GET "http://localhost:5079/api/Admin/stats" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### **3. MQTT Simulator:**

**Python:**
```python
pip install paho-mqtt
python sensor_simulator.py
```

**Mosquitto CLI:**
```bash
mosquitto_pub -h localhost -t "sensors/test" \
  -m '{"sensor_id":1,"reading":75.0,"time":"2024-03-26T10:00:00"}'
```

---

## 📁 **Project Structure:**

```
📦 Wearable Device
├── 📂 Device.Core               # Domain Models & Interfaces
├── 📂 Device.Repository         # Database & Data Access
├── 📂 Device.Service            # Business Logic
├── 📂 Wearable Device           # API & Controllers
├── 📂 wwwroot                   # Frontend Dashboards
├── 📂 Guide                     # Testing Guides
├── 📂 Documentation             # Installation Guides
├── 📄 AddUsersTable.sql         # Database Migration
├── 📄 TestData.sql              # Sample Data
└── 📄 README.md                 # This file
```

---

## 🔧 **Configuration Files:**

### **appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=WearableDevice;..."
  },
  "JwtSettings": {
    "SecretKey": "Change-This-To-Your-Own-Secret-Key-32+Chars",
    "Issuer": "WearableDeviceAPI",
    "Audience": "WearableDeviceClients",
    "ExpirationInMinutes": 60,
    "RefreshTokenExpirationInDays": 7
  }
}
```

---

## 📚 **Documentation:**

### **Installation Guides:**
- `Documentation/PHASE1_INSTALLATION_GUIDE.md` - Authentication Setup
- `Documentation/PHASE2_INSTALLATION_GUIDE.md` - Authorization & Roles

### **Testing Guides:**
- `Guide/MQTT_TESTING_GUIDE.md` - MQTT Testing
- `Guide/SIGNALR_GUIDE.md` - SignalR Setup
- `Guide/API_TEST_EXAMPLES.md` - API Examples

---

## 🎯 **Features:**

### **✅ Implemented:**
- [x] JWT Authentication
- [x] Role-Based Authorization (4 Roles)
- [x] MQTT Real-time Data Reception
- [x] SignalR Real-time Updates
- [x] Alert System
- [x] Auto Data Cleanup
- [x] Admin Dashboard
- [x] Patient Portal
- [x] Doctor Dashboard
- [x] Supervisor Portal
- [x] Comprehensive API (40+ endpoints)

### **🔜 Future Enhancements:**
- [ ] Email Notifications
- [ ] Mobile App (Flutter/React Native)
- [ ] Advanced Analytics
- [ ] ML-based Predictions
- [ ] Two-Factor Authentication
- [ ] Audit Logging
- [ ] Report Generation (PDF)

---

## 🐛 **Troubleshooting:**

### **مشكلة: Cannot connect to SQL Server**
**الحل:**
```bash
# تأكد من SQL Server شغال
# تأكد من Connection String صحيح
# تأكد من Trust Server Certificate = True
```

### **مشكلة: JWT Token Invalid**
**الحل:**
```bash
# تأكد من SecretKey في appsettings.json
# تأكد من Token مش expired
# تأكد من Authorization header: "Bearer {token}"
```

### **مشكلة: MQTT not receiving data**
**الحل:**
```bash
# تأكد من Mosquitto شغال
# تأكد من IP/Port صحيح في MqttSubscriberService.cs
# تأكد من JSON format صحيح
```

---

## 📝 **License:**

This project is licensed under the MIT License.

---

## 👨‍💻 **Developer:**

**Project:** Wearable Device Medical Monitoring System
**Version:** 1.0.0
**Date:** March 2024

---

## 📞 **Support:**

For issues and questions:
- 📧 Email: support@example.com
- 📚 Documentation: `/Documentation`
- 🐛 Issues: GitHub Issues

---

## 🎉 **Acknowledgments:**

Special thanks to:
- ASP.NET Core Team
- MQTT.NET Library
- SignalR Team
- Entity Framework Core Team

---

**Made with ❤️ for better healthcare monitoring**

# 🏥 Wearable Device Medical Monitoring System

## 📋 **Overview:**

An integrated system for monitoring wearable medical devices with:
- 🔐 JWT Authentication & Authorization
- 📡 MQTT Real-time Data Reception
- 🚨 Alert System
- 👥 Role-Based Access Control (4 Roles)
- 🧹 Automatic Data Cleanup
- 📊 Comprehensive Dashboards
- 🔄 SignalR Real-time Updates

---

## 🏗️ **Architectural Structure:**
```
Wearable Device/
├── Device.Core/              
│   ├── Models/              
│   ├── Services/            
│   ├── Settings/            
│   └── Repositories/      
│
├── Device.Repository/        
│   ├── Data/
│   │   ├── DeviceDbcontext.cs
│   │   ├── Configurations/
│   │   └── Migrations/
│   └── GenericRepository.cs
│
├── Device.Service/          
│   └── Services/
│       ├── AuthService.cs
│       ├── TokenService.cs
│       └── AlertService.cs
│
└── Wearable Device/         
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
    ├── wwwroot/             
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

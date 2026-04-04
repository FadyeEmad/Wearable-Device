# 🔐 Phase 1: Core Authentication - Installation Guide

## ✅ **ما تم إنجازه:**

### **1. Database & Models**
- ✅ `AddUsersTable.sql` - SQL Migration
- ✅ `Models/User.cs` - User Model
- ✅ Default Admin User created

### **2. JWT Configuration**
- ✅ `Settings/JwtSettings.cs` - JWT Settings Class
- ✅ `appsettings.json` - Updated with JWT config

### **3. Token Services**
- ✅ `Services/TokenService.cs` - JWT Token Generation

### **4. Authentication Service**
- ✅ `Services/IAuthService.cs` - Interface + DTOs
- ✅ `Services/AuthService.cs` - Implementation

### **5. Auth Controller**
- ✅ `Controllers/AuthController.cs` - API Endpoints

### **6. Program.cs**
- ✅ `Program.cs` - JWT Middleware Configuration

---

## 📋 **خطوات التثبيت:**

### **الخطوة 1: تحديث Database**

#### **1.1 تشغيل SQL Migration:**

افتح SQL Server Management Studio واتصل بـ Database `WearableDevice`

```sql
-- Execute the file: AddUsersTable.sql
```

**النتيجة المتوقعة:**
```
✅ Users table created successfully
✅ Default Admin user created successfully
Email: admin@wearable.com
Password: Admin@123
✅ Sample test users created (Password: Test@123)
```

#### **1.2 تحديث DbContext:**

افتح: `Device.Repository/Data/DeviceDbcontext.cs`

أضف:
```csharp
public DbSet<User> Users { get; set; }
```

**مثال كامل:**
```csharp
public class DeviceDbcontext : DbContext
{
    public DeviceDbcontext(DbContextOptions<DeviceDbcontext> options) : base(options)
    {
    }
    
    // Existing DbSets
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctor { get; set; }
    public DbSet<Supervisor> Supervisor { get; set; }
    public DbSet<WearableDevices> WearableDevice { get; set; }
    public DbSet<Sensor> Sensors { get; set; }
    public DbSet<SensorReading> SensorReadings { get; set; }
    public DbSet<Alert> Alerts { get; set; }
    public DbSet<LogAlert> LogAlerts { get; set; }
    public DbSet<SensorConfig> SensorConfigs { get; set; }
    
    // ⭐ NEW - Add this line
    public DbSet<User> Users { get; set; }
    
    // ... rest of the class
}
```

---

### **الخطوة 2: إضافة الملفات للمشروع**

#### **2.1 في Device.Core:**

```
Device.Core/
  ├─ Models/
  │   └─ User.cs ✅ (ADD THIS FILE)
  │
  ├─ Settings/
  │   └─ JwtSettings.cs ✅ (ADD THIS FILE)
  │
  └─ Services/
      └─ IAuthService.cs ✅ (ADD THIS FILE)
```

#### **2.2 في Device.Service:**

```
Device.Service/
  └─ Services/
      ├─ AuthService.cs ✅ (ADD THIS FILE)
      └─ TokenService.cs ✅ (ADD THIS FILE)
```

#### **2.3 في Wearable Device (API Layer):**

```
Wearable Device/
  ├─ Controllers/
  │   └─ AuthController.cs ✅ (ADD THIS FILE)
  │
  ├─ Program.cs ✅ (REPLACE EXISTING FILE)
  │
  └─ appsettings.json ✅ (REPLACE EXISTING FILE)
```

---

### **الخطوة 3: إضافة NuGet Packages**

افتح Terminal في مجلد الـ Solution وشغّل:

```bash
# في Wearable Device Project
dotnet add "Wearable Device/Wearable Device.csproj" package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add "Wearable Device/Wearable Device.csproj" package System.IdentityModel.Tokens.Jwt
```

**أو من Visual Studio:**
1. Tools → NuGet Package Manager → Manage NuGet Packages for Solution
2. ابحث عن: `Microsoft.AspNetCore.Authentication.JwtBearer`
3. اختار المشروع: `Wearable Device`
4. اضغط Install
5. كرر نفس الخطوات لـ: `System.IdentityModel.Tokens.Jwt`

---

### **الخطوة 4: تحديث appsettings.json**

**⚠️ مهم جداً:** غيّر `SecretKey` لـ key خاص بيك!

```json
{
  "JwtSettings": {
    "SecretKey": "غيّر ده! - لازم يكون 32 حرف على الأقل",
    "Issuer": "WearableDeviceAPI",
    "Audience": "WearableDeviceClients",
    "ExpirationInMinutes": 60,
    "RefreshTokenExpirationInDays": 7
  }
}
```

**مثال لـ SecretKey قوي:**
```
"SecretKey": "MySuper$ecretK3y!ForW3ar@bl3D3v1c3API@2024#Secure"
```

---

### **الخطوة 5: Build & Run**

```bash
dotnet build
dotnet run
```

**النتيجة المتوقعة:**
```
✅ Wearable Device API Started Successfully
📡 MQTT Subscriber Service: Active
🧹 Data Cleanup Service: Active (runs every hour)
🔐 JWT Authentication: Enabled
📊 Swagger UI: /swagger
🏥 Default Admin: admin@wearable.com / Admin@123
Now listening on: http://localhost:5079
```

---

## 🧪 **اختبار Authentication:**

### **1. افتح Swagger:**
```
http://localhost:5079/swagger
```

### **2. Register User:**

**POST** `/api/Auth/register`

Body:
```json
{
  "username": "testpatient",
  "email": "patient@test.com",
  "password": "Patient@123",
  "role": "Patient",
  "patientId": 1
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful! Your account is pending approval...",
  "accessToken": null,
  "refreshToken": null,
  "user": {
    "id": 5,
    "username": "testpatient",
    "email": "patient@test.com",
    "role": "Patient",
    "isActive": false
  }
}
```

### **3. Login (Admin):**

**POST** `/api/Auth/login`

Body:
```json
{
  "email": "admin@wearable.com",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "xYz123abc...",
  "expiresAt": "2024-03-26T12:00:00Z",
  "user": {
    "id": 1,
    "username": "Admin",
    "email": "admin@wearable.com",
    "role": "Admin",
    "isActive": true
  }
}
```

### **4. Test Protected Endpoint:**

**GET** `/api/Auth/me`

Headers:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## 🎯 **API Endpoints - Phase 1:**

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/Auth/register` | تسجيل مستخدم جديد | ❌ |
| POST | `/api/Auth/login` | تسجيل الدخول | ❌ |
| POST | `/api/Auth/refresh` | تحديث Token | ❌ |
| POST | `/api/Auth/revoke` | تسجيل الخروج | ✅ |
| GET | `/api/Auth/me` | بيانات المستخدم الحالي | ✅ |

---

## 📝 **الحسابات المتاحة للاختبار:**

| Role | Email | Password | Status |
|------|-------|----------|--------|
| Admin | admin@wearable.com | Admin@123 | Active ✅ |
| Patient | patient1@test.com | Test@123 | Active ✅ |
| Doctor | doctor1@test.com | Test@123 | Active ✅ |
| Supervisor | supervisor1@test.com | Test@123 | Active ✅ |

---

## ✅ **Checklist:**

- [ ] SQL Migration executed successfully
- [ ] Users table created
- [ ] User.cs added to Device.Core/Models
- [ ] JwtSettings.cs added to Device.Core/Settings
- [ ] IAuthService.cs added to Device.Core/Services
- [ ] AuthService.cs added to Device.Service/Services
- [ ] TokenService.cs added to Device.Service/Services
- [ ] AuthController.cs added to Wearable Device/Controllers
- [ ] Program.cs replaced
- [ ] appsettings.json updated
- [ ] NuGet packages installed
- [ ] DbContext updated with Users DbSet
- [ ] Project builds successfully
- [ ] Can login with admin@wearable.com
- [ ] Can register new user
- [ ] Protected endpoints require JWT

---

## 🐛 **Troubleshooting:**

### **مشكلة: "The type or namespace name 'User' could not be found"**
**الحل:** تأكد إن User.cs موجود في `Device.Core/Models/`

### **مشكلة: "Unable to resolve service for type 'IAuthService'"**
**الحل:** تأكد إن Program.cs فيه:
```csharp
webApplicationBuilder.Services.AddScoped<IAuthService, AuthService>();
```

### **مشكلة: "Invalid object name 'dbo.Users'"**
**الحل:** شغّل AddUsersTable.sql في SQL Server

### **مشكلة: "IDX10503: Signature validation failed"**
**الحل:** تأكد إن SecretKey في appsettings.json هو نفسه اللي بيتستخدم في Token generation

---

## 🎉 **Phase 1 Complete!**

**الخطوة التالية:** Phase 2 - Role-Based Authorization

---

**محتاج مساعدة؟** ارجع لـ IMPLEMENTATION_GUIDE.md للتفاصيل الكاملة.

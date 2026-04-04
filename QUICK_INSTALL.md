# ⚡ Quick Installation Guide

## 🚀 **خطوات التثبيت السريعة:**

### **1️⃣ Database Setup (5 دقائق)**

```sql
-- 1. افتح SQL Server Management Studio
-- 2. Execute:
CREATE DATABASE WearableDevice;
GO

-- 3. افتح AddUsersTable.sql وشغّله
-- (موجود في root folder)
```

**✅ Result:** Users table created with default admin

---

### **2️⃣ Update Connection String**

**في `appsettings.json`:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=WearableDevice;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

غيّر `YOUR_SERVER` لـ:
- `.` (لو SQL Server على نفس الجهاز)
- `localhost` 
- `server-name\instance-name`

---

### **3️⃣ Update JWT Secret Key**

**⚠️ مهم جداً!**

في `appsettings.json` غيّر:
```json
{
  "JwtSettings": {
    "SecretKey": "YOUR-SUPER-SECRET-KEY-AT-LEAST-32-CHARACTERS-LONG!!!",
    ...
  }
}
```

---

### **4️⃣ Install Packages**

**في Visual Studio:**
```
Tools → NuGet Package Manager → Package Manager Console
```

**Run:**
```powershell
Update-Database
```

**أو في Terminal:**
```bash
dotnet restore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
```

---

### **5️⃣ Update DbContext**

**في `Device.Repository/Data/DeviceDbcontext.cs`:**

أضف:
```csharp
public DbSet<User> Users { get; set; }
```

**مثال:**
```csharp
public class DeviceDbcontext : DbContext
{
    // ... existing code ...
    
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctor { get; set; }
    public DbSet<User> Users { get; set; }  // ← ADD THIS LINE
    
    // ... rest of code ...
}
```

---

### **6️⃣ Run Project**

**Visual Studio:**
- اضغط `F5`

**Terminal:**
```bash
cd "Wearable Device"
dotnet run
```

**✅ Success:**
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

### **7️⃣ Test**

**افتح:**
```
http://localhost:5079/swagger
```

**Login كـ Admin:**
```json
POST /api/Auth/login
{
  "email": "admin@wearable.com",
  "password": "Admin@123"
}
```

**Copy the `accessToken` from response**

**Test Protected Endpoint:**
```
GET /api/Admin/stats
Authorization: Bearer YOUR_TOKEN
```

---

## ✅ **Checklist:**

- [ ] SQL Server installed & running
- [ ] Database created
- [ ] AddUsersTable.sql executed
- [ ] Connection String updated
- [ ] JWT SecretKey changed
- [ ] NuGet packages installed
- [ ] DbContext updated with Users DbSet
- [ ] Project builds successfully (`dotnet build`)
- [ ] Project runs (`dotnet run`)
- [ ] Can login with admin@wearable.com
- [ ] Swagger opens at /swagger
- [ ] Can access /api/Admin/stats with token

---

## 🐛 **Common Errors:**

### **Error: "Cannot open database WearableDevice"**
**Fix:** Database لم يتم إنشاؤه - شغّل `CREATE DATABASE WearableDevice`

### **Error: "Invalid object name 'dbo.Users'"**
**Fix:** شغّل `AddUsersTable.sql`

### **Error: "The type or namespace name 'User' could not be found"**
**Fix:** تأكد من User.cs موجود في Device.Core/Models/

### **Error: "Unable to resolve service for type 'IAuthService'"**
**Fix:** تأكد من Program.cs فيه:
```csharp
webApplicationBuilder.Services.AddScoped<IAuthService, AuthService>();
```

### **Error: "IDX10503: Signature validation failed"**
**Fix:** تأكد من SecretKey في appsettings.json صحيح

---

## 📁 **Files to Add/Update:**

### **✅ Add New Files:**
```
Device.Core/
  └─ Models/User.cs
  └─ Settings/JwtSettings.cs
  └─ Services/IAuthService.cs

Device.Service/
  └─ Services/AuthService.cs
  └─ Services/TokenService.cs

Wearable Device/
  └─ Controllers/AuthController.cs
  └─ Controllers/AdminController.cs
  └─ Services/DataCleanupService.cs
```

### **✅ Replace Files:**
```
Wearable Device/
  └─ Controllers/PatientController.cs
  └─ Controllers/DoctorController.cs
  └─ Controllers/SupervisorController.cs
  └─ Program.cs
  └─ appsettings.json
```

---

## 🎯 **Next Steps:**

بعد التثبيت:
1. ✅ غيّر Default Admin Password
2. ✅ أضف Test Users
3. ✅ جرب MQTT Integration
4. ✅ افتح Dashboards في `wwwroot/`
5. ✅ اقرأ API Documentation في `/swagger`

---

## 📚 **Detailed Guides:**

- `Documentation/PHASE1_INSTALLATION_GUIDE.md` - Full Authentication Setup
- `Documentation/PHASE2_INSTALLATION_GUIDE.md` - Full Authorization Setup
- `README.md` - Complete Project Documentation

---

**Installation time: ~15 minutes** ⏱️

**Need help?** Check the full guides in `/Documentation` folder! 📚

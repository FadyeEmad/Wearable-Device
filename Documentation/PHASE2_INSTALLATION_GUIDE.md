# 🔐 Phase 2: Role-Based Authorization - Installation Guide

## ✅ **ما تم إنجازه:**

### **1. Admin Controller**
- ✅ User Management (Approve, Reject, Create, Delete, Deactivate)
- ✅ Sensor Management (CRUD operations)
- ✅ System Statistics & Analytics
- ✅ Critical Alerts Monitoring

### **2. Patient Controller**
- ✅ View own patient data
- ✅ View own doctor information
- ✅ View sensor readings (with filters)
- ✅ View alerts
- ✅ View device information
- ✅ Patient statistics

### **3. Doctor Controller**
- ✅ View assigned patients
- ✅ View patients' readings
- ✅ View patients' alerts
- ✅ Priority patients list
- ✅ Doctor statistics

### **4. Supervisor Controller**
- ✅ View supervised patient
- ✅ View patient readings
- ✅ View patient alerts
- ✅ View latest readings
- ✅ Patient statistics

---

## 📋 **خطوات التثبيت:**

### **الخطوة 1: إضافة Controllers**

انسخ الملفات الجديدة إلى:
```
Wearable Device/Controllers/
  ├─ AdminController.cs ✅ (NEW)
  ├─ PatientController.cs ✅ (REPLACE EXISTING)
  ├─ DoctorController.cs ✅ (REPLACE EXISTING)
  └─ SupervisorController.cs ✅ (REPLACE EXISTING)
```

### **الخطوة 2: Build & Run**

```bash
dotnet build
dotnet run
```

---

## 🎯 **API Endpoints Reference:**

### **1️⃣ ADMIN ENDPOINTS** (`/api/Admin`)

#### **User Management:**

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/users/pending` | Get pending approval users |
| GET | `/users?role=Patient` | Get all users (filter by role) |
| POST | `/users/approve/{id}` | Approve user |
| DELETE | `/users/reject/{id}` | Reject & delete user |
| POST | `/users` | Create new user (auto-approved) |
| PUT | `/users/{id}/role` | Update user role |
| DELETE | `/users/{id}` | Delete user |
| PUT | `/users/{id}/deactivate` | Deactivate user |
| PUT | `/users/{id}/activate` | Activate user |

#### **Sensor Management:**

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/sensors` | Get all sensors |
| POST | `/sensors` | Create sensor |
| PUT | `/sensors/{id}` | Update sensor |
| DELETE | `/sensors/{id}` | Delete sensor |

#### **System Statistics:**

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/stats` | Comprehensive system stats |
| GET | `/activity?limit=50` | Recent system activity |
| GET | `/critical-alerts?hours=24` | Critical alerts |

---

### **2️⃣ PATIENT ENDPOINTS** (`/api/Patient`)

| Method | Endpoint | Description | Who Can Access |
|--------|----------|-------------|----------------|
| GET | `/{id}` | Get patient info | Own data / Doctor / Admin |
| GET | `/{id}/doctor` | Get patient's doctor | Own data / Doctor / Admin |
| GET | `/{id}/readings` | Get sensor readings | Own data / Doctor / Admin |
| GET | `/{id}/latest-readings` | Get latest readings | Own data / Doctor / Admin |
| GET | `/{id}/alerts` | Get alerts | Own data / Doctor / Admin |
| GET | `/{id}/device` | Get device info | Own data / Doctor / Admin |
| GET | `/{id}/stats` | Get patient stats | Own data / Doctor / Admin |

**Query Parameters for `/readings`:**
- `from` - Start date (yyyy-MM-dd)
- `to` - End date (yyyy-MM-dd)
- `sensorId` - Filter by sensor
- `limit` - Max results (default: 100)

---

### **3️⃣ DOCTOR ENDPOINTS** (`/api/Doctor`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/{id}` | Get doctor info |
| GET | `/{id}/patients` | List all patients |
| GET | `/{doctorId}/patients/{patientId}/readings` | Patient readings |
| GET | `/{doctorId}/patients/{patientId}/alerts` | Patient alerts |
| GET | `/{id}/all-alerts?hours=24` | All patients' alerts |
| GET | `/{id}/stats` | Doctor statistics |
| GET | `/{id}/priority-patients?alertThreshold=3` | High priority patients |

---

### **4️⃣ SUPERVISOR ENDPOINTS** (`/api/Supervisor`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/{id}` | Get supervisor info |
| GET | `/{id}/patient` | Get supervised patient |
| GET | `/{id}/patient-readings` | Patient readings |
| GET | `/{id}/patient-alerts` | Patient alerts |
| GET | `/{id}/patient-latest-readings` | Latest readings |
| GET | `/{id}/patient-stats` | Patient statistics |

---

## 🧪 **Testing Examples:**

### **1. Admin - Approve Pending User:**

```bash
# Login as Admin first
curl -X POST "http://localhost:5079/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@wearable.com",
    "password": "Admin@123"
  }'

# Copy the accessToken from response

# Approve user
curl -X POST "http://localhost:5079/api/Admin/users/approve/5" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

**Response:**
```json
{
  "message": "User approved successfully",
  "user": {
    "id": 5,
    "username": "testpatient",
    "email": "patient@test.com",
    "role": "Patient",
    "isActive": true
  }
}
```

---

### **2. Admin - Create New User:**

```bash
curl -X POST "http://localhost:5079/api/Admin/users" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "username": "doctor_john",
    "email": "john@doctors.com",
    "password": "Doctor@123",
    "role": "Doctor",
    "doctorId": 2
  }'
```

---

### **3. Admin - Get System Stats:**

```bash
curl -X GET "http://localhost:5079/api/Admin/stats" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

**Response:**
```json
{
  "users": {
    "total": 12,
    "active": 10,
    "pending": 2,
    "byRole": {
      "admins": 1,
      "doctors": 5,
      "patients": 4,
      "supervisors": 2
    }
  },
  "medical": {
    "totalPatients": 8,
    "totalDoctors": 5,
    "totalSupervisors": 3
  },
  "devices": {
    "totalDevices": 8,
    "totalSensors": 28,
    "activeDevices": 6
  },
  "readings": {
    "totalReadings": 15478,
    "today": 245,
    "thisWeek": 1823,
    "lastHour": 12
  },
  "alerts": {
    "totalAlerts": 142,
    "today": 8,
    "thisWeek": 47,
    "highAlerts": 5,
    "lowAlerts": 3
  }
}
```

---

### **4. Patient - Get Own Data:**

```bash
# Login as Patient
curl -X POST "http://localhost:5079/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "patient1@test.com",
    "password": "Test@123"
  }'

# Get patient info (PatientId: 1)
curl -X GET "http://localhost:5079/api/Patient/1" \
  -H "Authorization: Bearer YOUR_PATIENT_TOKEN"
```

---

### **5. Patient - Get Doctor Info:**

```bash
curl -X GET "http://localhost:5079/api/Patient/1/doctor" \
  -H "Authorization: Bearer YOUR_PATIENT_TOKEN"
```

**Response:**
```json
{
  "id": 1,
  "name": "Dr. Ahmed Hassan",
  "phone": "01012345678",
  "specialization": "Cardiology",
  "totalPatients": 3
}
```

---

### **6. Patient - Get Latest Readings:**

```bash
curl -X GET "http://localhost:5079/api/Patient/1/latest-readings" \
  -H "Authorization: Bearer YOUR_PATIENT_TOKEN"
```

**Response:**
```json
{
  "deviceId": 1,
  "deviceSerial": "WD-001",
  "sensorsCount": 4,
  "readings": [
    {
      "id": 1547,
      "sensorId": 1,
      "sensorName": "Heart Rate",
      "unit": "bpm",
      "value": 75.5,
      "timeStamp": "2024-03-26T10:30:00",
      "hasAlert": false,
      "alertType": null,
      "normalRange": {
        "min": 60,
        "max": 100
      },
      "status": "Normal"
    }
  ]
}
```

---

### **7. Doctor - Get All Patients:**

```bash
# Login as Doctor
curl -X POST "http://localhost:5079/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "doctor1@test.com",
    "password": "Test@123"
  }'

# Get patients list (DoctorId: 1)
curl -X GET "http://localhost:5079/api/Doctor/1/patients" \
  -H "Authorization: Bearer YOUR_DOCTOR_TOKEN"
```

**Response:**
```json
{
  "doctorId": 1,
  "patientsCount": 3,
  "activePatients": 2,
  "patientsWithAlertsToday": 1,
  "patients": [
    {
      "id": 1,
      "name": "Mohamed Ahmed",
      "age": 35,
      "gender": "Male",
      "phone": "01012345678",
      "address": "Cairo",
      "deviceSerial": "WD-001",
      "supervisorCount": 1,
      "latestReading": {
        "timeStamp": "2024-03-26T10:30:00",
        "sensorName": "Heart Rate",
        "value": 75.5
      },
      "alertCountToday": 2,
      "totalAlerts": 15,
      "status": "Active"
    }
  ]
}
```

---

### **8. Doctor - Get Priority Patients:**

```bash
curl -X GET "http://localhost:5079/api/Doctor/1/priority-patients?alertThreshold=3" \
  -H "Authorization: Bearer YOUR_DOCTOR_TOKEN"
```

---

### **9. Supervisor - Get Supervised Patient:**

```bash
# Login as Supervisor
curl -X POST "http://localhost:5079/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "supervisor1@test.com",
    "password": "Test@123"
  }'

# Get patient info (SupervisorId: 1)
curl -X GET "http://localhost:5079/api/Supervisor/1/patient" \
  -H "Authorization: Bearer YOUR_SUPERVISOR_TOKEN"
```

---

## 🔒 **Authorization Matrix:**

| Endpoint | Patient | Doctor | Supervisor | Admin |
|----------|---------|--------|------------|-------|
| Own Patient Data | ✅ | ✅ (if assigned) | ❌ | ✅ |
| All Patients | ❌ | ✅ (assigned only) | ❌ | ✅ |
| Doctor Data | ✅ (own doctor) | ✅ (own data) | ❌ | ✅ |
| Supervised Patient | ❌ | ❌ | ✅ | ✅ |
| User Management | ❌ | ❌ | ❌ | ✅ |
| Sensor Management | ❌ | ❌ | ❌ | ✅ |
| System Stats | ❌ | ❌ | ❌ | ✅ |

---

## 📊 **Admin Dashboard Features:**

### **1. User Management:**
- View pending users awaiting approval
- Approve or reject new registrations
- Create users directly (auto-approved)
- Update user roles
- Deactivate/activate accounts
- Delete users (with safety checks)

### **2. Sensor Management:**
- View all sensors system-wide
- Create new sensors with configuration
- Update sensor details and ranges
- Delete sensors
- View last reading per sensor

### **3. System Monitoring:**
- Real-time statistics (users, readings, alerts)
- Activity feed (logins, alerts, new users)
- Critical alerts dashboard
- Patients requiring attention

---

## 🎯 **Common Use Cases:**

### **Use Case 1: New User Registration & Approval**

1. User registers via `/api/Auth/register`
2. Account created with `IsActive = false`
3. Admin logs in and checks `/api/Admin/users/pending`
4. Admin approves via `/api/Admin/users/approve/{id}`
5. User can now login successfully

### **Use Case 2: Patient Monitoring Own Health**

1. Patient logs in via `/api/Auth/login`
2. Views latest readings via `/api/Patient/{id}/latest-readings`
3. Checks alerts via `/api/Patient/{id}/alerts`
4. Views doctor info via `/api/Patient/{id}/doctor`

### **Use Case 3: Doctor Monitoring Patients**

1. Doctor logs in
2. Gets patient list via `/api/Doctor/{id}/patients`
3. Identifies priority patients with `/api/Doctor/{id}/priority-patients`
4. Views specific patient readings via `/api/Doctor/{doctorId}/patients/{patientId}/readings`
5. Checks all alerts via `/api/Doctor/{id}/all-alerts`

### **Use Case 4: Admin System Management**

1. Admin logs in
2. Checks system stats via `/api/Admin/stats`
3. Reviews critical alerts via `/api/Admin/critical-alerts`
4. Manages pending approvals via `/api/Admin/users/pending`
5. Creates new sensors via `/api/Admin/sensors`

---

## ✅ **Phase 2 Checklist:**

- [ ] AdminController.cs added
- [ ] PatientController.cs replaced
- [ ] DoctorController.cs replaced
- [ ] SupervisorController.cs replaced
- [ ] Project builds successfully
- [ ] Admin can approve users
- [ ] Admin can manage sensors
- [ ] Admin can view system stats
- [ ] Patient can view own data
- [ ] Patient can view doctor info
- [ ] Doctor can view assigned patients
- [ ] Doctor can view patient readings
- [ ] Supervisor can view supervised patient
- [ ] All authorization checks working

---

## 🎉 **Phase 2 Complete!**

**System is now fully protected with Role-Based Access Control!**

**Total Endpoints:** 30+
**Roles Implemented:** 4 (Admin, Doctor, Patient, Supervisor)
**Authorization:** ✅ Complete

---

**Next Steps:**
- Test all endpoints with different roles
- Review authorization logic
- Deploy to production environment
- Add frontend dashboards for each role

---

**Need Help?** Check the API documentation in Swagger at `/swagger`

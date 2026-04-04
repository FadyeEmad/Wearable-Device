# Wearable Device Monitoring System API

نظام لمراقبة المرضى من خلال الأجهزة القابلة للارتداء (Wearable Devices) باستخدام MQTT و ASP.NET Core Web API

## 🎯 الوظائف الأساسية

### 1. استقبال القراءات من الأجهزة
- استقبال قراءات Sensors عبر MQTT
- حفظ القراءات في قاعدة البيانات
- ربط كل قراءة بالمريض والجهاز والسنسور المناسب

### 2. نظام التنبيهات (Alerts)
- فحص القراءات تلقائياً عند الاستقبال
- مقارنة القيمة بالحدود الطبيعية (Min/Max من SensorConfig)
- إنشاء Alert عند تجاوز الحدود
- تسجيل Alert في LogAlert للأرشفة

### 3. عرض البيانات حسب المستخدم

#### للمريض (Patient):
- عرض كل قراءاته
- عرض آخر قراءة لكل sensor
- عرض التنبيهات الخاصة به

#### للطبيب (Doctor):
- عرض قائمة مرضاه
- عرض قراءات أي مريض من مرضاه
- عرض تنبيهات مريض معين
- عرض كل التنبيهات لجميع مرضاه

#### للمشرف (Supervisor):
- عرض معلومات المريض المسؤول عنه
- عرض قراءات المريض
- عرض تنبيهات المريض

---

## 📡 MQTT Configuration

### الإعدادات في `MqttSubscriberService.cs`:
```csharp
.WithTcpServer("YOUR_UBUNTU_SERVER_IP", 1883)
```

### Topic للاشتراك:
```
sensors/#
```

### صيغة الرسالة المتوقعة (JSON):
```json
{
  "sensor_id": 1,
  "reading": 38.5,
  "time": "2024-02-15T10:30:00"
}
```

---

## 🔌 API Endpoints

### Patient APIs

#### 1. Get Patient Info
```http
GET /api/Patient/{patientId}
```
**Response:**
```json
{
  "id": 1,
  "name": "Ahmed Ali",
  "age": 35,
  "gender": "Male",
  "address": "Cairo, Egypt",
  "phone": "01012345678",
  "deviceSerial": "DEV-001",
  "doctorName": "Dr. Mohamed"
}
```

#### 2. Get Patient Readings
```http
GET /api/Patient/{patientId}/readings
```
**Response:**
```json
[
  {
    "id": 1,
    "sensorId": 1,
    "sensorName": "Temperature",
    "unit": "°C",
    "value": 38.5,
    "timeStamp": "2024-02-15T10:30:00",
    "hasAlert": true,
    "alertType": "HIGH"
  }
]
```

#### 3. Get Latest Readings
```http
GET /api/Patient/{patientId}/latest-readings
```

#### 4. Get Patient Alerts
```http
GET /api/Patient/{patientId}/alerts
```

---

### Doctor APIs

#### 1. Get Doctor's Patients
```http
GET /api/Doctor/{doctorId}/patients
```

#### 2. Get Patient Readings
```http
GET /api/Doctor/{doctorId}/patients/{patientId}/readings
```

#### 3. Get Patient Alerts
```http
GET /api/Doctor/{doctorId}/patients/{patientId}/alerts
```

#### 4. Get All Patients Alerts
```http
GET /api/Doctor/{doctorId}/all-alerts
```

---

### Supervisor APIs

#### 1. Get Patient Info
```http
GET /api/Supervisor/{supervisorId}/patient
```

#### 2. Get Patient Readings
```http
GET /api/Supervisor/{supervisorId}/patient-readings
```

#### 3. Get Patient Alerts
```http
GET /api/Supervisor/{supervisorId}/patient-alerts
```

---

## 🗄️ Database Models

### Patient
- معلومات المريض الأساسية
- ربط بـ Doctor و Device و Supervisors

### WearableDevice
- الجهاز القابل للارتداء
- مرتبط بمريض واحد
- يحتوي على عدة Sensors

### Sensor
- السنسور (حرارة، نبض، ضغط، إلخ)
- مرتبط بجهاز واحد
- له Configurations و Readings

### SensorConfig
- إعدادات السنسور (Min/Max Values)
- تحدد المدى الطبيعي للقراءات

### SensorReading
- قراءة السنسور
- تحتوي على القيمة والوقت
- قد تحتوي على Alert

### Alert
- تنبيه عند تجاوز الحدود الطبيعية
- يحتوي على نوع التنبيه (HIGH/LOW)

### LogAlert
- سجل التنبيهات للأرشفة
- يحفظ تفاصيل كاملة عن التنبيه

---

## ⚙️ Setup & Installation

### 1. تحديث Connection String
في `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.; Database=WearableDevice; Trusted_Connection=true; TrustServerCertificate=true"
  }
}
```

### 2. تحديث MQTT Broker IP
في `MqttSubscriberService.cs`:
```csharp
.WithTcpServer("YOUR_MQTT_BROKER_IP", 1883)
```

### 3. Run Migrations
```bash
dotnet ef migrations add InitialCreate --project Device.Repository --startup-project "Wearable Device"
dotnet ef database update --project Device.Repository --startup-project "Wearable Device"
```

### 4. Run the Application
```bash
dotnet run --project "Wearable Device"
```

---

## 🔄 Workflow

```mermaid
graph TD
    A[Wearable Device] -->|MQTT| B[MQTT Broker]
    B -->|sensors/#| C[MqttSubscriberService]
    C --> D[Save SensorReading]
    D --> E[AlertService.CheckAndCreateAlert]
    E -->|Out of Range?| F{Check MinMax}
    F -->|Yes| G[Create Alert]
    F -->|No| H[No Action]
    G --> I[Create LogAlert]
    I --> J[Database]
    D --> J
```

---

## 📊 Alert Logic

```csharp
if (reading.Value < sensorConfig.MinValue)
{
    alertType = "LOW";
    // Create Alert & LogAlert
}
else if (reading.Value > sensorConfig.MaxValue)
{
    alertType = "HIGH";
    // Create Alert & LogAlert
}
```

---

## 🛠️ Technologies Used

- **ASP.NET Core 6.0** - Web API Framework
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **MQTTnet** - MQTT Client
- **AutoMapper** - Object Mapping
- **Swagger** - API Documentation

---

## 📝 Notes

1. كل مريض له **Device واحد فقط**
2. كل Device يمكن أن يحتوي على **عدة Sensors**
3. كل Sensor له **SensorConfig** يحدد MinValue و MaxValue
4. عند استقبال قراءة جديدة، يتم **فحصها تلقائياً**
5. إذا كانت القراءة خارج المدى الطبيعي، يتم إنشاء **Alert و LogAlert**

---

## 🚀 Future Enhancements

- [ ] إضافة Authentication & Authorization (JWT)
- [ ] إضافة Real-time Notifications (SignalR)
- [ ] إضافة Email/SMS Alerts
- [ ] إضافة Dashboard للإحصائيات
- [ ] إضافة Export للبيانات (PDF/Excel)
- [ ] إضافة Unit Tests
- [ ] إضافة Rate Limiting
- [ ] إضافة Caching (Redis)

---

## 👨‍💻 Developer

Developed with ❤️ for Healthcare Monitoring

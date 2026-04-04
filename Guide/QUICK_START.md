# 🚀 Quick Start Guide - Wearable Device API

## ملخص التحديثات ✨

### ما تم إضافته:

#### ✅ 1. Alert Service
- خدمة تلقائية للتحقق من القراءات
- إنشاء Alerts عند تجاوز الحدود الطبيعية
- تسجيل في LogAlert

#### ✅ 2. Controllers جديدة
- **PatientController**: للمريض لمشاهدة قراءاته وتنبيهاته
- **DoctorController**: للطبيب لمشاهدة بيانات مرضاه
- **SupervisorController**: للمشرف لمشاهدة بيانات المريض

#### ✅ 3. SignalR Real-Time Updates 🆕
- **مراقبة لحظية** للقراءات والتنبيهات
- **3 لوحات تحكم HTML** جاهزة (Patient, Doctor, Supervisor)
- **إشعارات فورية** عند استقبال القراءات
- **تنبيهات فورية** عند تجاوز الحدود

#### ✅ 4. DTOs
- SensorReadingResponseDto
- PatientDto
- AlertDto
- SensorReadingDto (موجود مسبقاً)

#### ✅ 5. تحسين MQTT Service
- دمج AlertService مع MQTT
- دمج SignalR للإشعارات الفورية
- حفظ القراءات تلقائياً
- التحقق من Alerts تلقائياً

#### ✅ 6. إصلاحات
- تصحيح اسم المتغير `webApplicationBuilder`
- تصحيح Connection String
- إضافة TrustServerCertificate

#### ✅ 7. ملفات توثيق
- README.md شامل
- MQTT_TESTING_GUIDE.md
- SIGNALR_GUIDE.md 🆕
- SampleData.sql

---

## 🏃 خطوات التشغيل السريعة

### 1. تحديث MQTT Broker IP
افتح ملف: `Wearable Device/MQTT/MqttSubscriberService.cs`

```csharp
// السطر 32
.WithTcpServer("YOUR_UBUNTU_SERVER_IP", 1883)
```
غيّر `YOUR_UBUNTU_SERVER_IP` بـ IP الخاص بـ MQTT Broker

### 2. تحديث Connection String (اختياري)
افتح ملف: `Wearable Device/appsettings.json`

```json
"DefaultConnection": "Server=.; Database=WearableDevice; Trusted_Connection=true; TrustServerCertificate=true"
```

### 3. تشغيل Migrations
```bash
cd "Wearable Device"
dotnet ef database update --project Device.Repository --startup-project "Wearable Device"
```

### 4. إدخال بيانات تجريبية
قم بتشغيل السكريبت: `SampleData.sql` في SQL Server

### 5. تشغيل التطبيق
```bash
dotnet run --project "Wearable Device"
```

### 6. فتح Dashboards 🆕
- **Patient:** `http://localhost:5000/patient-dashboard.html`
- **Doctor:** `http://localhost:5000/doctor-dashboard.html`
- **Supervisor:** `http://localhost:5000/supervisor-dashboard.html`

### 7. اختبار MQTT + Real-Time Updates 🆕
```bash
# أرسل قراءة طبيعية
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T10:30:00"}'

# شاهد التحديث الفوري في Dashboard!

# أرسل قراءة خطرة
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:31:00"}'

# شاهد التنبيه الفوري!
```

---

## 📋 API Endpoints الأساسية

### للمريض:
```
GET /api/Patient/1/readings          - كل القراءات
GET /api/Patient/1/latest-readings   - آخر قراءة لكل sensor
GET /api/Patient/1/alerts            - التنبيهات
GET /api/Patient/1                   - معلومات المريض
```

### للطبيب:
```
GET /api/Doctor/1/patients                      - قائمة المرضى
GET /api/Doctor/1/patients/1/readings          - قراءات مريض
GET /api/Doctor/1/patients/1/alerts            - تنبيهات مريض
GET /api/Doctor/1/all-alerts                   - كل التنبيهات
```

### للمشرف:
```
GET /api/Supervisor/1/patient                  - معلومات المريض
GET /api/Supervisor/1/patient-readings         - قراءات المريض
GET /api/Supervisor/1/patient-alerts           - تنبيهات المريض
```

---

## 🎯 كيف يعمل Alert System؟

1. **استقبال MQTT Message**
   ```json
   {"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:30:00"}
   ```

2. **حفظ في SensorReading**
   ```
   💾 Saved To Database Successfully
   ```

3. **التحقق من الحدود**
   ```
   IF reading < MinValue OR reading > MaxValue
   ```

4. **إنشاء Alert**
   ```
   🚨 ALERT Created! Sensor: Heart Rate, Value: 125.0, Type: HIGH
   ```

5. **حفظ في LogAlert**
   ```
   تسجيل كامل للحدث في LogAlerts
   ```

---

## 🔧 المشاكل الشائعة والحلول

### مشكلة: لا يتم استقبال MQTT
**الحل:**
- تأكد من تشغيل MQTT Broker
- تحقق من IP Address
- تأكد من Port 1883

### مشكلة: لا يتم إنشاء Alerts
**الحل:**
- تأكد من وجود SensorConfig للـ Sensor
- القيمة يجب أن تكون خارج المدى (MinValue/MaxValue)
- راجع الـ logs

### مشكلة: خطأ في Connection String
**الحل:**
- تأكد من إضافة `TrustServerCertificate=true`
- تحقق من اسم Database
- تأكد من تشغيل SQL Server

---

## 📊 بيانات التجربة

بعد تنفيذ `SampleData.sql`:

- **4 Doctors**
- **4 Patients**
- **4 Devices**
- **14 Sensors** (مختلف الأنواع)
- **14 SensorConfigs** (بحدود طبيعية)
- **4 Supervisors**

### Sensors Config:
- Heart Rate: 60-100 bpm
- Temperature: 36.1-37.2 °C
- Blood Oxygen: 95-100%
- Blood Pressure: 90-120 mmHg

---

## 🎓 للبدء في الاختبار

1. **أرسل قراءة طبيعية:**
```bash
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T10:30:00"}'
```

2. **أرسل قراءة غير طبيعية:**
```bash
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:31:00"}'
```

3. **تحقق من النتائج:**
```http
GET http://localhost:5000/api/Patient/1/readings
GET http://localhost:5000/api/Patient/1/alerts
```

---

## 📚 ملفات مفيدة

- `README.md` - توثيق شامل
- `MQTT_TESTING_GUIDE.md` - دليل اختبار MQTT
- `SampleData.sql` - بيانات تجريبية

---

## 🎉 جاهز للاستخدام!

كل شيء جاهز الآن! يمكنك:
✅ استقبال قراءات من MQTT
✅ حفظ القراءات تلقائياً
✅ إنشاء Alerts عند الحاجة
✅ عرض البيانات عبر API

**Happy Coding! 🚀**

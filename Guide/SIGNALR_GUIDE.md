# 📡 SignalR Real-Time Updates Guide

## نظام التحديثات اللحظية للمراقبة

تم إضافة **SignalR** للسماح بمراقبة القراءات والتنبيهات في الوقت الفعلي (Real-time).

---

## 🎯 الميزات الجديدة

### 1. مراقبة لحظية للقراءات
- استقبال القراءات فوراً عند وصولها من MQTT
- عرض تلقائي للقيم المحدثة
- لا حاجة لتحديث الصفحة

### 2. تنبيهات فورية
- إشعارات فورية عند تجاوز الحدود الطبيعية
- تمييز بصري للقراءات الخطرة
- صوت تنبيه (يمكن إضافته)

### 3. مجموعات (Groups)
- كل مستخدم ينضم لمجموعة خاصة
- المريض يرى قراءاته فقط
- الطبيب يرى قراءات جميع مرضاه
- المشرف يرى قراءات المريض المسؤول عنه

---

## 🔌 SignalR Hub Endpoint

```
ws://localhost:5000/sensorHub
```

أو عبر HTTPS:
```
wss://your-domain.com/sensorHub
```

---

## 📱 HTML Dashboards

تم إنشاء 3 لوحات تحكم جاهزة:

### 1. Patient Dashboard
**المسار:** `/patient-dashboard.html`

**الميزات:**
- عرض جميع القراءات اللحظية
- آخر قيمة لكل sensor
- قائمة التنبيهات
- تمييز القراءات الخطرة

**كيفية الاستخدام:**
1. افتح المتصفح على: `http://localhost:5000/patient-dashboard.html`
2. أدخل رقم المريض (Patient ID)
3. اضغط "اتصال"

---

### 2. Doctor Dashboard
**المسار:** `/doctor-dashboard.html`

**الميزات:**
- عرض جميع المرضى في بطاقات منفصلة
- مراقبة قراءات جميع المرضى في نفس الوقت
- عداد التنبيهات لكل مريض
- تمييز المرضى ذوي القراءات الخطرة

**كيفية الاستخدام:**
1. افتح المتصفح على: `http://localhost:5000/doctor-dashboard.html`
2. أدخل رقم الطبيب (Doctor ID)
3. اضغط "اتصال"

---

### 3. Supervisor Dashboard
**المسار:** `/supervisor-dashboard.html`

**الميزات:**
- معلومات المريض
- جميع القراءات اللحظية
- التنبيهات الخاصة بالمريض

**كيفية الاستخدام:**
1. افتح المتصفح على: `http://localhost:5000/supervisor-dashboard.html`
2. أدخل رقم المشرف (Supervisor ID)
3. اضغط "اتصال"

---

## 🔧 كيفية عمل النظام

### الـ Flow:

```
📱 Wearable Device
    ↓ MQTT
🔌 MQTT Broker
    ↓ Subscribe
📡 MqttSubscriberService
    ↓
1️⃣ حفظ في Database (SensorReading)
    ↓
2️⃣ إرسال عبر SignalR → ReceiveReading
    ↓
3️⃣ AlertService.CheckAndCreateAlert
    ↓ (إذا خارج المدى)
4️⃣ حفظ Alert + LogAlert
    ↓
5️⃣ إرسال عبر SignalR → ReceiveAlert
```

---

## 📝 SignalR Events

### Events المُرسلة من Server:

#### 1. ReceiveReading
يُرسل عند استقبال قراءة جديدة

**البيانات:**
```json
{
  "Id": 123,
  "SensorId": 1,
  "SensorName": "Heart Rate",
  "Unit": "bpm",
  "Value": 75.5,
  "TimeStamp": "2024-02-15T10:30:00",
  "PatientId": 1,
  "PatientName": "Mohamed Ahmed"
}
```

#### 2. ReceiveAlert
يُرسل عند إنشاء تنبيه جديد

**البيانات:**
```json
{
  "AlertId": 456,
  "SensorId": 1,
  "SensorName": "Heart Rate",
  "CurrentValue": 125.0,
  "AlertType": "HIGH",
  "MinNormal": 60,
  "MaxNormal": 100,
  "CreatedAt": "2024-02-15T10:30:00",
  "PatientId": 1,
  "PatientName": "Mohamed Ahmed"
}
```

#### 3. Joined
تأكيد الانضمام للمجموعة

**البيانات:**
```
"Patient_1"
```

---

### Methods المُستدعاة على Server:

#### 1. JoinPatientGroup
```javascript
await connection.invoke("JoinPatientGroup", patientId);
```

#### 2. JoinDoctorGroup
```javascript
await connection.invoke("JoinDoctorGroup", doctorId);
```

#### 3. JoinSupervisorGroup
```javascript
await connection.invoke("JoinSupervisorGroup", supervisorId);
```

#### 4. LeaveGroup
```javascript
await connection.invoke("LeaveGroup", "Patient_1");
```

---

## 💻 استخدام SignalR في JavaScript

### مثال كامل:

```javascript
// إنشاء الاتصال
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/sensorHub")
    .withAutomaticReconnect()
    .build();

// الاستماع للقراءات الجديدة
connection.on("ReceiveReading", (reading) => {
    console.log("New reading:", reading);
    // تحديث الواجهة
    updateUI(reading);
});

// الاستماع للتنبيهات
connection.on("ReceiveAlert", (alert) => {
    console.log("New alert:", alert);
    // عرض تنبيه
    showAlert(alert);
});

// بدء الاتصال
await connection.start();
console.log("Connected!");

// الانضمام لمجموعة المريض
await connection.invoke("JoinPatientGroup", 1);
```

---

## 🧪 اختبار النظام

### خطوات الاختبار:

1. **شغّل التطبيق**
```bash
cd "Wearable Device"
dotnet run
```

2. **افتح Dashboard**
- Patient: `http://localhost:5000/patient-dashboard.html`
- Doctor: `http://localhost:5000/doctor-dashboard.html`
- Supervisor: `http://localhost:5000/supervisor-dashboard.html`

3. **أرسل قراءة عبر MQTT**
```bash
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 75.5, "time": "2024-02-15T10:30:00"}'
```

4. **شاهد التحديث الفوري** في Dashboard

5. **أرسل قراءة خطرة**
```bash
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:31:00"}'
```

6. **شاهد التنبيه الفوري**

---

## 🔐 Group Mapping

| User Type | Group Name | Receives |
|-----------|------------|----------|
| Patient #1 | `Patient_1` | قراءات المريض #1 فقط |
| Doctor #1 | `Doctor_1` | قراءات جميع مرضى الطبيب #1 |
| Supervisor #1 | `Supervisor_1` | قراءات المريض المرتبط به |

---

## 📊 مثال على السيناريو الكامل

### السيناريو:
مريض رقم 1 لديه sensor قياس النبض (Heart Rate)

1. **Sensor يرسل قراءة عبر MQTT:**
```json
{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:30:00"}
```

2. **MqttSubscriberService يستقبل:**
   - يحفظ في `SensorReadings` table
   - يرسل `ReceiveReading` event عبر SignalR

3. **SignalR يرسل إلى:**
   - `Patient_1` group
   - `Doctor_1` group (إذا كان الطبيب رقم 1 مسؤول عن المريض)
   - `Supervisor_X` groups (جميع المشرفين على المريض)

4. **AlertService يفحص:**
   - القراءة 125 خارج المدى (60-100)
   - ينشئ Alert من نوع HIGH
   - يحفظ في `Alerts` + `LogAlerts`

5. **SignalR يرسل `ReceiveAlert`:**
   - لنفس المجموعات السابقة
   - مع تفاصيل التنبيه الكاملة

6. **Dashboards تتلقى:**
   - Patient Dashboard: يعرض التنبيه
   - Doctor Dashboard: يعرض التنبيه مع اسم المريض
   - Supervisor Dashboard: يعرض التنبيه

---

## 🎨 تخصيص Dashboards

### إضافة ميزات جديدة:

#### 1. صوت تنبيه:
```javascript
connection.on("ReceiveAlert", (alert) => {
    // تشغيل صوت
    const audio = new Audio('/sounds/alert.mp3');
    audio.play();
});
```

#### 2. Browser Notifications:
```javascript
if (Notification.permission === "granted") {
    new Notification("تنبيه!", {
        body: `${alert.SensorName}: ${alert.CurrentValue}`,
        icon: '/icon.png'
    });
}
```

#### 3. رسوم بيانية (Charts):
```javascript
// استخدم Chart.js أو أي مكتبة
const chart = new Chart(ctx, {
    type: 'line',
    data: {
        labels: timestamps,
        datasets: [{
            label: 'Heart Rate',
            data: values
        }]
    }
});
```

---

## 🚀 Production Deployment

### للنشر على Production:

1. **استخدم HTTPS:**
```javascript
.withUrl("https://your-domain.com/sensorHub")
```

2. **أضف Authentication:**
```javascript
.withUrl("/sensorHub", {
    accessTokenFactory: () => getToken()
})
```

3. **تحديث CORS:**
```csharp
options.AddPolicy("Production", builder =>
{
    builder.WithOrigins("https://your-domain.com")
           .AllowAnyMethod()
           .AllowAnyHeader()
           .AllowCredentials();
});
```

---

## 🐛 استكشاف الأخطاء

### مشكلة: لا يتم الاتصال بـ SignalR
**الحل:**
- تحقق من تشغيل التطبيق
- تأكد من CORS settings
- راجع console للأخطاء

### مشكلة: لا تصل القراءات
**الحل:**
- تأكد من الانضمام للمجموعة الصحيحة
- تحقق من رقم Patient/Doctor/Supervisor
- راجع الـ logs

### مشكلة: التنبيهات لا تظهر
**الحل:**
- تأكد من وجود SensorConfig
- تحقق من أن القيمة خارج المدى
- راجع AlertService logs

---

## 📚 مصادر إضافية

- [SignalR Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/introduction)
- [JavaScript Client](https://docs.microsoft.com/en-us/aspnet/core/signalr/javascript-client)
- [Groups in SignalR](https://docs.microsoft.com/en-us/aspnet/core/signalr/groups)

---

**استمتع بالمراقبة اللحظية! 🎉**

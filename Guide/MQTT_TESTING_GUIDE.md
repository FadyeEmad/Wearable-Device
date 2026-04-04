# MQTT Testing Guide

## 🧪 كيفية اختبار النظام باستخدام MQTT

### المتطلبات:
1. MQTT Broker (مثل Mosquitto)
2. MQTT Client للإرسال (مثل MQTT Explorer أو mosquitto_pub)

---

## 📡 إعداد MQTT Broker

### تثبيت Mosquitto على Ubuntu:
```bash
sudo apt update
sudo apt install mosquitto mosquitto-clients -y
sudo systemctl start mosquitto
sudo systemctl enable mosquitto
```

### التحقق من عمل Mosquitto:
```bash
sudo systemctl status mosquitto
```

---

## 📤 إرسال قراءات اختبارية

### 1. قراءة طبيعية (Heart Rate)
```bash
mosquitto_pub -h localhost -t "sensors/heartrate" -m '{"sensor_id": 1, "reading": 75.5, "time": "2024-02-15T10:30:00"}'
```
**النتيجة المتوقعة:** حفظ القراءة بدون alert (75.5 ضمن المدى 60-100)

---

### 2. قراءة عالية (High Alert - Heart Rate)
```bash
mosquitto_pub -h localhost -t "sensors/heartrate" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T10:31:00"}'
```
**النتيجة المتوقعة:** 
- حفظ القراءة
- إنشاء Alert من نوع HIGH
- إنشاء LogAlert

---

### 3. قراءة منخفضة (Low Alert - Heart Rate)
```bash
mosquitto_pub -h localhost -t "sensors/heartrate" -m '{"sensor_id": 1, "reading": 45.0, "time": "2024-02-15T10:32:00"}'
```
**النتيجة المتوقعة:**
- حفظ القراءة
- إنشاء Alert من نوع LOW
- إنشاء LogAlert

---

### 4. قراءة حرارة عالية (Temperature)
```bash
mosquitto_pub -h localhost -t "sensors/temperature" -m '{"sensor_id": 2, "reading": 39.5, "time": "2024-02-15T10:33:00"}'
```
**النتيجة المتوقعة:** Alert من نوع HIGH (فوق 37.2)

---

### 5. قراءة أكسجين منخفضة (Blood Oxygen)
```bash
mosquitto_pub -h localhost -t "sensors/oxygen" -m '{"sensor_id": 3, "reading": 88.0, "time": "2024-02-15T10:34:00"}'
```
**النتيجة المتوقعة:** Alert من نوع LOW (تحت 95)

---

### 6. إرسال عدة قراءات متتالية
```bash
# Normal readings
mosquitto_pub -h localhost -t "sensors/data" -m '{"sensor_id": 1, "reading": 72.0, "time": "2024-02-15T10:35:00"}'
mosquitto_pub -h localhost -t "sensors/data" -m '{"sensor_id": 2, "reading": 36.8, "time": "2024-02-15T10:35:10"}'
mosquitto_pub -h localhost -t "sensors/data" -m '{"sensor_id": 3, "reading": 98.0, "time": "2024-02-15T10:35:20"}'

# Abnormal readings
mosquitto_pub -h localhost -t "sensors/data" -m '{"sensor_id": 1, "reading": 140.0, "time": "2024-02-15T10:36:00"}'
mosquitto_pub -h localhost -t "sensors/data" -m '{"sensor_id": 2, "reading": 38.5, "time": "2024-02-15T10:36:10"}'
```

---

## 🔍 التحقق من النتائج

### 1. عرض القراءات في API
```http
GET http://localhost:5000/api/Patient/1/readings
```

### 2. عرض التنبيهات
```http
GET http://localhost:5000/api/Patient/1/alerts
```

### 3. عرض آخر القراءات
```http
GET http://localhost:5000/api/Patient/1/latest-readings
```

### 4. التحقق من قاعدة البيانات
```sql
-- عرض آخر 10 قراءات
SELECT TOP 10 * FROM SensorReadings ORDER BY TimeStamp DESC;

-- عرض التنبيهات
SELECT * FROM Alerts ORDER BY CreatedAt DESC;

-- عرض سجل التنبيهات
SELECT * FROM LogAlerts ORDER BY CreatedAt DESC;
```

---

## 🧪 سيناريوهات اختبار متقدمة

### سيناريو 1: مريض بحالة طارئة
```bash
# قراءات متتالية خطيرة
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 1, "reading": 150.0, "time": "2024-02-15T11:00:00"}'
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 2, "reading": 39.8, "time": "2024-02-15T11:00:10"}'
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 3, "reading": 85.0, "time": "2024-02-15T11:00:20"}'
```

### سيناريو 2: تحسن تدريجي
```bash
# قراءة سيئة ثم تحسن
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 130.0, "time": "2024-02-15T12:00:00"}'
sleep 60
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 110.0, "time": "2024-02-15T12:01:00"}'
sleep 60
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 95.0, "time": "2024-02-15T12:02:00"}'
sleep 60
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T12:03:00"}'
```

### سيناريو 3: عدة مرضى في نفس الوقت
```bash
# Patient 1
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 1, "reading": 78.0, "time": "2024-02-15T13:00:00"}'
# Patient 2
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 5, "reading": 82.0, "time": "2024-02-15T13:00:01"}'
# Patient 3
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 8, "reading": 135.0, "time": "2024-02-15T13:00:02"}'
# Patient 4
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 12, "reading": 70.0, "time": "2024-02-15T13:00:03"}'
```

---

## 📊 مراقبة Logs

### عرض logs التطبيق:
```bash
# إذا كنت تستخدم systemd
journalctl -u wearable-device -f

# أو في حالة التشغيل المباشر
# راقب output الـ console
```

### ما يجب أن تراه في الـ logs:

#### عند الاتصال بـ MQTT:
```
✅ Connected To MQTT Broker Successfully
📡 Subscribed To sensors/#
```

#### عند استقبال قراءة:
```
📩 Message Received: {"sensor_id": 1, "reading": 75.5, "time": "2024-02-15T10:30:00"}
💾 Saved To Database Successfully
```

#### عند إنشاء alert:
```
🚨 ALERT Created! Sensor: Heart Rate, Value: 125.0, Type: HIGH
```

---

## 🐛 استكشاف الأخطاء

### مشكلة: لا يتم استقبال الرسائل
**الحل:**
1. تأكد من تشغيل MQTT Broker
2. تأكد من صحة IP Address في `MqttSubscriberService.cs`
3. تحقق من الـ topic (sensors/#)

### مشكلة: لا يتم إنشاء Alerts
**الحل:**
1. تحقق من وجود SensorConfig للـ sensor
2. تأكد من أن القيمة خارج المدى الطبيعي
3. راجع الـ logs للأخطاء

### مشكلة: خطأ في حفظ البيانات
**الحل:**
1. تأكد من تشغيل SQL Server
2. تحقق من Connection String
3. تأكد من تنفيذ Migrations

---

## 🎯 نصائح للاختبار

1. **ابدأ بقراءات طبيعية** للتأكد من عمل الحفظ
2. **اختبر الـ alerts** بقراءات خارج المدى
3. **استخدم timestamps مختلفة** لتجنب التداخل
4. **راقب الـ logs** باستمرار
5. **تحقق من API responses** بعد كل إرسال

---

## 📱 استخدام MQTT Explorer

### تحميل وتثبيت:
1. قم بتحميل MQTT Explorer من: https://mqtt-explorer.com/
2. قم بتشغيل البرنامج
3. أضف اتصال جديد:
   - Name: Wearable Device
   - Host: localhost (أو IP الخاص بك)
   - Port: 1883

### إرسال رسالة:
1. اختر topic: `sensors/test`
2. اكتب الرسالة:
```json
{
  "sensor_id": 1,
  "reading": 75.5,
  "time": "2024-02-15T10:30:00"
}
```
3. اضغط Publish

---

## 🎓 ملاحظات مهمة

1. **sensor_id** يجب أن يكون موجود في قاعدة البيانات
2. **time** يجب أن يكون بصيغة ISO 8601
3. **reading** يجب أن يكون رقم (double)
4. **التنبيهات تُنشأ تلقائياً** عند تجاوز الحدود
5. **كل sensor له configuration خاص به**

---

Happy Testing! 🚀

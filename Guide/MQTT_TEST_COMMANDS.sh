# ============================================
# MQTT Test Commands - Ready to Copy & Paste
# ============================================

# IMPORTANT: Replace 'localhost' with your MQTT broker IP if needed

# ============================================
# 1. NORMAL READINGS (No Alerts)
# ============================================

# Patient 1 - Heart Rate (Normal: 60-100)
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T10:00:00"}'
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 82.5, "time": "2024-02-15T10:05:00"}'
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 68.0, "time": "2024-02-15T10:10:00"}'

# Patient 1 - Body Temperature (Normal: 36.1-37.2)
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 2, "reading": 36.8, "time": "2024-02-15T10:00:00"}'
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 2, "reading": 36.9, "time": "2024-02-15T10:05:00"}'

# Patient 1 - Blood Oxygen (Normal: 95-100)
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 3, "reading": 98.0, "time": "2024-02-15T10:00:00"}'
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 3, "reading": 97.5, "time": "2024-02-15T10:05:00"}'

# Patient 1 - Blood Pressure (Normal: 90-120)
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 4, "reading": 115.0, "time": "2024-02-15T10:00:00"}'
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 4, "reading": 110.0, "time": "2024-02-15T10:05:00"}'

# ============================================
# 2. HIGH ALERTS 🔴
# ============================================

# Patient 1 - Heart Rate TOO HIGH (> 100)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T11:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 135.0, "time": "2024-02-15T11:05:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 142.5, "time": "2024-02-15T11:10:00"}'

# Patient 1 - Temperature TOO HIGH (> 37.2)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 2, "reading": 38.5, "time": "2024-02-15T11:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 2, "reading": 39.2, "time": "2024-02-15T11:05:00"}'

# Patient 1 - Blood Pressure TOO HIGH (> 120)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 4, "reading": 145.0, "time": "2024-02-15T11:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 4, "reading": 158.0, "time": "2024-02-15T11:05:00"}'

# ============================================
# 3. LOW ALERTS 🟡
# ============================================

# Patient 1 - Heart Rate TOO LOW (< 60)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 45.0, "time": "2024-02-15T12:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 52.5, "time": "2024-02-15T12:05:00"}'

# Patient 1 - Temperature TOO LOW (< 36.1)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 2, "reading": 35.5, "time": "2024-02-15T12:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 2, "reading": 35.8, "time": "2024-02-15T12:05:00"}'

# Patient 1 - Blood Oxygen TOO LOW (< 95)
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 3, "reading": 88.0, "time": "2024-02-15T12:00:00"}'
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 3, "reading": 90.5, "time": "2024-02-15T12:05:00"}'

# ============================================
# 4. MULTIPLE PATIENTS (Doctor Dashboard Test)
# ============================================

# Patient 1 readings
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 1, "reading": 78.0, "time": "2024-02-15T13:00:00"}'
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 2, "reading": 36.7, "time": "2024-02-15T13:00:05"}'

# Patient 2 readings
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 5, "reading": 72.0, "time": "2024-02-15T13:00:10"}'
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 6, "reading": 36.9, "time": "2024-02-15T13:00:15"}'

# Patient 3 readings (with alert!)
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 8, "reading": 135.0, "time": "2024-02-15T13:00:20"}'
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 9, "reading": 37.1, "time": "2024-02-15T13:00:25"}'

# Patient 4 readings
mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 12, "reading": 68.0, "time": "2024-02-15T13:00:30"}'

# ============================================
# 5. RECOVERY SCENARIO (من حالة سيئة لحالة جيدة)
# ============================================

# Stage 1: Critical (HIGH)
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 145.0, "time": "2024-02-15T14:00:00"}'

# Wait 1 minute
sleep 60

# Stage 2: Still High
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T14:01:00"}'

# Wait 1 minute
sleep 60

# Stage 3: Borderline
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 105.0, "time": "2024-02-15T14:02:00"}'

# Wait 1 minute
sleep 60

# Stage 4: Normal (Recovery!)
mosquitto_pub -h localhost -t "sensors/recovery" -m '{"sensor_id": 1, "reading": 82.0, "time": "2024-02-15T14:03:00"}'

# ============================================
# 6. EMERGENCY SCENARIO 🚨 (Multiple Sensors Alert)
# ============================================

# All sensors critical for Patient 1
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 1, "reading": 155.0, "time": "2024-02-15T15:00:00"}'
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 2, "reading": 39.8, "time": "2024-02-15T15:00:05"}'
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 3, "reading": 85.0, "time": "2024-02-15T15:00:10"}'
mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 4, "reading": 175.0, "time": "2024-02-15T15:00:15"}'

# ============================================
# 7. ELDERLY PATIENT TEST (Patient 5 - Different Thresholds)
# ============================================

# Heart Rate (Normal for elderly: 55-95)
mosquitto_pub -h localhost -t "sensors/elderly" -m '{"sensor_id": 15, "reading": 52.0, "time": "2024-02-15T16:00:00"}'  # LOW
mosquitto_pub -h localhost -t "sensors/elderly" -m '{"sensor_id": 15, "reading": 65.0, "time": "2024-02-15T16:05:00"}'  # Normal
mosquitto_pub -h localhost -t "sensors/elderly" -m '{"sensor_id": 15, "reading": 98.0, "time": "2024-02-15T16:10:00"}'  # HIGH

# ============================================
# 8. CONTINUOUS MONITORING (Send every 5 seconds)
# ============================================

# Run this in a loop for continuous data
for i in {1..20}
do
  VALUE=$((70 + RANDOM % 30))  # Random value between 70-100
  TIMESTAMP=$(date -u +"%Y-%m-%dT%H:%M:%S")
  mosquitto_pub -h localhost -t "sensors/continuous" -m "{\"sensor_id\": 1, \"reading\": $VALUE, \"time\": \"$TIMESTAMP\"}"
  echo "Sent: $VALUE at $TIMESTAMP"
  sleep 5
done

# ============================================
# 9. BATCH TEST (All Patients, All Sensors)
# ============================================

# Send readings for all 8 patients quickly
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 5, "reading": 72.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 8, "reading": 88.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 12, "reading": 68.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 15, "reading": 58.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 19, "reading": 70.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 22, "reading": 76.0, "time": "2024-02-15T17:00:00"}'
mosquitto_pub -h localhost -t "sensors/batch" -m '{"sensor_id": 25, "reading": 62.0, "time": "2024-02-15T17:00:00"}'

# ============================================
# 10. STRESS TEST (100 readings in quick succession)
# ============================================

for i in {1..100}
do
  mosquitto_pub -h localhost -t "sensors/stress" -m "{\"sensor_id\": 1, \"reading\": $(echo "scale=1; 60 + $RANDOM % 40" | bc), \"time\": \"$(date -u +"%Y-%m-%dT%H:%M:%S")\"}"
  sleep 0.1
done

# ============================================
# NOTES:
# ============================================
# - All sensor_ids are from the TestData.sql file
# - Patient 1 uses sensors: 1, 2, 3, 4
# - Patient 2 uses sensors: 5, 6, 7
# - Patient 3 uses sensors: 8, 9, 10, 11
# - Patient 4 uses sensors: 12, 13, 14
# - Patient 5 uses sensors: 15, 16, 17, 18
# - Patient 6 uses sensors: 19, 20, 21
# - Patient 7 uses sensors: 22, 23, 24
# - Patient 8 uses sensors: 25, 26, 27, 28
#
# For Windows PowerShell, replace 'mosquitto_pub' with full path:
# C:\Program Files\mosquitto\mosquitto_pub.exe

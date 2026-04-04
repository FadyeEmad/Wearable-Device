# ============================================
# API ENDPOINTS - Testing Guide
# Copy these URLs to Postman or use cURL
# ============================================

BASE_URL=http://localhost:5000/api

# ============================================
# PATIENT ENDPOINTS
# ============================================

## 1. Get Patient Info
GET {{BASE_URL}}/Patient/1

# cURL:
curl -X GET "http://localhost:5000/api/Patient/1"

# Expected Response:
{
  "id": 1,
  "name": "Mohamed Ahmed",
  "age": 45,
  "gender": "Male",
  "address": "Cairo, Nasr City",
  "phone": "01123456789",
  "deviceSerial": "DEV-001-2024",
  "doctorName": "Dr. Ahmed Mohamed"
}

---

## 2. Get All Patient Readings
GET {{BASE_URL}}/Patient/1/readings

# cURL:
curl -X GET "http://localhost:5000/api/Patient/1/readings"

# Expected Response: Array of readings
[
  {
    "id": 1,
    "sensorId": 1,
    "sensorName": "Heart Rate",
    "unit": "bpm",
    "value": 72.5,
    "timeStamp": "2024-02-15T10:00:00",
    "hasAlert": false,
    "alertType": null
  },
  ...
]

---

## 3. Get Latest Readings for Patient
GET {{BASE_URL}}/Patient/1/latest-readings

# cURL:
curl -X GET "http://localhost:5000/api/Patient/1/latest-readings"

# Expected Response: Latest reading per sensor
[
  {
    "id": 5,
    "sensorId": 1,
    "sensorName": "Heart Rate",
    "unit": "bpm",
    "value": 82.5,
    "timeStamp": "2024-02-15T12:00:00",
    "hasAlert": false,
    "alertType": null
  },
  ...
]

---

## 4. Get Patient Alerts
GET {{BASE_URL}}/Patient/5/alerts

# cURL:
curl -X GET "http://localhost:5000/api/Patient/5/alerts"

# Expected Response:
[
  {
    "id": 1,
    "sensorId": 15,
    "sensorName": "Heart Rate",
    "currentValue": 52.0,
    "alertType": "LOW",
    "createdAt": "2024-02-15T08:00:00",
    "patientId": 5,
    "patientName": "Ali Sayed"
  }
]

---

# ============================================
# DOCTOR ENDPOINTS
# ============================================

## 5. Get Doctor's Patients
GET {{BASE_URL}}/Doctor/1/patients

# cURL:
curl -X GET "http://localhost:5000/api/Doctor/1/patients"

# Expected Response: Array of patients
[
  {
    "id": 1,
    "name": "Mohamed Ahmed",
    "age": 45,
    "gender": "Male",
    "address": "Cairo, Nasr City",
    "phone": "01123456789",
    "deviceSerial": "DEV-001-2024",
    "doctorName": "Dr. Ahmed Mohamed"
  },
  {
    "id": 2,
    "name": "Fatma Hassan",
    "age": 38,
    ...
  }
]

---

## 6. Get Patient Readings (Doctor View)
GET {{BASE_URL}}/Doctor/1/patients/1/readings

# cURL:
curl -X GET "http://localhost:5000/api/Doctor/1/patients/1/readings"

# Same response as Patient/1/readings

---

## 7. Get Patient Alerts (Doctor View)
GET {{BASE_URL}}/Doctor/1/patients/5/alerts

# cURL:
curl -X GET "http://localhost:5000/api/Doctor/1/patients/5/alerts"

---

## 8. Get ALL Alerts for ALL Doctor's Patients
GET {{BASE_URL}}/Doctor/1/all-alerts

# cURL:
curl -X GET "http://localhost:5000/api/Doctor/1/all-alerts"

# Expected Response: All alerts from all patients
[
  {
    "id": 1,
    "sensorId": 15,
    "sensorName": "Heart Rate",
    "currentValue": 52.0,
    "alertType": "LOW",
    "createdAt": "2024-02-15T08:00:00",
    "patientId": 5,
    "patientName": "Ali Sayed"
  },
  ...
]

---

# ============================================
# SUPERVISOR ENDPOINTS
# ============================================

## 9. Get Patient Info (Supervisor View)
GET {{BASE_URL}}/Supervisor/1/patient

# cURL:
curl -X GET "http://localhost:5000/api/Supervisor/1/patient"

# Expected Response: Patient info

---

## 10. Get Patient Readings (Supervisor View)
GET {{BASE_URL}}/Supervisor/1/patient-readings

# cURL:
curl -X GET "http://localhost:5000/api/Supervisor/1/patient-readings"

---

## 11. Get Patient Alerts (Supervisor View)
GET {{BASE_URL}}/Supervisor/1/patient-alerts

# cURL:
curl -X GET "http://localhost:5000/api/Supervisor/1/patient-alerts"

---

# ============================================
# POSTMAN COLLECTION (Import this JSON)
# ============================================

Save this as "WearableDevice.postman_collection.json":

{
  "info": {
    "name": "Wearable Device API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Patient",
      "item": [
        {
          "name": "Get Patient Info",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Patient/1",
              "host": ["{{baseUrl}}"],
              "path": ["Patient", "1"]
            }
          }
        },
        {
          "name": "Get Patient Readings",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Patient/1/readings",
              "host": ["{{baseUrl}}"],
              "path": ["Patient", "1", "readings"]
            }
          }
        },
        {
          "name": "Get Latest Readings",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Patient/1/latest-readings",
              "host": ["{{baseUrl}}"],
              "path": ["Patient", "1", "latest-readings"]
            }
          }
        },
        {
          "name": "Get Patient Alerts",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Patient/1/alerts",
              "host": ["{{baseUrl}}"],
              "path": ["Patient", "1", "alerts"]
            }
          }
        }
      ]
    },
    {
      "name": "Doctor",
      "item": [
        {
          "name": "Get Doctor's Patients",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Doctor/1/patients",
              "host": ["{{baseUrl}}"],
              "path": ["Doctor", "1", "patients"]
            }
          }
        },
        {
          "name": "Get Patient Readings",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Doctor/1/patients/1/readings",
              "host": ["{{baseUrl}}"],
              "path": ["Doctor", "1", "patients", "1", "readings"]
            }
          }
        },
        {
          "name": "Get Patient Alerts",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Doctor/1/patients/1/alerts",
              "host": ["{{baseUrl}}"],
              "path": ["Doctor", "1", "patients", "1", "alerts"]
            }
          }
        },
        {
          "name": "Get All Patients Alerts",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Doctor/1/all-alerts",
              "host": ["{{baseUrl}}"],
              "path": ["Doctor", "1", "all-alerts"]
            }
          }
        }
      ]
    },
    {
      "name": "Supervisor",
      "item": [
        {
          "name": "Get Patient Info",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Supervisor/1/patient",
              "host": ["{{baseUrl}}"],
              "path": ["Supervisor", "1", "patient"]
            }
          }
        },
        {
          "name": "Get Patient Readings",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Supervisor/1/patient-readings",
              "host": ["{{baseUrl}}"],
              "path": ["Supervisor", "1", "patient-readings"]
            }
          }
        },
        {
          "name": "Get Patient Alerts",
          "request": {
            "method": "GET",
            "header": [],
            "url": {
              "raw": "{{baseUrl}}/Supervisor/1/patient-alerts",
              "host": ["{{baseUrl}}"],
              "path": ["Supervisor", "1", "patient-alerts"]
            }
          }
        }
      ]
    }
  ],
  "variable": [
    {
      "key": "baseUrl",
      "value": "http://localhost:5000/api",
      "type": "string"
    }
  ]
}

---

# ============================================
# TESTING WORKFLOW
# ============================================

## Step 1: Insert Test Data
Run TestData.sql in SQL Server

## Step 2: Start the API
dotnet run

## Step 3: Test Basic Endpoints
curl -X GET "http://localhost:5000/api/Patient/1"
curl -X GET "http://localhost:5000/api/Doctor/1/patients"

## Step 4: Send MQTT Readings
mosquitto_pub -h localhost -t "sensors/test" -m '{"sensor_id": 1, "reading": 75.0, "time": "2024-02-15T10:00:00"}'

## Step 5: Check New Readings
curl -X GET "http://localhost:5000/api/Patient/1/latest-readings"

## Step 6: Send Alert-Triggering Reading
mosquitto_pub -h localhost -t "sensors/alert" -m '{"sensor_id": 1, "reading": 125.0, "time": "2024-02-15T11:00:00"}'

## Step 7: Check Alerts
curl -X GET "http://localhost:5000/api/Patient/1/alerts"
curl -X GET "http://localhost:5000/api/Doctor/1/all-alerts"

---

# ============================================
# QUICK TEST SCENARIOS
# ============================================

## Scenario 1: Patient Views Their Data
1. GET /api/Patient/1
2. GET /api/Patient/1/latest-readings
3. Open http://localhost:5000/patient-dashboard.html
4. Enter Patient ID: 1
5. Watch real-time updates!

## Scenario 2: Doctor Monitors Multiple Patients
1. GET /api/Doctor/1/patients
2. GET /api/Doctor/1/all-alerts
3. Open http://localhost:5000/doctor-dashboard.html
4. Enter Doctor ID: 1
5. Send readings for different patients
6. Watch all patients update in real-time!

## Scenario 3: Emergency Alert
1. Open all 3 dashboards (Patient, Doctor, Supervisor)
2. Send critical reading:
   mosquitto_pub -h localhost -t "sensors/emergency" -m '{"sensor_id": 1, "reading": 155.0, "time": "2024-02-15T15:00:00"}'
3. Watch alert appear on ALL dashboards instantly!

## Scenario 4: Multiple Patients Simultaneously
1. Open Doctor Dashboard (Doctor ID: 1)
2. Send readings for Patient 1 and Patient 2 quickly:
   mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 1, "reading": 78.0, "time": "2024-02-15T13:00:00"}'
   mosquitto_pub -h localhost -t "sensors/multi" -m '{"sensor_id": 5, "reading": 72.0, "time": "2024-02-15T13:00:05"}'
3. Watch both patients update in real-time!

---

# ============================================
# AVAILABLE IDs FOR TESTING
# ============================================

DOCTORS:
- ID 1: Dr. Ahmed Mohamed (has Patients 1, 2)
- ID 2: Dr. Sara Hassan (has Patients 3, 5)
- ID 3: Dr. Khaled Ali (has Patients 4, 7)
- ID 4: Dr. Mona Ibrahim (has Patient 6)
- ID 5: Dr. Youssef Mahmoud (has Patient 8)

PATIENTS:
- ID 1: Mohamed Ahmed (4 sensors: 1,2,3,4)
- ID 2: Fatma Hassan (3 sensors: 5,6,7)
- ID 3: Omar Mahmoud (4 sensors: 8,9,10,11)
- ID 4: Nour Ibrahim (3 sensors: 12,13,14)
- ID 5: Ali Sayed (4 sensors: 15,16,17,18)
- ID 6: Heba Fathy (3 sensors: 19,20,21)
- ID 7: Karim Youssef (3 sensors: 22,23,24)
- ID 8: Salma Hassan (4 sensors: 25,26,27,28)

SUPERVISORS:
- ID 1: Ahmed Family (supervises Patient 1)
- ID 2: Hassan Family (supervises Patient 2)
- ID 3: Mahmoud Son (supervises Patient 3)
- ID 4: Ibrahim Sister (supervises Patient 4)
- ID 5: Sayed Daughter (supervises Patient 5)
- ID 6: Fathy Husband (supervises Patient 6)
- ID 7: Youssef Wife (supervises Patient 7)
- ID 8: Hassan Son (supervises Patient 8)

SENSORS:
Heart Rate: 1, 5, 8, 12, 15, 19, 22, 25
Temperature: 2, 6, 9, 13, 16, 20, 23, 26
Blood Oxygen: 3, 7, 10, 14, 17, 21, 24, 27
Blood Pressure: 4, 11, 18, 28

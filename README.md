# Healthcare Clinical Data API

**Author:** Mathini Kamalanaathan

## 1. Project Title & Overview
**Healthcare Clinical Data API**

This project is a simplified healthcare clinical data service developed as a recruitment exercise. It provides a RESTful interface for managing core clinical entities, heavily inspired by the **HL7 FHIR (Fast Healthcare Interoperability Resources)** standard. The goal is to demonstrate a clean, maintainable API architecture while handling clinical data structures.

## 2. Background Research

### What is HL7?
**Health Level Seven (HL7)** is a set of international standards for the transfer of clinical and administrative data between software applications used by various healthcare providers. These standards focus on the "Application Layer" (Layer 7) of the OSI model, ensuring that different healthcare systems can communicate effectively regardless of their underlying technology stack.

### What is FHIR and why was it introduced?
**FHIR (Fast Healthcare Interoperability Resources)** is the latest generation of HL7 standards. It was introduced to bridge the gap between legacy healthcare systems and modern web development. 

Prior to FHIR, healthcare standards like HL7 v2 and v3 were often criticized for being too complex, inconsistent, or difficult to implement using modern mobile and cloud technologies. FHIR was designed from the ground up to leverage common web standards:
- **RESTful APIs** for data interaction.
- **JSON and XML** for data representation.
- **OAuth/OpenID Connect** for security.
- **Resources** (e.g., Patient, Observation) as granular, modular building blocks.

### Key differences between HL7 v2 and FHIR
| Feature | HL7 v2 | FHIR |
| :--- | :--- | :--- |
| **Communication** | Messaging-based (TCP/MLLP) | Resource-based (RESTful HTTP) |
| **Data Format** | Custom pipe-delimited (ER7) | Modern JSON, XML, or RDF |
| **Complexity** | Highly variable; heavy use of custom "Z-segments" | Strict core resources with defined extensions |
| **Developer Ease** | Requires specialized healthcare domain knowledge | Built for web developers using standard tools |
| **Primary Use** | Internal hospital workflows (ADTs, Orders) | Cross-organizational data exchange & mobile apps |

### Why is interoperability vital in healthcare?
Interoperability is the ability of different healthcare information systems to exchange and meaningfully use data. It is vital for several reasons:
- **Patient Safety:** Access to a complete medical history (allergies, medications, past procedures) prevents dangerous medical errors.
- **Efficiency:** Reduces the need for duplicate tests and manual data entry, saving time and costs for both providers and patients.
- **Care Coordination:** Enables seamless transitions of care between primary doctors, specialists, and hospitals.
- **Patient Empowerment:** Allows patients to access their own data via third-party apps, fostering better health management.

## 3. Architecture & Tech Stack

The service is built using **.NET Core Web API** following a **Layered Architecture** pattern to ensure separation of concerns and testability:

- **API Layer (Controllers):** Handles HTTP requests, input validation, and returns appropriate RESTful responses.
- **Service Layer:** Contains the business logic and orchestrates operations between the API and data layers.
- **Repository Layer:** Abstracted data access to isolate the domain logic from the persistence mechanism.
- **Data Persistence:** **In-Memory repositories** are used for this exercise to simplify evaluation and ensure the project runs immediately without external database dependencies.

## 4. Functional Scope

### Core Entities (FHIR-Inspired)
- **Patient:** Demographic information (Identifier, Name, Gender, BirthDate).
- **Encounter:** Represents a patient visit (Type: OPD/IPD/Emergency).
- **Observation:** Clinical measurements (Code: BP, HR, TEMP, Value, Unit).

### REST Endpoints
| Method | Endpoint | Description | Auth Required | Role Required |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/login` | Get JWT token (admin/password) | No | None |
| `POST` | `/api/v1/patients` | Create a new patient | **Yes** | **Admin** |
| `GET` | `/api/v1/patients/{id}` | Retrieve patient details by ID | **Yes** | Any User |
| `GET` | `/api/v1/patients/{id}/observations` | Retrieve all observations for a patient | **Yes** | Any User |
| `POST` | `/api/v1/encounters` | Create a new encounter | **Yes** | **Admin** |
| `POST` | `/api/v1/observations` | Add a clinical observation to an encounter | **Yes** | **Admin** |
| `POST` | `/api/v1/hl7` | Ingest a plain-text HL7 v2 message (Bonus) | **Yes** | **Admin** |

## 5. Sample Requests & Responses

### 5.0 Authentication (Login)
**POST** `/api/v1/auth/login`
**Request Body:**
```json
{
  "username": "admin",
  "password": "password"
}
```
**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "status": "success"
}
```
*Note: Include this token in the header of ALL requests as: `Authorization: Bearer {token}`*

**POST** `/api/v1/patients`
**Request Body:**
```json
{
  "identifier": "MRN12345",
  "name": {
    "family": "Smith",
    "given": "Jane"
  },
  "gender": "female",
  "birthDate": "1992-05-15"
}
```
**Response (201 Created):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "status": "success",
  "identifier": "MRN12345",
  "name": {
    "family": "Smith",
    "given": "Jane"
  },
  "gender": "female",
  "birthDate": "1992-05-15"
}
```

### 5.2 Create Encounter
**POST** `/api/v1/encounters`
**Request Body:**
```json
{
  "patientId": "550e8400-e29b-41d4-a716-446655440000",
  "encounterType": "OPD",
  "startDateTime": "2024-02-08T10:00:00Z"
}
```
**Response (201 Created):**
```json
{
  "id": "e3e3e3e3-e3e3-e3e3-e3e3-e3e3e3e3e3e3",
  "status": "success",
  "patientId": "550e8400-e29b-41d4-a716-446655440000",
  "encounterType": "OPD",
  "startDateTime": "2024-02-08T10:00:00Z"
}
```

### 5.3 Add Observation
**POST** `/api/v1/observations`
**Request Body:**
```json
{
  "encounterId": "e3e3e3e3-e3e3-e3e3-e3e3-e3e3e3e3e3e3",
  "code": "BP",
  "value": "120/80",
  "unit": "mmHg",
  "recordedAt": "2024-02-08T10:05:00Z"
}
```
**Response (201 Created):**
```json
{
  "id": "a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1",
  "status": "success",
  "encounterId": "e3e3e3e3-e3e3-e3e3-e3e3-e3e3e3e3e3e3",
  "code": "BP",
  "value": "120/80",
  "unit": "mmHg",
  "recordedAt": "2024-02-08T10:05:00Z"
}
```

### 5.4 Ingest HL7 v2 Message (Bonus)
**POST** `/api/v1/hl7` (Content-Type: `text/plain`)
**Request Body:**
```text
MSH|^~\&|LAB|HOSP|EHR|HOSP|202401011200||ORU^R01|MSG00001|P|2.3 
PID|1||P12345||Doe^John||19800101|M 
OBX|1|NM|BP||120/80|mmHg 
OBX|2|NM|HR||72|bpm 
```
**Response (202 Accepted)**

### 5.5 Get Patient
**GET** `/api/v1/patients/{id}`
**Response (200 OK):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "status": "success",
  "identifier": "MRN12345",
  "name": {
    "family": "Smith",
    "given": "Jane"
  },
  "gender": "female",
  "birthDate": "1992-05-15"
}
```

### 5.6 Get Patient Observations
**GET** `/api/v1/patients/{id}/observations`
**Response (200 OK):**
```json
[
  {
    "id": "a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1",
    "status": "success",
    "encounterId": "e3e3e3e3-e3e3-e3e3-e3e3-e3e3e3e3e3e3",
    "code": "BP",
    "value": "120/80",
    "unit": "mmHg",
    "recordedAt": "2024-02-08T10:05:00Z"
  }
]
```

## 6. Assumptions & Simplifications

### 1. Resource Structure
- **Flattened Models:** Real FHIR resources contain deep nesting and metadata (e.g., `meta`, `text`, `extension`). This implementation uses a flattened version focusing only on the mandatory fields requested in the brief (Identifier, Name, Gender, BirthDate).
- **Simplified Names:** FHIR supports an array of names (official, maiden, nickname). I implemented a single name object containing `family` and `given` strings for simplicity.

### 2. Relationship Management
- **Direct Referencing:** In a production FHIR server, resources are linked via "References" (e.g., `Patient/123`). This implementation uses simple `EncounterId` and `PatientId` Guids to represent foreign key relationships.
- **Stateless Persistence:** For the purpose of this exercise, an In-Memory repository is used. Data is volatile and will reset upon application restart.

### 3. HL7 Ingestion (Bonus)
- **Manual Parsing:** Instead of using a heavyweight library like NHapi, I implemented a custom "Pipe-and-Hat" parser. This demonstrates an understanding of the underlying HL7 v2 structure without adding unnecessary dependencies.
- **Limited Segments:** Only the `PID` (Patient) and `OBX` (Observation) segments are processed. Other segments like `MSH` are acknowledged but not fully mapped to the domain model.

### 4. API Functionality
- **Search Limitations:** Real FHIR supports complex search parameters (e.g., `_include`, `_revinclude`). This API provides basic filtered GET requests (e.g., `GET /patients/{id}/observations`) to meet the functional scope.
- **Missing Standard Operations:** Operations such as `Patch`, `Delete`, and `History` were omitted to prioritize the core Create and Read functionality required by the task.

### 5. Security (Enterprise-Grade)
- **JWT Authentication:** Implemented JWT Bearer authentication to protect sensitive write operations.
- **Role-Based Access:** Configured the `[Authorize]` attribute on POST endpoints to ensure only authenticated users can modify clinical data.
- **Swagger Integration:** Swagger UI is enhanced with an "Authorize" button to easily test protected endpoints using the generated JWT token.

## 7. Setup Instructions

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later).

### Running the Project
1. Navigate to the project folder:
   ```bash
   cd src/HealthcareApi.Web
   ```
2. Run the application:
   ```bash
   dotnet run
   ```
3. The API will be available at the URL shown in the console:
   - **HTTP:** `http://localhost:5161`
   - **HTTPS:** `https://localhost:7007`

### Accessing Documentation
The project includes **Swagger UI** for easy exploration of the endpoints:
- **Swagger UI (HTTPS):** `https://localhost:7007/swagger`
- **Swagger UI (HTTP):** `http://localhost:5161/swagger`
- Once the app is running, it will automatically open to the Swagger page.
- You can use the "Try it out" feature to interact with the API directly from the browser.

# Bluetooth Observer Project - Usage & Documentation

## Overview
This project consists of a .NET server application for collecting Bluetooth device observations, a test client for sending simulated data, a local SQLite database, and a web dashboard for viewing/filtering the collected data.

---

## 1. Server Application

### Description
- ASP.NET Core Web API + Razor Pages web dashboard
- Receives POST requests with Bluetooth observation records (single or batch)
- Stores records in a local SQLite database
- Provides a web dashboard for listing and filtering observations

### Running the Server
- Build and run the server project:
  ```sh
  dotnet run --project BluetoothObserver.Server
  ```
- By default, the server listens on:
  - HTTP: `http://localhost:5004`

### API Endpoints
- `POST /api/observations`  
  - Accepts a JSON array of observation records (see below)
  - Requires header: `X-Api-Key: <your-api-key>`
- `GET /api/observations`  
  - Returns all observations, supports filtering via query parameters

#### Example POST Body
```json
[
  {
    "timestamp": "2025-08-04T12:00:00Z",
    "bluetoothDeviceId": "ABC123",
    "bluetoothManufacturer": "TestManufacturer",
    "clientId": "TestClient1",
    "rssi": -60,
    "deviceName": "Device_1",
    "observationType": "advertisement",
    "location": "TestLocation",
    "metadata": "{\"test\":true}"
  }
]
```

#### Query Parameters for GET
- `clientId`, `manufacturer`, `deviceId`, `minRssi`, `from`, `to`

### Configuration (`appsettings.json`)
- `ConnectionStrings:DefaultConnection`: SQLite DB file path (default: `observations.db`)
- `ApiKey`: Secret key required in `X-Api-Key` header for POST requests
- `Logging`: Log level settings
- `AllowedHosts`: Host filtering (default: `*`)

---

## 2. Client Application

### Description
- .NET Console App
- Simulates Bluetooth scans and sends batches of records to the server
- All configuration is in `BluetoothObserver.Client/appsettings.json`

### Configuration Options
- `ServerUrl`: The full URL to the server's POST endpoint (e.g., `http://localhost:5004/api/observations`)
- `ApiKey`: The API key to use in the `X-Api-Key` header
- `ClientId`: Identifier for this client instance
- `SendIntervalSeconds`: How often to send a batch of records (in seconds)
- `RecordsPerBatch`: How many records to send in each batch

### Running the Client
- Build and run the client project:
  ```sh
  dotnet run --project BluetoothObserver.Client
  ```
- The client will output status messages for each batch sent

---

## 3. Database

- Uses SQLite (file: `observations.db` by default)
- Managed via Entity Framework Core
- Main table: `Observations`
- Schema matches the `ObservationRecord` model:
  - `Id` (int, PK)
  - `Timestamp` (datetime)
  - `BluetoothDeviceId` (string)
  - `BluetoothManufacturer` (string)
  - `ClientId` (string)
  - `Rssi` (int)
  - `DeviceName` (string)
  - `ObservationType` (string)
  - `Location` (string)
  - `Metadata` (string)

---

## 4. Web Dashboard

- Access via `http://localhost:5004` in your browser
- Features:
  - List all observations (paginated)
  - Filter by client, manufacturer, device ID, RSSI, date range
  - Sort by timestamp, RSSI, or device ID (asc/desc)
  - Pagination controls

---

## 5. Security & API Key

- All POST requests to `/api/observations` require the correct `X-Api-Key` header
- The API key is set in `BluetoothObserver.Server/appsettings.json` and must match the client configuration
- Change the default key before deploying to production

---

## 6. Extending & Customizing

- You can add more fields to the observation model by editing `BluetoothObserver.Shared/ObservationRecord.cs` and updating the server/client accordingly
- To add authentication, export, or map features, see the TODO.md for stretch goals

---

## 7. Troubleshooting

- Ensure both server and client use the same API key and compatible URLs/ports
- If using a different port, update both server launch settings and client config
- For database issues, delete `observations.db` to reset (data will be lost)

---

## 8. Project Structure

- `BluetoothObserver.Server/` - Server API & web dashboard
- `BluetoothObserver.Client/` - Test client
- `BluetoothObserver.Shared/` - Shared models
- `BluetoothObserver.Tests/` - (for future tests)
- `docs/` - Documentation

---

For more details, see the PRD.md and TODO.md files in the `docs/` folder.

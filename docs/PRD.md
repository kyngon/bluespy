# Bluetooth Observer Server - PRD

## Overview
A .NET server application that exposes an API for clients to send Bluetooth device observation records. The server stores these records in a local database and provides a web interface for users to view and filter the collected data. A test client will simulate sending Bluetooth data to the server.

## Features

### 1. API Server
- Accepts POST requests with Bluetooth observation records.
- Requires authentication or a shared secret in the POST request to prevent unauthorized data submission.
- Validates and stores records in a local database.

### 2. Data Model
Each observation record includes:
- Timestamp (UTC)
- Bluetooth Device ID (MAC address or UUID)
- Bluetooth Manufacturer
- Client ID (sender identifier)
- RSSI (signal strength)
- Device Name (if available)
- Observation Type (e.g., advertisement, scan response)
- Location (optional, if client provides)
- Additional metadata (optional)

### 3. Web Dashboard
- Lists all collected records.
- Allows filtering by time range, client, manufacturer, device ID, RSSI, etc.
- Pagination and sorting.

### 4. Test Client
- Simulates Bluetooth scans and sends data to the server API.

## Non-Functional Requirements
- Use .NET 8 (or latest LTS).
- Use Entity Framework Core for database access.
- Use SQLite for local storage.
- RESTful API using ASP.NET Core.
- Razor Pages or Blazor for the web dashboard.
- Unit and integration tests.

## Out of Scope
- Real Bluetooth scanning (test client simulates data).
- Authentication/authorization (for MVP).

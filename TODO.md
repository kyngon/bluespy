
# TODO - Bluetooth Observer Server

## Project Setup
- [x] Create solution and projects:
    - [x] Server (ASP.NET Core Web API + Web UI)
    - [x] Test Client (Console App)
    - [x] Shared Models (Class Library)
    - [ ] Tests (xUnit/NUnit)

## Server
- [x] Define data models for observation records.
- [x] Set up Entity Framework Core with SQLite.
- [x] Implement API endpoints:
    - [x] POST /api/observations (supports batch)
    - [x] GET /api/observations (with filters)
- [x] Implement web dashboard (Razor Pages):
    - [x] List records
    - [x] Filtering UI
    - [x] Pagination/sorting
    - [x] Sorting by timestamp, RSSI, device ID
- [ ] Add error handling and validation for web UI
- [ ] Add user-friendly messages for empty/failed queries

## Test Client
- [x] Implement CLI to generate and send random/simulated Bluetooth records.
- [x] Allow configuration of client ID, frequency, and record count.
- [ ] Add command-line arguments for overriding config
- [ ] Add retry logic for failed requests

## Testing
- [ ] Write unit tests for models and API logic.
- [ ] Write integration tests for API endpoints.
- [ ] Add UI tests for Razor Pages (optional)

## Documentation
- [x] Update README with setup and usage instructions.
- [x] Document API endpoints and configuration (see docs/USAGE.md)
- [ ] Add developer setup guide (dependencies, migrations, etc.)

## Stretch Goals
- [ ] Add authentication/authorization for dashboard
- [ ] Add export (CSV/JSON) functionality
- [ ] Add map/location visualization if location data is present
- [ ] Add real Bluetooth scanning support (for non-test clients)

## Additional Steps
- [ ] Review and refactor code for maintainability
- [ ] Add Dockerfile and/or deployment scripts (optional)
- [ ] Set up CI/CD for automated builds and tests (optional)

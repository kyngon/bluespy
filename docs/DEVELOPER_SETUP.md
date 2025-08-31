# Developer Setup Guide: Bluetooth Observer Project

This guide explains how to set up, build, and run the Bluetooth Observer project on Windows, macOS, and Linux.

---

## Prerequisites (All Platforms)
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or newer
- (Optional) [Git](https://git-scm.com/) for cloning the repository
- (Optional) [SQLite](https://www.sqlite.org/download.html) CLI for inspecting the database

---

## 1. Clone the Repository
```sh
git clone <your-repo-url>
cd <repo-folder>
```

---

## 2. Install .NET 8 SDK
- **Windows:** Download and run the installer from the official .NET website.
- **macOS:** Use the installer or Homebrew: `brew install --cask dotnet-sdk`
- **Linux:**
  - Ubuntu/Debian:
    ```sh
    sudo apt-get update
    sudo apt-get install -y dotnet-sdk-8.0
    ```
  - Fedora:
    ```sh
    sudo dnf install dotnet-sdk-8.0
    ```
  - See [Microsoft's docs](https://learn.microsoft.com/en-us/dotnet/core/install/linux) for other distributions.

---

## 3. Restore Dependencies
```sh
dotnet restore
```

---

## 4. Build the Solution
```sh
dotnet build
```

---

## 5. Apply Database Migrations (Server Only)
```sh
dotnet ef database update --project BluetoothObserver.Server --startup-project BluetoothObserver.Server
```
- If you get an error about missing `dotnet-ef`, install it:
  ```sh
  dotnet tool install --global dotnet-ef
  ```
  Then re-run the migration command.

---

## 6. Run the Server
```sh
dotnet run --project BluetoothObserver.Server
```
- The server will listen on `http://localhost:5004` by default.

---

## 7. Run the Client
```sh
dotnet run --project BluetoothObserver.Client
```
- The client will read its configuration from `BluetoothObserver.Client/appsettings.json`.

---

## 8. Open the Web Dashboard
- Visit [http://localhost:5004](http://localhost:5004) in your browser.

---

## Notes & Troubleshooting
- Ensure the .NET 8 SDK is in your PATH (`dotnet --version` should print 8.x.x)
- If you change the database schema, run migrations again.
- If you change ports, update both server launch settings and client config.
- For more, see `docs/USAGE.md` and `docs/PRD.md`.

---

## Platform Notes
- All code is cross-platform and should work on Windows, macOS, and Linux.
- No platform-specific code is used.
- SQLite is included via NuGet and works on all platforms supported by .NET 8.
- If you encounter file permission issues on Linux/macOS, ensure you have write access to the project directory.

---

## Optional: Visual Studio/VS Code
- You can use Visual Studio, VS Code, or JetBrains Rider on any platform.
- For VS Code, install the C# Dev Kit extension for best experience.

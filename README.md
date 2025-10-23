# SysWatch Core

## Description

SysWatch Core is a lightweight RESTful API built with C# and ASP.NET Core that provides real-time system monitoring capabilities. It exposes endpoints to fetch CPU usage, available memory, and running processes, as well as terminate selected processes. This API serves as the backend for the SysWatch Dashboard frontend application.

---

## Key Features

- Fetch real-time CPU and memory usage statistics
- Retrieve a list of active system processes
- Terminate processes by process ID (PID)
- Lightweight and modular structure for easy integration
- CORS-enabled for frontend communication

---

## Technologies Used

- **Language:** C#
- **Framework:** .NET 8 / ASP.NET Core Web API
- **Dependencies:**
  - System.Diagnostics
  - System.Diagnostics.PerformanceCounter
  - Microsoft.AspNetCore.Cors

---

## Installation Requirements

Before running the project, ensure you have:

1. .NET SDK 8.0+ installed  
   Verify installation using:
```bash
   dotnet --version
```

2. A terminal or IDE that supports C# (e.g., Visual Studio Code or Rider)

3. Windows OS (recommended for full process monitoring compatibility)

---

## Installation Instructions

1. Clone the repository:
```bash
   git clone https://github.com/yourusername/syswatch-core.git
   cd syswatch-core
```

2. Restore dependencies:
```bash
   dotnet restore
```

3. Build the project:
```bash
   dotnet build
```

4. Run the development server:
```bash
   dotnet run
```

By default, the API will run on:
```
http://localhost:5084/
```

---

## Basic Usage Examples

### Get system performance data

**Endpoint:** `GET /api/system`

**Response Example:**
```json
{
  "cpuUsage": "23.5",
  "availableMemoryMB": "6024"
}
```

### Get all running processes

**Endpoint:** `GET /api/processes`

**Response Example:**
```json
[
  {
    "id": 1234,
    "processName": "chrome",
    "memory": "250 MB"
  },
  {
    "id": 5678,
    "processName": "code",
    "memory": "180 MB"
  }
]
```

### Kill a process by ID

**Endpoint:** `DELETE /api/processes/{id}`

**Example:**
```bash
curl -X DELETE http://localhost:5084/api/processes/1234
```

---

## Features Overview

- **Process Management** – View and manage running processes
- **System Metrics** – Monitor real-time CPU and memory usage
- **Simple Integration** – Ready to connect with the React frontend
- **Modular Codebase** – Organized into endpoint modules for easy maintenance

---

## Configuration Options

You can modify the listening port or URLs by editing:
```
Properties/launchSettings.json
```

Or setting environment variables before launch:
```bash
set ASPNETCORE_URLS=http://localhost:5000
dotnet run
```

---

## Troubleshooting

### Issue: PerformanceCounter not found
**Fix:** Ensure the following package is installed:
```bash
dotnet add package System.Diagnostics.PerformanceCounter
```

### Issue: CORS errors when calling from the frontend
**Fix:** CORS policy has been enabled in `Program.cs`. If needed, adjust:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});
```

---

## Contributing Guidelines

1. Fork the repository.

2. Create a new branch for your feature or fix:
```bash
   git checkout -b feature/your-feature-name
```

3. Commit your changes with a descriptive message.

4. Submit a pull request for review.

## Related Project

**Frontend Repository:** [SysWatch Dashboard](https://github.com/Gerald-mut/syswatch-dashboard)

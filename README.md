# EMSRMS – Equipment Maintenance Service Request Management System

A web application for logging, tracking and managing equipment maintenance requests across a site – for example HVAC units, fire alarm panels, lifts, generators and CCTV. Staff can raise a fault, set its priority, assign a technician and follow it through to completion.

Built with **ASP.NET Core MVC**, **Entity Framework Core** and **SQLite**.

---

## Features

- **Home dashboard** – summary cards showing total, open, critical and completed requests
- **Full CRUD** – create, view, edit and delete service requests
- **Service request list** – all requests in one table showing equipment, asset ID, location, priority, status, technician and date
- **Priority levels** – Low, Medium, High, Critical
- **Status tracking** – Logged → In Progress → Completed (or Deferred)
- **Technician assignment** with a contact email for each request
- **Validation** – required fields, maximum lengths and email format checked on both the server (data annotations) and the client (jQuery Validation)
- **CSRF protection** – every form that changes data uses anti-forgery tokens
- **Delete confirmation** page to prevent accidental deletions
- **Seed data** – 10 example requests are added automatically the first time the app runs
- **Automatic database setup** – EF Core migrations run on startup, so no manual database step is needed
- **Responsive layout** using Bootstrap 5

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| Data access | Entity Framework Core 9 (code-first, migrations) |
| Database | SQLite (`emsrms.db`) |
| Front end | Razor views, Bootstrap 5, jQuery Validation |
| Architecture | MVC + Repository pattern with dependency injection |
| Deployment | Dockerfile included (listens on port 10000) |

## Project structure

```
EMSRMS/
├── Controllers/
│   ├── HomeController.cs             # Home, Privacy and Error pages
│   └── ServiceRequestController.cs   # Create / Read / Update / Delete for service requests
├── Models/
│   ├── ServiceRequest.cs             # Service request entity + validation rules
│   ├── AppDbContext.cs               # EF Core database context
│   └── DbInitializer.cs              # Seeds 10 example requests
├── Repositories/
│   ├── IServiceRequestRepository.cs  # Repository interface
│   └── ServiceRequestRepository.cs   # EF Core implementation
├── Views/
│   ├── ServiceRequests/              # Index, Create, Details, Edit, Delete
│   ├── Home/
│   └── Shared/                       # Layout, validation scripts, error page
├── Migrations/                       # EF Core migrations (InitialCreate)
├── wwwroot/                          # CSS, JS, Bootstrap, jQuery
├── Dockerfile/Dockerfile
└── Program.cs                        # App setup, DI, migrations + seeding on startup
```

## Data model

Each **ServiceRequest** stores:

| Field | Rules |
|---|---|
| Equipment Name | Required, max 100 characters |
| Asset ID | Required, max 20 characters (e.g. `EQP-78452`) |
| Location / Building | Required, max 100 characters |
| Fault Description | Required, max 500 characters |
| Priority Level | Required – Low / Medium / High / Critical |
| Request Date | Required |
| Maintenance Status | Required – Logged / In Progress / Completed / Deferred |
| Assigned Technician | Required, max 100 characters |
| Contact Email | Required, valid email address |

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 or VS Code (optional)

### Run locally
```bash
git clone https://github.com/LuanMcShane1/EMSRMS.git
cd EMSRMS
dotnet run
```
Then open the URL shown in the terminal (by default `http://localhost:5293` or `https://localhost:7085`) and click **Service Requests** in the navigation bar.

The SQLite database is created and filled with sample data automatically on first run.

### Run with Docker
```bash
docker build -f Dockerfile/Dockerfile -t emsrms .
docker run -p 10000:10000 emsrms
```
Then open `http://localhost:10000`.

## Author
Luan McShane – Computer Science, Ulster University

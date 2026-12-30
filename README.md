# EMSRMS

[![Build and test](https://github.com/LuanMcShane1/EMSRMS/actions/workflows/ci.yml/badge.svg)](https://github.com/LuanMcShane1/EMSRMS/actions/workflows/ci.yml)

A web app for reporting broken equipment and tracking the repair, from lifts and boilers to CCTV. Staff log a fault, set its priority, assign a technician and follow it through to completion. The name is short for Equipment Maintenance Service Request Management System.

Built with ASP.NET Core MVC (.NET 10), Entity Framework Core and SQLite.

![List of maintenance requests with search and filters](docs/requests.png)

## Features

- Create, view, edit and delete maintenance requests
- Search by equipment, asset ID, location or technician, and filter by status or priority
- Home page showing how many requests are open, critical and completed
- 10 example requests, added the first time it runs

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/LuanMcShane1/EMSRMS.git
cd EMSRMS
dotnet run --launch-profile http
```

Then open http://localhost:5293. The database is created for you.

Or use Docker, then open http://localhost:10000:

```
docker build -t emsrms .
docker run -p 10000:10000 -v emsrms-data:/data emsrms
```

## Tests

```
dotnet test tests/EMSRMS.Tests
```

The tests start the whole app with a temporary database and submit real forms to it. GitHub Actions runs them on every push.

## How it's organised

| Folder | What it does |
| --- | --- |
| `Controllers` | Handles each page request |
| `Models` | The service request, its validation rules and the database context |
| `Repositories` | All database queries, behind an interface so controllers don't depend on Entity Framework |
| `Views` | The pages |
| `Migrations` | Database schema changes, applied on startup |

## Security

- **Input is checked on the server**, including dropdown values, because a browser's checks can be bypassed.
- **Forms carry anti-forgery tokens**, so another site can't submit them for you.
- **SQL injection is prevented** by Entity Framework's parameterised queries.
- **A Content Security Policy** blocks injected scripts and stops other sites framing the app.
- **The Docker container runs as an unprivileged user** that can only write to its data folder.

## Limitations

There are no user accounts, so anyone who can open the app can change requests. It needs a login with staff and technician roles before real use.

# ECOFLOW GHANA

Intelligent Waste Collection & Environmental Monitoring System — a dark-teal, responsive environmental operations dashboard.

## Technology
- ASP.NET Core 10 Web API (C#)
- Genuine custom C# Doubly Linked List for report records
- HTML5, CSS3, JavaScript ES modules
- Three.js interactive 3D smart-city scene
- JSON file persistence (`Data/reports.json`, `Data/collections.json`)

## Requirements
- Windows 10/11
- Visual Studio 2026 with **ASP.NET and web development** workload
- .NET 10 SDK
- Internet connection on first launch for Three.js and Google Fonts CDN resources

## Open in Visual Studio
1. Extract the project folder.
2. Open `EcoFlowGhana.csproj` in Visual Studio 2022 (or create/open a solution and add this project).
3. Allow Visual Studio to restore the .NET SDK dependencies.
4. Select the `EcoFlowGhana` launch profile.
5. Press **Ctrl+F5** (or F5).
6. Browse to `http://localhost:5080` if the browser does not open automatically.

The API health endpoint is `http://localhost:5080/api/health`.

## Run from a terminal
```powershell
cd path\to\ecoflow-ghana
dotnet restore
dotnet run --urls http://localhost:5080
```

## Implemented API
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/health` | API and linked-list health |
| GET | `/api/reports` | List and filter reports |
| GET | `/api/reports/{id}` | Find by report ID |
| POST | `/api/reports` | Insert report at tail |
| PATCH | `/api/reports/{id}/status` | Update report status |
| DELETE | `/api/reports/{id}` | Delete report node |
| GET | `/api/reports/traverse/forward` | HEAD-to-TAIL traversal |
| GET | `/api/reports/traverse/backward` | TAIL-to-HEAD traversal |
| GET | `/api/analytics` | Report analytics |
| GET | `/api/collections` | Vehicles and teams |
| POST | `/api/collections/vehicles` | Register vehicle |
| POST | `/api/collections/teams` | Register team |
| POST | `/api/collections/assign` | Assign report to team |

## Doubly Linked List
`DataStructures/DoublyLinkedList.cs` implements nodes with `Previous` and `Next` references and maintains `Head`, `Tail`, and `Count`. It supports insertion at beginning/end/position, deletion by predicate (used for report ID), search, update, forward traversal and backward traversal. `ReportStore` uses this list as the in-memory source of truth and writes its ordered contents to `Data/reports.json` after mutations.

## Notes and production hardening
This is a functional demonstration foundation, not yet a production-secure public service. Before real public deployment, add authentication/authorization, role policies, image upload storage, input rate limits, audit logs, database backups, HTTPS-only configuration, privacy notice/consent, and managed persistent storage. The current image field records the selected filename; it does not upload image bytes. Collection assignment changes the report status and validates the team; a full assignment history and route dispatch workflow are future enhancements. The 3D scene is an illustrative smart-city visualization, not a live GIS map or live vehicle telemetry feed.

## Vercel deployment (frontend)
This repository includes `vercel.json` for deploying the static frontend in `wwwroot` to Vercel. Import the GitHub repository into Vercel and deploy with the project root set to the repository root. Vercel will serve the frontend; it does **not** run this ASP.NET Core API as a persistent .NET web service.

Before the deployed frontend can use live report data, deploy the ASP.NET Core API to a .NET-compatible host and set `window.ECOFLOW_API_BASE` in `wwwroot/config.js` to that API's HTTPS origin. The API must allow the Vercel site's origin through CORS. Until that is configured, the frontend shows preview/sample data and is not a live multi-user system. JSON files on an ephemeral server filesystem are not suitable for durable production storage.

## Production deployment checklist
1. Push this repository to a GitHub repository you control.
2. Import that repository in Vercel; Vercel will assign an available `*.vercel.app` URL after a successful deployment.
3. Deploy the ASP.NET Core API separately to a .NET-compatible host, configure persistent storage, authentication, HTTPS and CORS.
4. Set `window.ECOFLOW_API_BASE` in `wwwroot/config.js` to the API's public HTTPS origin and redeploy the frontend.
5. Verify `/api/health`, report creation, status updates, deletion and linked-list traversal against the deployed API.

No Vercel deployment or domain has been created yet. A Vercel URL is assigned only after a successful authenticated deployment. The default `*.vercel.app` address is free; a custom domain requires registration and DNS configuration.

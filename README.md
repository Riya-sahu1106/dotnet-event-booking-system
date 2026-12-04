# EventSphere 360

A practical full-stack Event Management System starter for the XYZ Events Pvt Ltd capstone.

## Stack
- ASP.NET Core Web API (.NET 10)
- SQL Server Express + Entity Framework Core
- ASP.NET Core Identity + JWT
- React + Vite
- Postman collection included

## Included features
- Participant registration and JWT login
- Roles: Admin, Organiser, Participant
- Public list of published events
- Organiser/Admin event create, edit, publish and delete
- Participant event booking, cancellation and booking history
- Capacity checks and duplicate-booking prevention
- Basic dashboard statistics
- React frontend for login, event listing, booking, and organiser event creation

## Important
This is a complete **working MVP baseline**, not a claim that Azure deployment, CI/CD, QR tickets, waitlist, or production security hardening are already complete. Test it locally, then add those capstone extras if time allows.

## Requirements
- .NET 10 SDK
- SQL Server Express running (`.\SQLEXPRESS`)
- Node.js 20+ and npm
- VS Code

## 1. Open the project
Extract the ZIP. Open the `EventSphere360` folder in VS Code.

## 2. Configure SQL Server
The API connection string is in:
`EventSphere360.API/appsettings.json`

Default:
`Server=.\\SQLEXPRESS;Database=EventSphere360DB;Trusted_Connection=True;TrustServerCertificate=True;`

This assumes your SQL Server instance is `SQLEXPRESS` and your database is `EventSphere360DB`.

## 3. Run the backend
Open a VS Code terminal:

```powershell
cd EventSphere360.API
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

If `dotnet-ef` is already installed, skip the install command. Use the actual HTTP/HTTPS URL printed by `dotnet run`. Swagger is available at `/swagger` in Development.

The app seeds `Admin` and `Organiser` roles, one development admin, one development organiser, and sample events. Development credentials are in `appsettings.json`. Change them before sharing/deploying:
- Admin: `admin@eventsphere.local` / `Admin@12345`
- Organiser: `organiser@eventsphere.local` / `Organiser@12345`

New public registrations always receive the Participant role.

## 4. Run the frontend
Open a second terminal:

```powershell
cd EventSphere360.Client
npm install
npm run dev
```

Open the local URL printed by Vite (usually `http://localhost:5173`).

If the API is not running on `http://localhost:5000`, update `VITE_API_URL` in `EventSphere360.Client/.env`.

## 5. Postman
Import `postman/EventSphere360.postman_collection.json` into Postman.
Set collection variable `baseUrl` to your API base URL, for example `http://localhost:5000`.
Run in this order:
1. Register Participant (or use the seeded Organiser/Admin credentials for login)
2. Login as Organiser
3. Create Event
4. Get Events
5. Login as Participant
6. Book Event
7. My Bookings
8. Cancel Booking

The Login requests save the JWT token into the collection variable `token`. Authenticated requests use `Bearer {{token}}`.

## 6. Git
From the solution root:

```powershell
git init
git add .
git commit -m "Initial EventSphere 360 MVP"
```

Create an empty GitHub repository, then add its remote and push using the URL GitHub gives you.

## Troubleshooting
- **Port differs:** use the URL shown by `dotnet run`; update `VITE_API_URL` and Postman `baseUrl`.
- **SQL connection error:** check Windows Services for `SQL Server (SQLEXPRESS)`, confirm SSMS connects to `.\SQLEXPRESS`, and confirm the connection string.
- **Build says apphost.exe is in use:** stop the running API terminal with `Ctrl+C`, then build again.
- **CORS error:** ensure the frontend URL is `http://localhost:5173` or update the CORS policy in `Program.cs`.
- **JWT error:** use the token returned by Login and send `Authorization: Bearer <token>`.

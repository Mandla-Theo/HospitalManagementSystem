# Hospital Management System

Summary
-------
Hospital Management System is a Razor Pages application (ASP.NET Core, .NET 10) that provides basic hospital operations: user authentication (Identity), role-based access (Administrator, Doctor, Nurse, Receptionist), appointment booking, patient records, and medical records management.

This repository includes:
- Razor Pages UI under `Pages/` (Admin and Doctor pages)
- Entity Framework Core models under `Models/`
- Identity integration under `Areas/Identity/`
- API controllers under `Controllers/`
- EF Core migrations under `Migrations/`

Prerequisites
-------------
- .NET 10 SDK (install from https://dotnet.microsoft.com)
- Visual Studio 2022/2026 or VS Code (with C# extension). Visual Studio Community 2026 is used in development.
- A SQL Server instance (SQL Server, SQL Server Express, or LocalDB). Alternatively you can run SQL Server in Docker.
- (Optional) dotnet-ef tool for applying migrations from CLI: `dotnet tool install --global dotnet-ef`

Configuration
-------------
1. Clone the repository:

   git clone <repo-url>
   cd HospitalManagementSystem

2. Configure the database connection in appsettings.json (or user secrets / environment variables). Example using LocalDB:

   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HospitalManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }

Or using SQL Server Docker container:

1. docker run -e SA_PASSWORD=Your_strong_password1 -e ACCEPT_EULA=Y -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
2. Use connection string: Server=localhost,1433;Database=HospitalManagementDb;User Id=sa;Password=Your_strong_password1;

Database setup (migrations & seed)
---------------------------------
This project contains migrations and a small seeding routine.

From the project root you can run:

1. Ensure dotnet-ef is available (optional):

   dotnet tool install --global dotnet-ef

2. Build the solution and apply migrations:

   dotnet build
   dotnet ef database update --project HospitalManagementSystem.csproj

   Or run the app; SeedData.InitializeAsync will call context.Database.MigrateAsync() automatically on startup.

Running the app
---------------
- From Visual Studio: open the solution and press F5 (or Run) to start with IIS Express or the selected profile.
- From the CLI:

  dotnet run --project HospitalManagementSystem.csproj

Default accounts / seeded data
------------------------------
- The application seeds Departments and creates a default Administrator account in Program.cs:
  - Email: admin@hospital.com
  - Password: Admin@123

Notes about roles and doctors
-----------------------------
- Roles created: Administrator, Receptionist, Doctor, Nurse (seeded on startup).
- When a user registers as a Doctor (self-registration), the app will automatically create or link a Doctor profile in the Doctors table.
- When an Administrator adds a Doctor via the admin UI, the code ensures a corresponding ApplicationUser is created (or an existing one is linked) and assigned the Doctor role. This helps enforce a 1:1 mapping between ApplicationUser and Doctor where possible.

Key pages
---------
- /Admin/Appointments — appointment list, filters, new appointment
- /Admin/AddAppointment — create appointment page with calendar
- /Admin/ViewPatient — view patient details, vital signs and medical records
- /DoctorPages/DoctorDashboard — doctor's daily schedule and "Add Medical Record"
- /DoctorPages/EditRecord — edit medical record (doctors only)

Development notes
-----------------
- EF Core models live in Models/ and Areas/Identity/Data/ApplicationDbContext.cs configures relationships.
- The project uses server-side Razor Pages and client-side JS for calendar (FullCalendar) and appointment interactions.
- Medical records are stored in a MedicalRecords table and linked to Patient, Doctor and optionally an Appointment.

Troubleshooting
---------------
- If appointments don't appear on the Doctor dashboard:
  - Ensure the logged-in user has the Doctor role and the corresponding Doctor.UserId matches the ApplicationUser.Id.
  - Ensure there are Appointment rows for that doctor and the date filter (dashboard shows today's appointments by default).
- If migrations fail:
  - Make sure DefaultConnection is valid and SQL Server is reachable.
  - Inspect Migrations/ for pending changes.
- If a doctor profile or user is missing or duplicated:
  - Check Doctors table for rows with UserId null. Use admin UI to link or create accounts.

Contributing
------------
- Fork the repo and create a feature branch.
- Keep changes small and focused; add migrations only if schema changes.
- Run the app locally and verify functionality before submitting a PR.

Contact
-------
For questions, open an issue in the repository or contact the project maintainer.
email:mandlatheo15@gmail.com
contacts:+27664623284


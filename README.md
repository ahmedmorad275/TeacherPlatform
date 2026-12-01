# TeacherPlatform API

Backend API for managing a teacher's students, groups and classes, built with **ASP.NET Core** and a layered (Clean Architecture style) structure.

> **Status: in progress.** The core flows below work at the API and service level. Exams, messaging, announcements and file uploads exist in the domain model but are not exposed yet.

## Implemented

- **Auth**: JWT access tokens and refresh tokens (`AuthController`)
- **Student registration**: registration requests with approval (`StudentRegistrationController`)
- **Group transfer**: transfer requests between groups (`GroupTransferController`)
- **Schedules and sessions**: weekly schedules and individual sessions (`ScheduleController`, `SessionController`)
- **Attendance**: per-session attendance tracking (`AttendanceController`)
- **Payments**: student payment records (`PaymentController`)

## In the domain model, not built yet

- Exams, questions, attempts and answers
- Conversations and messages
- Announcements and notifications
- File storage

## Structure

```
TeacherPlatform.Domain          Entities, enums
TeacherPlatform.Application     Service and repository interfaces, services
TeacherPlatform.Infrastructure  Data access and implementations
TeacherPlatform.API             Controllers, Program.cs
```

## Tech

C#, ASP.NET Core, Entity Framework Core, JWT.

## Run locally

1. Install the .NET SDK.
2. Set your database connection string and JWT key in `appsettings.Development.json` (or user secrets).
3. `dotnet run --project TeacherPlatform.API`

## Author

Ahmed Morad, [GitHub](https://github.com/ahmedmorad275), [LinkedIn](https://www.linkedin.com/in/ahmedmorad275)

# Doctor Management System

Backend for a doctor appointment booking system, built with ASP.NET Core and Entity Framework Core.

## What it does

- Doctor, patient, appointment and user models with EF Core migrations
- Authentication endpoints (`AuthController`) and appointment booking endpoints (`AppointmentController`)
- Runs on an in-memory database that seeds itself with sample doctors, patients and appointments on every start, so there is nothing to install and no connection string to configure

## Requirements

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)

## Run it

```bash
dotnet run
```

The API starts on `http://localhost:5293`. The seeded data is in Arabic (doctors, patients and appointments), so you can register a user and book an appointment immediately.

## Project layout

```
Controllers/API/   Auth and appointment endpoints
DTOs/              Request and response models
Models/            Doctor, Patient, Appointment, User
Data/              AppDbContext and seeding
Migrations/        EF Core migrations
Views/             Razor views
```

## Note on the client

The Flutter mobile client for this backend is not part of this repository yet. The README previously pointed at a `doctor_mobile_app` folder that is not here; the API above is complete and runs on its own.

# Student Registration MVC

An ASP.NET Core MVC student registration app using PostgreSQL, Npgsql, jQuery, and Bootstrap.

## Requirements

- .NET 8 SDK
- PostgreSQL
- pgAdmin or another PostgreSQL SQL client

## Database setup

1. In pgAdmin, open the Query Tool connected to the default `postgres` database. Run `Database/01_create_database.sql` once. If `student_registration_db` already exists, skip this step.
2. Connect to `student_registration_db`, open its Query Tool, and run `Database/02_create_table_and_procedures.sql`.

The second script creates the `students` table and the `update_student` and `delete_student` procedures.

## Configure the app

From the project directory, set the connection string with .NET user-secrets. Replace the username and password with your local PostgreSQL credentials:

```bash
dotnet user-secrets set 'ConnectionStrings:StudentDb' 'Host=localhost;Port=5432;Database=student_registration_db;Username=postgres;Password=YOUR_PASSWORD'
```

Do not put your actual database password in `appsettings.json` or commit it to source control. User-secrets stores development credentials outside the project.

## Run

From the project directory:

```bash
dotnet restore
dotnet run
```

Open the localhost URL printed by `dotnet run` and select **Student Registration**, or navigate to `/Students/Create`.

## Features

- Student registration with client-side and server-side validation
- AJAX submission and student list on the registration screen
- Edit and Delete actions that call PostgreSQL stored procedures

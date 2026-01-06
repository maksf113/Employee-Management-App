# Employee Manager App

A full-stack application for managing employee records, featuring a .NET Web API backend and an Angular frontend.

![App Screenshot](images/1.png)
![App Screenshot](images/2.png)

## Features

- **CRUD Operations**: Create, Read, Update, and Delete employee records.
- **Data Seeding**: Automatically populates the database with sample data on startup.
- **In-Memory Database**: Uses Entity Framework Core with an in-memory provider for quick testing.
- **Form Validation**: Client-side validation for required fields and formats (email, phone).

## Tech Stack

### Backend

- **Framework**: ASP.NET Core Web API
- **Database**: Entity Framework Core (In-Memory)
- **Documentation**: Swagger UI
- **Pattern**: Repository Pattern

### Frontend

- **Framework**: Angular (Standalone Components)
- **Styling**: Bootstrap
- **Routing**: Angular Router

## Getting Started

### Backend

1.  Navigate to the backend directory.
2.  Run the application:
    ```bash
    dotnet run
    ```
    The API will start (defaulting to `https://localhost:7163` or similar, check `launchSettings.json` or console output).

### Frontend

1.  Navigate to the frontend directory (`src — kopia`).
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Start the development server:
    ```bash
    ng serve
    ```
4.  Open your browser to `http://localhost:4200`.

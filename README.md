# Student Management (Learning Project)

This repository contains a personal learning project for ASP.NET MVC: a simple Student Management System implemented without any database integration. The goal is to practice MVC patterns, Razor views, model validation, and basic CRUD workflows.

## Key points

- **Purpose:** Learning project (practice ASP.NET MVC and Razor).
- **Data storage:** In-memory collection (no database). Data resets when the app stops.
- **Target framework:** .NET Framework 4.7.2
- **C# language level used in the project:** 7.3

## Tech stack

- **Backend:** ASP.NET MVC (controllers, models, actions for CRUD)
- **Frontend:** Razor views (`.cshtml`) and Bootstrap for responsive UI
- **Development environment:** Visual Studio

## Features

- Create (Add) a student record
- Read (View all) student records in a table
- Update (Edit) a student record
- Delete a student record
- Model validation using data annotations (e.g., required fields, email format, roll number pattern, marks range)

## Important files and structure

- `Models/Student.cs` — Student model with validation attributes
- `Controllers/StudentController.cs` — MVC controller implementing CRUD actions
- `Views/Student/Index.cshtml` — Listing view
- `Views/Student/Edit.cshtml` — Edit view
- `Views/Student/_StudentForm.cshtml` — Partial used for Create/Edit form
- `Content/index.css` — Custom styles
- `App_Start/BundleConfig.cs` — Bundling and minification configuration

## How to run

1. Clone the repository:
   - `git clone https://github.com/Sayan0361/Student_Management.git`
2. Open the solution in Visual Studio.
3. Ensure the project targets `.NET Framework 4.7.2` (the project already targets it).
4. Build the solution and start the app using **F5** (or **Debug > Start Debugging**). The app will open in your browser; navigate to the Student pages (e.g., `/Student`) to add, view, edit, and delete records.

## Notes and limitations

- This project stores data in-memory for demonstration and learning. All changes are lost when the application shuts down or is recycled.
- Email validation currently restricts to Gmail addresses and roll numbers follow a specific pattern as part of learning validation scenarios—adjust as needed.


---


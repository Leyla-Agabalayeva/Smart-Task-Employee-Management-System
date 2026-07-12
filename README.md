# Smart Task & Employee Management System

A **.NET 8 console application** for managing employees and the tasks assigned to them, with JSON file persistence and reporting. Built as a single-project console app (no database, no layered architecture) — all data is stored locally in `employees.json` and `tasks.json`.

## Tech Stack

- **.NET 8 / C# console app**
- **System.Text.Json** — serializes/deserializes data to local JSON files (no database)
- **Docker** — a `Dockerfile` is included for containerized builds/runs

## Data Model

- **Employee** — `Id`, `FullName`, `Position` (`Manager`, `Developer`, `Tester`, `HR`), `Salary`, `HireDate`, `IsActive`
- **TaskOperations** (a task) — `Id`, `Title`, `Description`, `AssignedEmployeeId`, `Deadline`, `Status` (`New`, `InProgress`, `Done`, `Late`)

Data is loaded from `employees.json` / `tasks.json` on startup and saved back on exit, via the static `DataStore` class.

## Features (Console Menu)

**Main menu:**
1. Employee Management
2. Task Management
3. Reports
0. Exit (saves data to JSON before quitting)

**Employee Management:**
1. Add employee (name, position, salary; hire date set automatically)
2. Update employee (change salary)
3. Deactivate employee
4. Show all employees
5. Show active employees
6. Show inactive employees

**Task Management:**
1. Create task (title, description, assigned employee, deadline)
2. Update task status (`New` / `InProgress` / `Done` / `Late`)

**Reports:**
1. Tasks done by employee
2. Overdue tasks
3. Employee with the most tasks
4. Active tasks

On each main-menu loop, the app also runs an automatic check (`AutoLateCheck`) to flag tasks that have passed their deadline.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/Smart-Task-Employee-Management-System.git
   cd Smart-Task-Employee-Management-System
   ```

2. **Run the app:**

   ```bash
   dotnet run
   ```

3. **(Optional) Run with Docker:**

   ```bash
   docker build -t smart-task-app .
   docker run -it smart-task-app
   ```

4. Use the on-screen numeric menus to manage employees and tasks. Data is automatically saved to `employees.json` and `tasks.json` in the working directory when you exit via option `0`.

## Project Structure

```
Smart-Task-Employee-Management-System/
├── Program.cs           # Console menus and app entry point
├── Employee.cs           # Employee model
├── TaskOperations.cs     # Task model
├── DataStore.cs          # JSON load/save for employees and tasks
├── Enums.cs               # Position and TaskStatus enums
├── Dockerfile
└── Smart Task & Employee Management System.sln
```

## Notes

- Data persists between runs via `employees.json` and `tasks.json`, created in the app's working directory — data is only saved when exiting through option `0` (not on every action).
- IDs are assigned as `list.Count + 1`, so deleting/deactivating records is not reflected in future ID numbering (no records are ever physically removed from the lists).

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)

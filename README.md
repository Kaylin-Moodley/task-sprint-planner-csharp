# Task & Sprint Planner (C#)

A structured C# .NET console application for managing sprint tasks and backlog items with priority-based ordering, workflow state validation, overdue detection, JSON persistence, and automated unit tests.

## Key Features

* **Priority Backlog Ordering:** Automatically sorts tasks by highest priority (`High`, `Medium`, `Low`) and earliest due date (`DateOnly`) using LINQ.
* **Workflow State Guardrails:** Enforces valid lifecycle transitions (`Todo` $\rightarrow$ `InProgress` $\rightarrow$ `Done`), preventing completed tasks from jumping directly back to `Todo` without first being reopened to `InProgress`.
* **Overdue Task Detection:** Evaluates incomplete items against a reference date to surface past-due work items immediately.
* **JSON File Persistence:** Automatically saves and restores backlog state using `System.Text.Json`.
* **Built-In Automated Tests:** Includes `PlannerServiceTests` runnable both from the interactive menu and via the `--test` CLI flag.

## Tech Stack

* **Language:** C# 12
* **Framework:** .NET 8+
* **Core Libraries:** `System.Text.Json`, `System.Linq`, `System.IO`

## Project Structure

```text
task-sprint-planner-csharp/
├── TaskPlanner.csproj
├── WorkItem.cs
├── PlannerService.cs
├── PlannerServiceTests.cs
└── Program.cs
```

## How to Run

### Using Visual Studio
1. Open the `.sln` or `.csproj` file in **Visual Studio**.
2. Press **Ctrl+F5** (or click **Start Without Debugging**) to launch the console application.
3. Select option **`6`** in the menu to execute the automated test suite (`ALL PLANNER SERVICE TESTS PASSED.`).

### Using the .NET CLI
```bash
# Run the automated test suite directly
dotnet run -- --test

# Launch the interactive Task & Sprint Planner
dotnet run
```

## Sample Output

```text
=== Task & Sprint Planner ===

1. New Task | 2. View Backlog | 3. Update Status | 4. Overdue Tasks | 5. Delete | 6. Run Tests | 0. Exit
Select option: 6
ALL PLANNER SERVICE TESTS PASSED.

1. New Task | 2. View Backlog | 3. Update Status | 4. Overdue Tasks | 5. Delete | 6. Run Tests | 0. Exit
Select option: 1
Title: Implement authentication endpoint
Priority (1=Low, 2=Medium, 3=High): 3
Due Date (YYYY-MM-DD): 2026-12-15
Created: [9f8e7d6c] Todo       | High   | Due: 2026-12-15 | Implement authentication endpoint

1. New Task | 2. View Backlog | 3. Update Status | 4. Overdue Tasks | 5. Delete | 6. Run Tests | 0. Exit
Select option: 2
[9f8e7d6c] Todo       | High   | Due: 2026-12-15 | Implement authentication endpoint
```

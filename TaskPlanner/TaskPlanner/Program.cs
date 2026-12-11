using System;
using TaskPlanner.Models;
using TaskPlanner.Services;
using TaskPlanner.Tests;

namespace TaskPlanner
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Support running tests directly via command line: dotnet run -- --test
            if (args.Length > 0 && args[0] == "--test")
            {
                PlannerServiceTests.RunAll();
                return;
            }

            var planner = new PlannerService("tasks.json");
            planner.Load();

            Console.WriteLine("=== Task & Sprint Planner ===");
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1. New Task | 2. View Backlog | 3. Update Status | 4. Overdue Tasks | 5. Delete | 6. Run Tests | 0. Exit");
                Console.Write("Select option: ");
                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Title: ");
                            string title = Console.ReadLine() ?? "";
                            Console.Write("Priority (1=Low, 2=Medium, 3=High): ");
                            var priority = (PriorityLevel)int.Parse(Console.ReadLine() ?? "2");
                            Console.Write("Due Date (YYYY-MM-DD): ");
                            var dueDate = DateOnly.Parse(Console.ReadLine() ?? "");

                            var created = planner.CreateTask(title, priority, dueDate);
                            planner.Save();
                            Console.WriteLine($"Created: {created}");
                            break;

                        case "2":
                            foreach (var item in planner.GetPrioritizedBacklog())
                                Console.WriteLine(item);
                            break;

                        case "3":
                            Console.Write("Task ID: ");
                            string id = Console.ReadLine() ?? "";
                            Console.Write("New Status (Todo / InProgress / Done): ");
                            var status = Enum.Parse<WorkStatus>(Console.ReadLine() ?? "", ignoreCase: true);

                            var updated = planner.UpdateStatus(id, status);
                            planner.Save();
                            Console.WriteLine($"Updated: {updated}");
                            break;

                        case "4":
                            var today = DateOnly.FromDateTime(DateTime.Now);
                            var overdue = planner.GetOverdueTasks(today);
                            Console.WriteLine($"--- Overdue as of {today:yyyy-MM-dd} ---");
                            foreach (var item in overdue)
                                Console.WriteLine(item);
                            break;

                        case "5":
                            Console.Write("Task ID to delete: ");
                            string delId = Console.ReadLine() ?? "";
                            if (planner.DeleteTask(delId))
                            {
                                planner.Save();
                                Console.WriteLine("Deleted.");
                            }
                            else
                            {
                                Console.WriteLine("Task ID not found.");
                            }
                            break;

                        case "6":
                            PlannerServiceTests.RunAll();
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}

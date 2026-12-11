using System;
using System.IO;
using TaskPlanner.Models;
using TaskPlanner.Services;

namespace TaskPlanner.Tests
{
    // Automated checks to verify sorting, status rules, overdue detection, and JSON persistence
    public static class PlannerServiceTests
    {
        public static void RunAll()
        {
            TestPriorityOrdering();
            TestInvalidStateTransition();
            TestOverdueDetectionAndPersistence();
            Console.WriteLine("ALL PLANNER SERVICE TESTS PASSED.");
        }

        private static void TestPriorityOrdering()
        {
            var service = new PlannerService("unused.json");
            service.CreateTask("Write README", PriorityLevel.Low, new DateOnly(2026, 12, 12));
            service.CreateTask("Fix login bug", PriorityLevel.High, new DateOnly(2026, 12, 15));

            var ordered = service.GetPrioritizedBacklog();
            if (ordered[0].Title != "Fix login bug")
                throw new Exception("Expected High priority task first.");
        }

        private static void TestInvalidStateTransition()
        {
            var service = new PlannerService("unused.json");
            var task = service.CreateTask("Set up database", PriorityLevel.Medium, new DateOnly(2026, 12, 20));
            service.UpdateStatus(task.Id, WorkStatus.Done);

            bool threw = false;
            try
            {
                service.UpdateStatus(task.Id, WorkStatus.Todo);
            }
            catch (InvalidOperationException)
            {
                threw = true;
            }

            if (!threw)
                throw new Exception("Expected InvalidOperationException when moving Done -> Todo.");
        }

        private static void TestOverdueDetectionAndPersistence()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                // Save two tasks into a temporary JSON file
                var writer = new PlannerService(tempFile);
                writer.CreateTask("Past due task", PriorityLevel.High, new DateOnly(2026, 12, 1));
                writer.CreateTask("Upcoming task", PriorityLevel.Low, new DateOnly(2026, 12, 25));
                writer.Save();

                // Load them back in a fresh service instance and check overdue filtering
                var reader = new PlannerService(tempFile);
                reader.Load();
                var overdue = reader.GetOverdueTasks(new DateOnly(2026, 12, 11));

                if (overdue.Count != 1 || overdue[0].Title != "Past due task")
                    throw new Exception("Expected exactly 1 overdue task after reload.");
            }
            finally
            {
                // Clean up temporary test file
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }
    }
}
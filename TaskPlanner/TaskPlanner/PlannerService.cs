using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    // Handles business logic: creating tasks, enforcing status rules, sorting, and JSON saving/loading
    public class PlannerService
    {
        private readonly List<WorkItem> _items = new();
        private readonly string _filePath;
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public PlannerService(string filePath)
        {
            _filePath = filePath;
        }

        // Validates and adds a new task to the in-memory list
        public WorkItem CreateTask(string title, PriorityLevel priority, DateOnly dueDate)
        {
            var item = new WorkItem(title, priority, dueDate);
            _items.Add(item);
            return item;
        }

        // Updates a task's status while enforcing a simple workflow rule
        public WorkItem UpdateStatus(string id, WorkStatus newStatus)
        {
            var item = FindById(id);

            // Prevent jumping straight from Done back to Todo without reopening into InProgress first
            if (item.Status == WorkStatus.Done && newStatus == WorkStatus.Todo)
                throw new InvalidOperationException("Completed tasks must be set to InProgress before moving to Todo.");

            item.Status = newStatus;
            return item;
        }

        // Deletes a task by ID; returns true if found and removed
        public bool DeleteTask(string id)
        {
            var item = _items.FirstOrDefault(t => t.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            return item != null && _items.Remove(item);
        }

        // Orders tasks by highest priority first, then earliest due date
        public IReadOnlyList<WorkItem> GetPrioritizedBacklog() =>
            _items
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.DueDate)
                .ToList();

        // Returns tasks past their due date that are not yet Done
        public IReadOnlyList<WorkItem> GetOverdueTasks(DateOnly referenceDate) =>
            _items
                .Where(t => t.IsOverdue(referenceDate))
                .OrderBy(t => t.DueDate)
                .ToList();

        // Saves all tasks to a JSON file on disk
        public void Save()
        {
            string json = JsonSerializer.Serialize(_items, JsonOptions);
            File.WriteAllText(_filePath, json);
        }

        // Loads tasks from the JSON file if it exists
        public void Load()
        {
            if (!File.Exists(_filePath)) return;

            string json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<List<WorkItem>>(json);
            if (loaded != null)
            {
                _items.Clear();
                _items.AddRange(loaded);
            }
        }

        // Helper to locate a task or throw a clear error if the ID doesn't exist
        private WorkItem FindById(string id)
        {
            var item = _items.FirstOrDefault(t => t.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
            return item ?? throw new KeyNotFoundException($"No task found with ID '{id}'.");
        }
    }
}
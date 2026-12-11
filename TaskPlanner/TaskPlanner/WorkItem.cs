using System;

namespace TaskPlanner.Models
{
    // Defines how urgent a task is so we can sort high-priority work first
    public enum PriorityLevel
    {
        Low = 1,
        Medium = 2,
        High = 3
    }

    // Defines valid workflow stages for a task
    public enum WorkStatus
    {
        Todo,
        InProgress,
        Done
    }

    // Represents a single task or sprint backlog item
    public class WorkItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public PriorityLevel Priority { get; set; }
        public WorkStatus Status { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        // Parameterless constructor needed when loading saved items back from JSON
        public WorkItem()
        {
            Id = string.Empty;
            Title = string.Empty;
        }

        // Constructor used when creating a brand-new task in code or via the menu
        public WorkItem(string title, PriorityLevel priority, DateOnly dueDate)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title cannot be empty.", nameof(title));

            // Short 8-character ID makes typing commands in the console quick and easy
            Id = Guid.NewGuid().ToString("N")[..8];
            Title = title.Trim();
            Priority = priority;
            Status = WorkStatus.Todo;
            DueDate = dueDate;
            CreatedAtUtc = DateTime.UtcNow;
        }

        // A task is overdue if it isn't finished yet and its due date is before today
        public bool IsOverdue(DateOnly today) =>
            Status != WorkStatus.Done && DueDate < today;

        public override string ToString() =>
            $"[{Id}] {Status,-10} | {Priority,-6} | Due: {DueDate:yyyy-MM-dd} | {Title}";
    }
}
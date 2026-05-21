using System;

namespace TaskHub.Models
{
    public enum Priority { Low, Medium, High }
    public enum TaskStatus { New, InProgress, Done }

    public class TaskItem : IDisposable
    {
        private bool _disposed = false;

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority Priority { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsOverdue =>
            Status != TaskStatus.Done && DateTime.Now > Deadline;

        public bool IsCompleted => Status == TaskStatus.Done;

        public TaskItem()
        {
            CreatedAt = DateTime.Now;
            Status = TaskStatus.New;
        }

        public override string ToString()
        {
            string overdue = IsOverdue ? " [ПРОСРОЧЕНА!]" : "";
            return $"[{Id}] {Title} | {Priority} | {Status} | до {Deadline:dd.MM.yyyy HH:mm}{overdue}";
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}


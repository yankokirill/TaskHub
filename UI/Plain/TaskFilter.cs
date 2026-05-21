using System;
using System.Collections.Generic;
using System.Linq;
using TaskHub.Models;

namespace TaskHub.UI.Plain
{
    internal class TaskFilter
    {
        public TaskStatus? Status { get; set; }
        public Priority? Priority { get; set; }
        public bool? IsOverdue { get; set; }
        public string SearchQuery { get; set; } = "";

        public bool IsActive => Status.HasValue || Priority.HasValue || IsOverdue.HasValue || !string.IsNullOrEmpty(SearchQuery);

        public string OverdueState => IsOverdue switch { true => "Только просроченные", false => "В норме", _ => "Все" };

        public void ToggleOverdue()
        {
            IsOverdue = IsOverdue switch { null => true, true => false, false => null };
        }

        public void Reset()
        {
            Status = null;
            Priority = null;
            IsOverdue = null;
            SearchQuery = "";
        }

        public IEnumerable<TaskItem> Apply(IEnumerable<TaskItem> source)
        {
            return source
                .Where(t => !Status.HasValue || t.Status == Status.Value)
                .Where(t => !Priority.HasValue || t.Priority == Priority.Value)
                .Where(t => !IsOverdue.HasValue || t.IsOverdue == IsOverdue.Value)
                .Where(t => string.IsNullOrEmpty(SearchQuery) || t.Title.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
        }

        public override string ToString()
        {
            var parts = new List<string>();
            if (Status.HasValue) parts.Add($"Статус={Status}");
            if (Priority.HasValue) parts.Add($"Приоритет={Priority}");
            if (IsOverdue.HasValue) parts.Add(IsOverdue.Value ? "Просроченные" : "В норме");
            if (!string.IsNullOrEmpty(SearchQuery)) parts.Add($"Поиск=\"{SearchQuery}\"");
            return string.Join(", ", parts);
        }
    }
}

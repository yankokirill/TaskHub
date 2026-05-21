using System;
using System.Collections.Generic;
using System.Linq;
using TaskHub.Models;

namespace TaskHub.Services
{
    public static class StatisticsService
    {
        public static Dictionary<string, int> GetStatistics(IEnumerable<TaskItem> tasks)
        {
            var list = tasks.ToList();
            return new Dictionary<string, int>
            {
                ["Всего задач"] = list.Count,
                ["Выполнено"] = list.Count(t => t.Status == Models.TaskStatus.Done),
                ["В процессе"] = list.Count(t => t.Status == Models.TaskStatus.InProgress),
                ["Новые"] = list.Count(t => t.Status == Models.TaskStatus.New),
                ["Просрочено"] = list.Count(t => t.IsOverdue),
                ["Высокий приоритет"] = list.Count(t => t.Priority == Priority.High),
                ["Средний приоритет"] = list.Count(t => t.Priority == Priority.Medium),
                ["Низкий приоритет"] = list.Count(t => t.Priority == Priority.Low),
            };
        }
    }
}

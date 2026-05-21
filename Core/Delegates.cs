using System;
using TaskHub.Models;

namespace TaskHub.Core
{
    // Делегаты
    public delegate void TaskNotificationHandler(string message);
    public delegate void TaskChangedHandler(TaskItem task, string action);
    public delegate void DeadlineMissedHandler(TaskItem task);

    // Статический класс событий
    public static class TaskEvents
    {
        public static event TaskNotificationHandler? OnNotification;
        public static event TaskChangedHandler? OnTaskChanged;
        public static event DeadlineMissedHandler? OnDeadlineMissed;

        public static void RaiseNotification(string message) =>
            OnNotification?.Invoke(message);

        public static void RaiseTaskChanged(TaskItem task, string action) =>
            OnTaskChanged?.Invoke(task, action);
            
        public static void RaiseDeadlineMissed(TaskItem task) =>
            OnDeadlineMissed?.Invoke(task);
    }
}

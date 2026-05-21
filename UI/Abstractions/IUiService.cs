using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskHub.Models;

namespace TaskHub.UI.Abstractions
{
    public interface IUiService
    {
        // ── Инициализация ────────────────────────────────────────────────
        
        void ShowSplash(Func<Task>? initAction = null);

        // ── Главный цикл ─────────────────────────────────────────────────

        MenuChoice ShowMainMenu(int taskCount, int overdueCount);

        // ── Работа с задачами ────────────────────────────────────────────

        TaskFormData? ShowCreateTaskForm();

        TaskFormData? ShowEditTaskForm(TaskItem existing);

        TaskSelection? ShowTaskSelector(IEnumerable<TaskItem> tasks);

        bool ConfirmDelete(TaskItem task);

        // ── Вывод результатов ───────────────────────────────────────────

        void ShowTaskCreated(TaskItem task);
        void ShowTaskUpdated(TaskItem task);
        void ShowTaskDeleted(TaskItem task);
        void ShowEmptyList();
        void ShowStatistics(Dictionary<string, int> stats);
        void ShowError(string message);

        // ── Уведомления ───────────────────────────────────────────────

        void ShowToast(string message, int durationSeconds = 5);
    }

    public enum MenuChoice { CreateTask, ViewTasks, Statistics, Quit }
}

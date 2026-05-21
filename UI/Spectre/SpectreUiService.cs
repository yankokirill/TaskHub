using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Spectre.Console;
using TaskHub.Models;
using TaskHub.UI.Abstractions;

namespace TaskHub.UI.Spectre
{
    /// <summary>
    /// Реализация IUiService поверх существующих ConsoleUI partial-классов.
    /// Spectre.Console используется только здесь и в ConsoleUI_*.cs — нигде больше.
    /// </summary>
    public sealed class SpectreUiService : IUiService
    {
        // ── Splash ───────────────────────────────────────────────────────

        public void ShowSplash(Func<Task>? initAction = null)
        {
            ConsoleUI.ShowSplash(initAction);
        }

        // ── Главное меню ─────────────────────────────────────────────────

        public MenuChoice ShowMainMenu(int taskCount, int overdueCount)
        {
            char choice = ConsoleUI.ShowMainMenu(taskCount, overdueCount);
            return choice switch
            {
                '\u271A' => MenuChoice.CreateTask,
                '\u2630' => MenuChoice.ViewTasks,
                '\u03A3' => MenuChoice.Statistics,
                _        => MenuChoice.Quit,
            };
        }

        // ── Формы ────────────────────────────────────────────────────────

        public TaskFormData? ShowCreateTaskForm()
        {
            var item = ConsoleUI.ShowTaskForm(0, 0, 0);
            return item == null ? null : ToFormData(item);
        }

        public TaskFormData? ShowEditTaskForm(TaskItem existing)
        {
            var item = ConsoleUI.ShowTaskForm(existing.Id, 0, 0, existing);
            return item == null ? null : ToFormData(item);
        }

        // ── Браузер задач ────────────────────────────────────────────────

        public TaskSelection? ShowTaskSelector(IEnumerable<TaskItem> tasks)
        {
            var result = ConsoleUI.ShowTaskBrowser(tasks);
            if (result == null) return null;

            var action = result.Value.Action == "Edit" ? UiAction.Edit : UiAction.Delete;
            return new TaskSelection(action, result.Value.Task);
        }

        public bool ConfirmDelete(TaskItem task)
        {
            AnsiConsole.Clear();
            ConsoleUI.PrintStatusBar(0, 0);
            ConsoleUI.SectionLabel("УДАЛЕНИЕ");
            AnsiConsole.WriteLine();
            ConsoleUI.PrintTask(task);
            return ConsoleUI.Confirm($"удалить задачу #{task.Id}?");
        }

        // ── Результаты ───────────────────────────────────────────────────

        public void ShowTaskCreated(TaskItem task)
        {
            AnsiConsole.Clear();
            ConsoleUI.PrintStatusBar(0, 0);
            ConsoleUI.SectionLabel("УСПЕХ");
            AnsiConsole.WriteLine();
            ConsoleUI.PrintTask(task, detailed: true);
            ConsoleUI.PrintSuccess($"задача #{task.Id} создана");
            ConsoleUI.PressAnyKey();
        }

        public void ShowTaskUpdated(TaskItem task)
        {
            AnsiConsole.Clear();
            ConsoleUI.PrintStatusBar(0, 0);
            ConsoleUI.SectionLabel("УСПЕХ");
            AnsiConsole.WriteLine();
            ConsoleUI.PrintTask(task, detailed: true);
            ConsoleUI.PrintSuccess("задача успешно обновлена");
            ConsoleUI.PressAnyKey();
        }

        public void ShowTaskDeleted(TaskItem task)
        {
            ConsoleUI.PrintSuccess($"задача #{task.Id} удалена");
            ConsoleUI.PressAnyKey();
        }

        public void ShowEmptyList()
        {
            AnsiConsole.Clear();
            ConsoleUI.PrintStatusBar(0, 0);
            ConsoleUI.SectionLabel("ПРОСМОТР ЗАДАЧ");
            AnsiConsole.WriteLine();
            ConsoleUI.PrintInfo("Список задач пуст.");
            ConsoleUI.PressAnyKey();
        }

        public void ShowStatistics(Dictionary<string, int> stats)
        {
            ConsoleUI.PrintStatistics(stats);
            ConsoleUI.PressAnyKey();
        }

        public void ShowError(string message)
        {
            ConsoleUI.PrintError(message);
            ConsoleUI.PressAnyKey();
        }

        // ── Toast ────────────────────────────────────────────────────────

        /// <summary>
        /// Вызывается из фонового потока (DeadlineChecker).
        /// Мгновенно пробрасывает уведомление в потокобезопасный UIState,
        /// что заставит текущий активный цикл (меню/таблица) сразу же перерисовать экран.
        /// </summary>
        public void ShowToast(string message, int durationSeconds = 5)
        {
            try { Console.Beep(); } catch { }
            ConsoleUI.UIState.ShowToast(message, durationSeconds);
        }

        // ── Helpers ──────────────────────────────────────────────────────

        private static TaskFormData ToFormData(TaskItem item) =>
            new(item.Title, item.Description, item.Priority, item.Status, item.Deadline);
    }
}

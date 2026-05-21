using System;
using System.Collections.Generic;
using TaskHub.Models;
using TaskHub.UI.Abstractions;

namespace TaskHub.UI.Plain
{
    public sealed class PlainUiService : IUiService
    {
        private readonly object _toastLock = new();

        public void ShowSplash(Func<System.Threading.Tasks.Task>? initAction = null)
        {
            Console.Clear();
            Console.WriteLine("============================");
            Console.WriteLine("       TASKHUB v1.0");
            Console.WriteLine("============================");
            Console.WriteLine("Загрузка...");
            initAction?.Invoke()?.GetAwaiter().GetResult();
            Console.WriteLine("Готово.\n");
        }

        public MenuChoice ShowMainMenu(int taskCount, int overdueCount)
        {
            while (true)
            {
                Console.WriteLine("\n----------------------------");
                Console.WriteLine($"  TaskHub  |  задач: {taskCount}  |  просрочено: {overdueCount}");
                Console.WriteLine("----------------------------");
                Console.WriteLine("1 - Создать задачу");
                Console.WriteLine("2 - Просмотр задач");
                Console.WriteLine("3 - Статистика");
                Console.WriteLine("0 - Выход");

                switch (ConsoleInput.ReadString("Выберите пункт").Trim())
                {
                    case "1": return MenuChoice.CreateTask;
                    case "2": return MenuChoice.ViewTasks;
                    case "3": return MenuChoice.Statistics;
                    case "0": return MenuChoice.Quit;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        public TaskFormData? ShowCreateTaskForm()
        {
            Console.WriteLine("\n=== СОЗДАНИЕ ЗАДАЧИ ===");
            Console.WriteLine("(Оставьте название пустым для отмены)");
            return ReadTaskForm(null);
        }

        public TaskFormData? ShowEditTaskForm(TaskItem existing)
        {
            Console.WriteLine($"\n=== РЕДАКТИРОВАНИЕ ЗАДАЧИ #{existing.Id} ===");
            Console.WriteLine("(Нажмите Enter без ввода значения для сохранения текущего)");
            return ReadTaskForm(existing);
        }

        private TaskFormData? ReadTaskForm(TaskItem? existing)
        {
            string title = ConsoleInput.ReadString($"Название [{existing?.Title}]", existing?.Title);
            if (string.IsNullOrWhiteSpace(title)) return null;

            string desc = ConsoleInput.ReadString($"Описание [{existing?.Description}]", existing?.Description ?? "");
            Priority priority = ConsoleInput.ReadEnum("Приоритет", existing?.Priority ?? Priority.Low);
            TaskStatus status = ConsoleInput.ReadEnum("Статус", existing?.Status ?? TaskStatus.New);
            
            DateTime? deadline = ConsoleInput.ReadDate($"Дедлайн", existing?.Deadline);
            if (deadline == null) return null;

            return new TaskFormData(title, desc, priority, status, deadline.Value);
        }

        public TaskSelection? ShowTaskSelector(IEnumerable<TaskItem> tasks)
        {
            var browser = new TaskBrowser(tasks);
            return browser.Run();
        }

        public bool ConfirmDelete(TaskItem task) =>
            ConsoleInput.Confirm($"\nУдалить задачу #{task.Id} \"{task.Title}\"?");

        public void ShowTaskCreated(TaskItem task) => ConsoleInput.PressEnter($"\nOK: задача #{task.Id} создана.");
        public void ShowTaskUpdated(TaskItem task) => ConsoleInput.PressEnter($"\nOK: задача #{task.Id} обновлена.");
        public void ShowTaskDeleted(TaskItem task) => ConsoleInput.PressEnter($"OK: задача #{task.Id} удалена.");
        public void ShowEmptyList() => ConsoleInput.PressEnter("\nСписок задач пуст.");
        public void ShowError(string message) => ConsoleInput.PressEnter($"\nОШИБКА: {message}");

        public void ShowStatistics(Dictionary<string, int> stats)
        {
            Console.WriteLine("\n=== СТАТИСТИКА ===");
            foreach (var kv in stats)
                Console.WriteLine($"  {kv.Key}: {kv.Value}");
            ConsoleInput.PressEnter();
        }

        public void ShowToast(string message, int durationSeconds = 5)
        {
            lock (_toastLock)
            {
                Console.WriteLine($"\n\n\a[! ВНИМАНИЕ !] {message}");
            }
        }
    }
}

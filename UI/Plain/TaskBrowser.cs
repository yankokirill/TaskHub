using System;
using System.Collections.Generic;
using System.Linq;
using TaskHub.Models;
using TaskHub.UI.Abstractions;

namespace TaskHub.UI.Plain
{
    // Класс, отвечающий за отображение списка и навигацию по нему
    internal class TaskBrowser
    {
        private readonly List<TaskItem> _allTasks;
        private readonly TaskFilter _filter = new();

        public TaskBrowser(IEnumerable<TaskItem> tasks)
        {
            _allTasks = tasks.ToList();
        }

        public TaskSelection? Run()
        {
            while (true)
            {
                var filtered = _filter.Apply(_allTasks).ToList();
                PrintHeader(filtered.Count);
                PrintTasks(filtered);
                PrintMenu();

                string input = ConsoleInput.ReadString(">").Trim().ToUpper();

                if (input == "0") return null;
                if (input == "F") { ConfigureFilters(); continue; }
                if (input == "S") { _filter.SearchQuery = ConsoleInput.ReadString("Поиск по названию (пусто для сброса)", ""); continue; }
                if (input == "C") { _filter.Reset(); continue; }

                if (int.TryParse(input, out int num) && num >= 1 && num <= filtered.Count)
                {
                    var selected = filtered[num - 1];
                    var action = HandleActionSelection(selected);
                    if (action != null) return action;
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Введите номер задачи или команду.");
                }
            }
        }

        private void PrintHeader(int filteredCount)
        {
            Console.WriteLine("\n=== СПИСОК ЗАДАЧ ===");
            if (_filter.IsActive)
                Console.WriteLine($"  Фильтры: {_filter}  (показано {filteredCount} из {_allTasks.Count})");
            else
                Console.WriteLine($"  Всего задач: {_allTasks.Count}");
            Console.WriteLine();
        }

        private void PrintTasks(List<TaskItem> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("  Ничего не найдено.");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];
                string overdue = t.IsOverdue ? " [ПРОСРОЧЕНА]" : "";
                Console.WriteLine($"  {i + 1}. [{t.Id}] {t.Title} | {t.Priority} | {t.Status} | до {t.Deadline:dd.MM.yyyy HH:mm}{overdue}");
            }
        }

        private void PrintMenu()
        {
            Console.WriteLine("\nДействия:");
            Console.WriteLine("  [Номер] - Выбрать задачу для ред/удаления");
            Console.WriteLine("  [F]     - Настроить фильтры");
            Console.WriteLine("  [S]     - Поиск по названию");
            Console.WriteLine("  [C]     - Сбросить все фильтры");
            Console.WriteLine("  [0]     - Назад");
        }

        private void ConfigureFilters()
        {
            Console.WriteLine("\n=== НАСТРОЙКА ФИЛЬТРОВ ===");
            Console.WriteLine($"1. Статус:    [{_filter.Status?.ToString() ?? "Все"}]");
            Console.WriteLine($"2. Приоритет: [{_filter.Priority?.ToString() ?? "Все"}]");
            Console.WriteLine($"3. Дедлайн:   [{_filter.OverdueState}]");
            Console.WriteLine("0. Отмена (назад к списку)");

            switch (ConsoleInput.ReadString("Выберите фильтр для изменения").Trim())
            {
                case "1": 
                    _filter.Status = ConsoleInput.ReadEnumNullable<TaskStatus>("Статус"); 
                    break;
                case "2": 
                    _filter.Priority = ConsoleInput.ReadEnumNullable<Priority>("Приоритет"); 
                    break;
                case "3": 
                    _filter.ToggleOverdue(); 
                    break;
                default: 
                    break;
            }
        }

        private TaskSelection? HandleActionSelection(TaskItem selected)
        {
            Console.WriteLine($"\nВыбрана: [{selected.Id}] {selected.Title}");
            Console.WriteLine("  1 - Редактировать");
            Console.WriteLine("  2 - Удалить");
            Console.WriteLine("  0 - Отмена");
            
            return ConsoleInput.ReadString("Действие").Trim() switch
            {
                "1" => new TaskSelection(UiAction.Edit, selected),
                "2" => new TaskSelection(UiAction.Delete, selected),
                _   => null
            };
        }
    }
}

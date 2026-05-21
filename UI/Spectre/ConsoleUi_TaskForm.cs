using System;
using System.Threading;
using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        public static TaskItem? ShowTaskForm(int id, int taskCount, int overdueCount, TaskItem? existingTask = null)
        {
            string title = existingTask?.Title ?? "";
            string description = existingTask?.Description ?? "";
            Priority priority = existingTask?.Priority ?? Priority.Low;
            Models.TaskStatus status = existingTask?.Status ?? Models.TaskStatus.New;
            DateTime? deadline = existingTask?.Deadline;

            int focus = 0;
            const int fieldCount = 6;
            string errorMessage = "";
            bool redraw = true;

            while (true)
            {
                string toast = UIState.CheckToast();

                if (UIState.RedrawRequested || redraw)
                {
                    UIState.RedrawRequested = false;
                    redraw = false;

                    Console.CursorVisible = false;
                    AnsiConsole.Clear();
                    PrintStatusBar(taskCount, overdueCount, toast);

                    string headerTitle = existingTask == null ? "[mediumpurple1]СОЗДАНИЕ ЗАДАЧИ[/]" : $"[mediumpurple1]РЕДАКТИРОВАНИЕ ЗАДАЧИ #{id}[/]";
                    AnsiConsole.Write(new Rule(headerTitle).RuleStyle("grey30"));
                    AnsiConsole.WriteLine();

                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        AnsiConsole.MarkupLine($"[red1]  \u26A0 {errorMessage}[/]");
                        AnsiConsole.WriteLine();
                    }

                    var grid = new Grid()
                        .AddColumn(new GridColumn().Width(3))
                        .AddColumn(new GridColumn().Width(15))
                        .AddColumn(new GridColumn());

                    void AddFormRow(int index, string label, string value, string defaultPlaceholder = "...")
                    {
                        bool isFocused = focus == index;
                        string cursor = isFocused ? "[bold mediumpurple1]\u25B6[/]" : "";
                        string lbl = $"[grey50]{label}[/]";
                        
                        string val;
                        if (isFocused)
                        {
                            string textToDisplay = string.IsNullOrWhiteSpace(value) ? defaultPlaceholder : value;
                            val = $"[black on mediumpurple1] {Markup.Escape(textToDisplay)} [/]";
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(value))
                                val = $"[grey30]{Markup.Escape(defaultPlaceholder)}[/]";
                            else
                                val = $"[white]{Markup.Escape(value)}[/]";
                        }

                        grid.AddRow(cursor, lbl, val);
                        grid.AddEmptyRow(); 
                    }

                    AddFormRow(0, "Название", title, "введите название");
                    AddFormRow(1, "Описание", description, "введите описание (необязательно)");
                    
                    AddFormRow(2, "Приоритет", focus == 2 ? $"\u25C0 {priority} \u25B6" : priority.ToString());
                    AddFormRow(3, "Статус", focus == 3 ? $"\u25C0 {status} \u25B6" : status.ToString());
                    
                    string deadlineStr = deadline.HasValue ? deadline.Value.ToString("dd.MM.yyyy HH:mm") : "нажмите Enter для выбора...";
                    AddFormRow(4, "Дедлайн", deadlineStr, "нажмите Enter для выбора...");

                    AnsiConsole.Write(grid);
                    AnsiConsole.WriteLine();

                    var btnGrid = new Grid().AddColumns(1);
                    string btnSave = focus == 5 ? "[black on green3]  \u2714 СОХРАНИТЬ  [/]" : "[grey50]  \u2714 сохранить  [/]";
                    btnGrid.AddRow(new Markup(btnSave).Centered());
                    AnsiConsole.Write(btnGrid);

                    AnsiConsole.WriteLine();
                    AnsiConsole.WriteLine();
                    AnsiConsole.MarkupLine("[grey30]  \u2191 \u2193 \u2014 навигация  \u00B7  Enter \u2014 ввод/нажатие  \u00B7  \u2190 \u2192 \u2014 выбор  \u00B7  Esc \u2014 назад[/]");
                }

                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(50);
                    continue;
                }

                var key = Console.ReadKey(true);
                errorMessage = ""; 
                redraw = true;

                if (key.Key == ConsoleKey.Escape) 
                {
                    Console.CursorVisible = true;
                    return null;
                }
                else if (key.Key == ConsoleKey.DownArrow || key.Key == ConsoleKey.Tab) focus = (focus + 1) % fieldCount;
                else if (key.Key == ConsoleKey.UpArrow) focus = (focus - 1 + fieldCount) % fieldCount;
                else if (key.Key == ConsoleKey.LeftArrow)
                {
                    if (focus == 2) priority = (Priority)(((int)priority - 1 + 3) % 3);
                    if (focus == 3) status = (Models.TaskStatus)(((int)status - 1 + 3) % 3);
                }
                else if (key.Key == ConsoleKey.RightArrow || key.Key == ConsoleKey.Spacebar)
                {
                    if (focus == 2) priority = (Priority)(((int)priority + 1) % 3);
                    if (focus == 3) status = (Models.TaskStatus)(((int)status + 1) % 3);
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    if (focus == 0)
                    {
                        AnsiConsole.WriteLine();
                        title = Ask("Введите название", title);
                        focus++; 
                    }
                    else if (focus == 1)
                    {
                        AnsiConsole.WriteLine();
                        description = Ask("Введите описание", description);
                        focus++;
                    }
                    else if (focus == 2 || focus == 3) focus++;
                    else if (focus == 4)
                    {
                        var d = SelectDate();
                        if (d.HasValue) deadline = d;
                        focus++;
                    }
                    else if (focus == 5)
                    {
                        if (string.IsNullOrWhiteSpace(title))
                        {
                            errorMessage = "Название задачи не может быть пустым!";
                            focus = 0; 
                        }
                        else if (!deadline.HasValue)
                        {
                            errorMessage = "Необходимо выбрать дедлайн!";
                            focus = 4;
                        }
                        else
                        {
                            Console.CursorVisible = true;
                            return new TaskItem
                            {
                                Id = id,
                                Title = title.Trim(),
                                Description = description?.Trim() ?? "",
                                Priority = priority,
                                Status = status,
                                Deadline = deadline.Value
                            };
                        }
                    }
                }
            }
        }
    }
}

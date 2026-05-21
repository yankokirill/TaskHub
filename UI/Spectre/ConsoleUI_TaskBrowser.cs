using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        public enum BrowserZone { Filters, Table }
        public enum FilterFocus { Status, Priority, Deadline, Search }
        public enum DeadlineFilter { Any, Overdue, Normal }
        public enum TableAction { Edit, Delete }

        public static (string Action, TaskItem Task)? ShowTaskBrowser(IEnumerable<TaskItem> allTasks)
        {
            var tasksList = allTasks.ToList();
            int taskCount = tasksList.Count;
            int overdueCount = tasksList.Count(t => t.IsOverdue);
            
            Models.TaskStatus? statusFilter = null;
            Priority? priorityFilter = null;
            DeadlineFilter deadlineFilter = DeadlineFilter.Any;
            string searchQuery = "";
            
            BrowserZone currentZone = BrowserZone.Filters;
            FilterFocus filterFocus = FilterFocus.Status;
            TableAction tableAction = TableAction.Edit;
            int selectedRow = 0;
            bool redraw = true;

            T? CycleEnum<T>(T? current, int delta) where T : struct, Enum
            {
                var values = Enum.GetValues<T>();
                int len = values.Length + 1; 
                int currentIndex = current.HasValue ? Array.IndexOf(values, current.Value) + 1 : 0;
                int nextIndex = (currentIndex + delta + len) % len;
                return nextIndex == 0 ? null : values[nextIndex - 1];
            }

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

                    AnsiConsole.Write(new Rule("[mediumpurple1]ПРОСМОТР ЗАДАЧ[/]").RuleStyle("grey30"));
                    AnsiConsole.WriteLine();

                    var filterGrid = new Grid().AddColumns(4);

                    string GetFilterStr(FilterFocus targetFocus, string label, string value)
                    {
                        if (currentZone == BrowserZone.Filters && filterFocus == targetFocus)
                            return $"[black on mediumpurple1] \u25B2 {label}: {Markup.Escape(value)} \u25BC [/]";
                        return $"[grey50] {label}: [/][white]{Markup.Escape(value)}[/]";
                    }

                    string GetSearchStr()
                    {
                        string val = string.IsNullOrEmpty(searchQuery) ? "..." : searchQuery;
                        if (currentZone == BrowserZone.Filters && filterFocus == FilterFocus.Search)
                            return $"[black on mediumpurple1] \u2315 ПОИСК: {Markup.Escape(val)} (Enter) [/]";
                        return $"[grey50] \u2315 ПОИСК: [/][white]{Markup.Escape(val)}[/]";
                    }

                    string deadlineStr = deadlineFilter switch 
                    { 
                        DeadlineFilter.Overdue => "ПРОСРОЧЕНЫ", 
                        DeadlineFilter.Normal => "В НОРМЕ", 
                        _ => "ВСЕ" 
                    };

                    filterGrid.AddRow(
                        GetFilterStr(FilterFocus.Status, "СТАТУС", statusFilter.HasValue ? statusFilter.Value.ToString() : "ВСЕ"),
                        GetFilterStr(FilterFocus.Priority, "ПРИОРИТЕТ", priorityFilter.HasValue ? priorityFilter.Value.ToString() : "ВСЕ"),
                        GetFilterStr(FilterFocus.Deadline, "ДЕДЛАЙН", deadlineStr),
                        GetSearchStr()
                    );

                    AnsiConsole.Write(filterGrid);
                    AnsiConsole.WriteLine();

                    var filtered = tasksList.Where(t =>
                        (!statusFilter.HasValue || t.Status == statusFilter.Value) &&
                        (!priorityFilter.HasValue || t.Priority == priorityFilter.Value) &&
                        (deadlineFilter == DeadlineFilter.Any || (deadlineFilter == DeadlineFilter.Overdue ? t.IsOverdue : !t.IsOverdue)) &&
                        (string.IsNullOrEmpty(searchQuery) || t.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    ).ToList();

                    if (selectedRow >= filtered.Count) selectedRow = Math.Max(0, filtered.Count - 1);

                    int visibleCount = 10;
                    int startIndex = Math.Max(0, selectedRow - visibleCount / 2);
                    if (startIndex + visibleCount > filtered.Count) startIndex = Math.Max(0, filtered.Count - visibleCount);

                    var table = new Table()
                        .Border(TableBorder.Rounded)
                        .BorderStyle(Style.Parse(currentZone == BrowserZone.Table ? "mediumpurple1" : "grey30"))
                        .AddColumn(new TableColumn("[mediumpurple1]#[/]").Centered().Width(4))
                        .AddColumn(new TableColumn("[mediumpurple1]Название[/]"))
                        .AddColumn(new TableColumn("[mediumpurple1]Статус[/]").Centered())
                        .AddColumn(new TableColumn("[mediumpurple1]Приоритет[/]").Centered())
                        .AddColumn(new TableColumn("[mediumpurple1]Дедлайн[/]").Centered())
                        .AddColumn(new TableColumn("[mediumpurple1]Действия[/]").Centered().Width(9));

                    if (filtered.Count == 0)
                    {
                        table.AddRow("[grey50]-[/]", "[grey50]Ничего не найдено[/]", "-", "-", "-", "");
                    }
                    else
                    {
                        for (int i = startIndex; i < Math.Min(filtered.Count, startIndex + visibleCount); i++)
                        {
                            var t = filtered[i];
                            bool isSelected = (currentZone == BrowserZone.Table) && (i == selectedRow);

                            string id = isSelected ? $"[black on mediumpurple1] {t.Id} [/]" : $"[grey50]{t.Id}[/]";
                            string title = isSelected ? $"[bold white]{Markup.Escape(t.Title)}[/]" : $"[grey70]{Markup.Escape(t.Title)}[/]";
                            string status = t.Status.ToString();
                            string priority = t.Priority.ToString();
                            string deadline = t.Deadline.ToString("dd.MM.yy HH:mm");

                            if (!isSelected)
                            {
                                status = $"[grey50]{status}[/]"; priority = $"[grey50]{priority}[/]"; deadline = $"[grey50]{deadline}[/]";
                            }

                            string actionStr = "";
                            if (isSelected)
                            {
                                string editIcon = tableAction == TableAction.Edit ? "[black on cyan1] \u270E [/]" : "[grey50] \u270E [/]";
                                string delIcon = tableAction == TableAction.Delete ? "[black on red1] \u2715 [/]" : "[grey50] \u2715 [/]";
                                actionStr = $"{editIcon} {delIcon}";
                            }

                            table.AddRow(id, title, status, priority, deadline, actionStr);
                        }
                    }

                    AnsiConsole.Write(table);
                    
                    int endVisible = Math.Min(filtered.Count, startIndex + visibleCount);
                    AnsiConsole.MarkupLine($"  [grey30]Показано {startIndex + (filtered.Count > 0 ? 1 : 0)}-{endVisible} из {filtered.Count}[/]");
                    AnsiConsole.WriteLine();

                    if (currentZone == BrowserZone.Filters)
                        AnsiConsole.MarkupLine("[grey30]  Tab \u2014 таблица   \u2190 \u2192 \u2014 выбор фильтра   \u2191 \u2193 \u2014 значение   Esc \u2014 назад[/]");
                    else
                        AnsiConsole.MarkupLine("[grey30]  Tab \u2014 фильтры   \u2191 \u2193 \u2014 выбор задачи   \u2190 \u2192 \u2014 выбор действия   Enter \u2014 ок   Esc \u2014 назад[/]");
                }

                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(50);
                    continue;
                }

                var key = Console.ReadKey(true);
                redraw = true;

                if (key.Key == ConsoleKey.Escape) return null;

                if (key.Key == ConsoleKey.Tab)
                {
                    currentZone = currentZone == BrowserZone.Filters ? BrowserZone.Table : BrowserZone.Filters;
                    continue;
                }

                if (currentZone == BrowserZone.Filters)
                {
                    if (key.Key == ConsoleKey.LeftArrow) filterFocus = (FilterFocus)(((int)filterFocus - 1 + 4) % 4);
                    else if (key.Key == ConsoleKey.RightArrow) filterFocus = (FilterFocus)(((int)filterFocus + 1) % 4);
                    else if (key.Key == ConsoleKey.UpArrow || key.Key == ConsoleKey.DownArrow)
                    {
                        int delta = key.Key == ConsoleKey.DownArrow ? 1 : -1;
                        if (filterFocus == FilterFocus.Status) statusFilter = CycleEnum(statusFilter, delta);
                        else if (filterFocus == FilterFocus.Priority) priorityFilter = CycleEnum(priorityFilter, delta);
                        else if (filterFocus == FilterFocus.Deadline)
                        {
                            int current = (int)deadlineFilter;
                            deadlineFilter = (DeadlineFilter)((current + delta + 3) % 3);
                        }
                    }
                    else if (key.Key == ConsoleKey.Enter && filterFocus == FilterFocus.Search)
                    {
                        Console.CursorVisible = true;
                        AnsiConsole.WriteLine();
                        searchQuery = Ask("Текст для поиска (пусто для сброса)", searchQuery);
                        selectedRow = 0;
                    }
                }
                else 
                {
                    var filteredTemp = tasksList.Where(t =>
                        (!statusFilter.HasValue || t.Status == statusFilter.Value) &&
                        (!priorityFilter.HasValue || t.Priority == priorityFilter.Value) &&
                        (deadlineFilter == DeadlineFilter.Any || (deadlineFilter == DeadlineFilter.Overdue ? t.IsOverdue : !t.IsOverdue)) &&
                        (string.IsNullOrEmpty(searchQuery) || t.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase))
                    ).ToList();

                    if (filteredTemp.Count == 0) continue;

                    if (key.Key == ConsoleKey.UpArrow) selectedRow = Math.Max(0, selectedRow - 1);
                    else if (key.Key == ConsoleKey.DownArrow) selectedRow = Math.Min(filteredTemp.Count - 1, selectedRow + 1);
                    else if (key.Key == ConsoleKey.LeftArrow || key.Key == ConsoleKey.RightArrow)
                    {
                        tableAction = tableAction == TableAction.Edit ? TableAction.Delete : TableAction.Edit;
                    }
                    else if (key.Key == ConsoleKey.Enter)
                    {
                        return (tableAction.ToString(), filteredTemp[selectedRow]);
                    }
                }
            }
        }
    }
}

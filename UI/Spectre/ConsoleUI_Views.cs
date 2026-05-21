using System;
using System.Collections.Generic;
using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        public static void PrintTask(TaskItem task, bool detailed = false)
        {
            string statusBadge = task.IsOverdue ? "[white on red1] OVERDUE [/]" :
                task.Status switch
                {
                    Models.TaskStatus.Done       => "[black on green3] DONE [/]",
                    Models.TaskStatus.InProgress => "[black on cyan1] IN PROGRESS [/]",
                    _                            => "[white on grey30] NEW [/]"
                };

            string priorityBadge = task.Priority switch
            {
                Priority.High   => "[white on red1] HIGH [/]",
                Priority.Medium => "[black on yellow3] MED [/]",
                _               => "[black on green3] LOW [/]"
            };

            string deadlineColor = task.IsOverdue ? "red1" : "yellow3";

            var content =
                $"[bold white]{Markup.Escape(task.Title)}[/]\n" +
                (detailed && !string.IsNullOrWhiteSpace(task.Description)
                    ? $"[grey50]{Markup.Escape(task.Description)}[/]\n"
                    : "") +
                $"{priorityBadge} [grey50]до[/] [{deadlineColor}]{task.Deadline:dd.MM.yy HH:mm}[/]" +
                (task.IsOverdue ? " [red1]\u26A0[/]" : "") +
                $" [grey30]\u00B7 созд: {task.CreatedAt:dd.MM.yy} \u00B7 #{task.Id}[/]";

            var borderStyle = task.IsOverdue ? Style.Parse("red1") :
                              task.IsCompleted ? Style.Parse("green3") :
                              Style.Parse("grey30");

            AnsiConsole.Write(new Panel(new Markup(content))
                .Header(statusBadge)
                .BorderStyle(borderStyle)
                .Padding(1, 0)); 
        }

        public static void PrintTaskTable(IEnumerable<TaskItem> tasks)
        {
            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderStyle(Style.Parse("grey30"))
                .AddColumn(new TableColumn("[mediumpurple1]#[/]").Centered().Width(4))
                .AddColumn(new TableColumn("[mediumpurple1]Название[/]"))
                .AddColumn(new TableColumn("[mediumpurple1]Статус[/]").Centered())
                .AddColumn(new TableColumn("[mediumpurple1]Приоритет[/]").Centered())
                .AddColumn(new TableColumn("[mediumpurple1]Дедлайн[/]").Centered());

            foreach (var t in tasks)
            {
                string status = t.IsOverdue ? "[red1]Overdue[/]" :
                    t.Status switch
                    {
                        Models.TaskStatus.Done       => "[green3]Done[/]",
                        Models.TaskStatus.InProgress => "[cyan1]In Progress[/]",
                        _                            => "[grey50]New[/]"
                    };

                string priority = t.Priority switch
                {
                    Priority.High   => "[red1]High[/]",
                    Priority.Medium => "[yellow3]Medium[/]",
                    _               => "[green3]Low[/]"
                };

                string deadline = t.IsOverdue
                    ? $"[red1]{t.Deadline:dd.MM.yy HH:mm}[/]"
                    : $"[grey70]{t.Deadline:dd.MM.yy HH:mm}[/]";

                table.AddRow(
                    $"[grey50]{t.Id}[/]",
                    $"[white]{Markup.Escape(t.Title)}[/]",
                    status, priority, deadline);
            }

            AnsiConsole.Write(table);
        }

        public static void PrintStatistics(Dictionary<string, int> stats)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Rule("[mediumpurple1]СТАТИСТИКА[/]").RuleStyle("grey30"));

            int total = stats.GetValueOrDefault("Всего задач", 0);
            int overdue = stats.GetValueOrDefault("Просрочено", 0);

            string overdueColor = overdue > 0 ? "red1" : "grey50";
            AnsiConsole.MarkupLine($"  [grey50]ВСЕГО ЗАДАЧ:[/] [bold white]{total}[/]    [grey30]\u2502[/]    [grey50]ПРОСРОЧЕНО:[/] [bold {overdueColor}]{overdue}[/]");

            if (total == 0)
            {
                AnsiConsole.MarkupLine("  [grey50]Нет данных для отображения графиков[/]");
                return;
            }

            var statusChart = new BarChart()
                .Width(45)
                .AddItem("Выполнено", stats.GetValueOrDefault("Выполнено", 0), Color.Green3)
                .AddItem("В процессе", stats.GetValueOrDefault("В процессе", 0), Color.Cyan1)
                .AddItem("Новые", stats.GetValueOrDefault("Новые", 0), Color.Grey70);

            var priorityChart = new BarChart()
                .Width(45)
                .AddItem("Высокий", stats.GetValueOrDefault("Высокий приоритет", 0), Color.Red1)
                .AddItem("Средний", stats.GetValueOrDefault("Средний приоритет", 0), Color.Yellow3)
                .AddItem("Низкий", stats.GetValueOrDefault("Низкий приоритет", 0), Color.Green3);

            var statusPanel = new Panel(statusChart)
                .Header(" [white]СТАТУС[/] ", Justify.Center)
                .RoundedBorder()
                .BorderStyle("grey30")
                .Padding(2, 0);

            var priorityPanel = new Panel(priorityChart)
                .Header(" [white]ПРИОРИТЕТ[/] ", Justify.Center)
                .RoundedBorder()
                .BorderStyle("grey30")
                .Padding(2, 0);

            AnsiConsole.Write(new Padder(statusPanel).PadLeft(2));
            AnsiConsole.Write(new Padder(priorityPanel).PadLeft(2));
        }
    }
}

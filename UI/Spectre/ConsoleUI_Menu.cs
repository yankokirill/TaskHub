using System;
using System.Threading;
using Spectre.Console;
using TaskHub.Models;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        public static char ShowMainMenu(int taskCount, int overdueCount)
        {
            string[] items =
            {
                " \u271A  Создать задачу",
                " \u2630  Просмотр задач",
                " \u03A3  Статистика",
                " \u23FB  Выход"
            };

            int selected = 0;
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
                    AnsiConsole.Write(new Rule("[mediumpurple1]ГЛАВНОЕ МЕНЮ[/]").RuleStyle("grey30"));
                    AnsiConsole.WriteLine();

                    for (int i = 0; i < items.Length; i++)
                    {
                        if (i == selected)
                            AnsiConsole.MarkupLine($"  [bold mediumpurple1]\u25B6 {Markup.Escape(items[i])}[/]");
                        else
                            AnsiConsole.MarkupLine($"    [grey50]{Markup.Escape(items[i])}[/]");
                    }
                }

                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(50);
                    continue;
                }

                var key = Console.ReadKey(true);
                redraw = true;

                if (key.Key == ConsoleKey.UpArrow) { selected = (selected - 1 + items.Length) % items.Length; }
                else if (key.Key == ConsoleKey.DownArrow) { selected = (selected + 1) % items.Length; }
                else if (key.Key == ConsoleKey.Enter) return items[selected][1];
            }
        }

        public static string ShowSubMenu(string title, params string[] choices)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[mediumpurple1]{title}[/]").RuleStyle("grey30"));
            AnsiConsole.WriteLine();

            return AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .HighlightStyle(new Style(Color.MediumPurple1, decoration: Decoration.Bold))
                    .AddChoices(choices));
        }

        public static Priority SelectPriority()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[grey50]приоритет[/]")
                    .HighlightStyle(new Style(Color.MediumPurple1, decoration: Decoration.Bold))
                    .AddChoices("Low", "Medium", "High"));

            return choice switch
            {
                "High"   => Priority.High,
                "Medium" => Priority.Medium,
                _        => Priority.Low
            };
        }

        public static Models.TaskStatus SelectStatus()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[grey50]статус[/]")
                    .HighlightStyle(new Style(Color.MediumPurple1, decoration: Decoration.Bold))
                    .AddChoices("New", "In Progress", "Done"));

            return choice switch
            {
                "In Progress" => Models.TaskStatus.InProgress,
                "Done"        => Models.TaskStatus.Done,
                _             => Models.TaskStatus.New
            };
        }
    }
}

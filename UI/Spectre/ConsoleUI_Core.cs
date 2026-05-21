using System;
using System.Threading;
using System.Threading.Tasks;
using Spectre.Console;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        // ── Состояние UI для асинхронных уведомлений ─────────────────────
        public static class UIState
        {
            public static volatile bool RedrawRequested = false;
            private static string _toast = "";
            private static DateTime _toastExpiry = DateTime.MinValue;
            private static readonly object _lock = new();

            public static void ShowToast(string message, int durationSeconds = 5)
            {
                lock (_lock)
                {
                    _toast = message;
                    _toastExpiry = DateTime.Now.AddSeconds(durationSeconds);
                    RedrawRequested = true; // Триггерим мгновенную перерисовку в активном цикле (Меню/Форма)
                }
            }

            public static string CheckToast()
            {
                lock (_lock)
                {
                    if (DateTime.Now >= _toastExpiry && !string.IsNullOrEmpty(_toast))
                    {
                        _toast = "";
                        RedrawRequested = true; // Триггерим стирание уведомления
                    }
                    return _toast;
                }
            }
        }

        // ── Статус-бар ──────────────────────────────────────────────────
        public static void PrintStatusBar(int taskCount, int overdueCount, string toastMessage = "")
        {
            var grid = new Grid()
                .AddColumn(new GridColumn().NoWrap())
                .AddColumn(new GridColumn().NoWrap())
                .AddColumn(new GridColumn().NoWrap())
                .AddColumn(new GridColumn().NoWrap());

            string overdueBlock = overdueCount > 0 
                ? $"[white on indianred]  Пропущено дедлайнов: {overdueCount}  [/]" 
                : "";

            string toastBlock = !string.IsNullOrEmpty(toastMessage)
                ? $"[bold white on darkorange3_1] \u26A0 {Markup.Escape(toastMessage)} [/]"
                : "";

            grid.AddRow(
                "[white on mediumpurple1] TASKHUB [/]",
                $"[white on grey30]  задач: {taskCount}  [/]",
                overdueBlock,
                toastBlock
            );

            AnsiConsole.Write(grid);
            AnsiConsole.WriteLine();
        }

        // ── Базовые утилиты (Спиннеры, Подтверждения, Ввод) ─────────────
        public static string Ask(string prompt, string? defaultValue = null)
        {
            var p = new TextPrompt<string>($"[grey50]{prompt}[/]")
                .PromptStyle(new Style(Color.MediumPurple1));

            if (defaultValue != null)
                p.DefaultValue(defaultValue).DefaultValueStyle(Style.Parse("grey30"));
            else
                p.AllowEmpty();

            return AnsiConsole.Prompt(p);
        }

        public static bool Confirm(string prompt) =>
            AnsiConsole.Confirm($"[grey50]{prompt}[/]", false);

        public static T Spin<T>(string message, Func<T> action) =>
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(Style.Parse("mediumpurple1"))
                .Start($"[grey50]{message}[/]", _ => action());

        public static void Spin(string message, Action action) =>
            Spin(message, () => { action(); return 0; });

        public static Task<T> SpinAsync<T>(string message, Func<Task<T>> action) =>
            AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(Style.Parse("mediumpurple1"))
                .StartAsync($"[grey50]{message}[/]", _ => action());

        // ── Оформление вывода ───────────────────────────────────────────
        public static void PrintSuccess(string message) =>
            AnsiConsole.MarkupLine($"[green3]  \u2713  {Markup.Escape(message)}[/]");

        public static void PrintError(string message) =>
            AnsiConsole.MarkupLine($"[red1]  \u2717  {Markup.Escape(message)}[/]");

        public static void PrintInfo(string message) =>
            AnsiConsole.MarkupLine($"[grey50]  \u00B7  {Markup.Escape(message)}[/]");

        public static void PressAnyKey()
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Markup("[grey30]  press any key...[/]");
            Console.ReadKey(true);
        }

        public static void SectionLabel(string text) =>
            AnsiConsole.Write(new Rule($"[mediumpurple1]{text}[/]").RuleStyle("grey30"));

        public static void Divider() =>
            AnsiConsole.Write(new Rule().RuleStyle("grey30"));
    }
}

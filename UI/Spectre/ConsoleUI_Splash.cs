using System;
using System.Threading;
using System.Threading.Tasks;
using Spectre.Console;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        public static void ShowSplash(Func<Task>? initAction = null)
        {
            AnsiConsole.Clear();
            Console.WriteLine();
            Console.WriteLine();

            string logo = 
                "[#d8b4fe]████████╗ █████╗ ███████╗██╗  ██╗██╗  ██╗██╗   ██╗██████╗[/]\n" +
                "[#c084fc]╚══██╔══╝██╔══██╗██╔════╝██║ ██╔╝██║  ██║██║   ██║██╔══██╗[/]\n" +
                "[#a855f7]   ██║   ███████║███████╗█████╔╝ ███████║██║   ██║██████╔╝[/]\n" +
                "[#9333ea]   ██║   ██╔══██║╚════██║██╔═██╗ ██╔══██║██║   ██║██╔══██╗[/]\n" +
                "[#7e22ce]   ██║   ██║  ██║███████║██║  ██╗██║  ██║╚██████╔╝██████╔╝[/]\n" +
                "[#6b21a8]   ╚═╝   ╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚═════╝[/]";

            AnsiConsole.Write(new Align(new Markup(logo), HorizontalAlignment.Center));
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule("[grey50]task manager · v1.0 · 2025[/]").RuleStyle("grey30").Centered());
            Console.WriteLine();
            Console.WriteLine();

            Task? loadTask = initAction?.Invoke();

            AnsiConsole.Progress()
                .AutoClear(true)
                .HideCompleted(true)
                .Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn())
                .Start(ctx =>
                {
                    var t1 = ctx.AddTask("[mediumpurple1]запуск TaskHub...[/]", maxValue: 50);
                    while (!t1.IsFinished)
                    {
                        t1.Increment(4);
                        Thread.Sleep(20);
                    }

                    if (loadTask != null)
                    {
                        var t2 = ctx.AddTask("[mediumpurple1]загрузка задач...[/]", maxValue: 100);
                        while (!loadTask.IsCompleted)
                        {
                            if (t2.Value < 85) t2.Increment(3);
                            Thread.Sleep(30);
                        }
                        loadTask.GetAwaiter().GetResult();
                        t2.Value = 100;
                    }
                });

            Thread.Sleep(150);
        }
    }
}

using System;
using TaskHub;
using TaskHub.UI.Abstractions;
using TaskHub.UI.Plain;
using TaskHub.UI.Spectre;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "TaskHub";

// Выбор реализации UI через аргумент командной строки.
// Добавить новый UI = написать новый класс, не трогая TaskManager.
IUiService ui = args.Length > 0 && args[0] == "--plain"
    ? new PlainUiService()
    : new SpectreUiService();

try
{
    using var manager = new TaskManager(ui);
    ui.ShowSplash(() => manager.InitializeAsync());
    manager.Start();
}
catch (Exception ex)
{
    Console.WriteLine($"Критическая ошибка: {ex.Message}");
    Console.ReadKey();
}

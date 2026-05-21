using System;
using System.Threading;
using Spectre.Console;

namespace TaskHub.UI
{
    public static partial class ConsoleUI
    {
        private enum CalFocus { Month, Grid, TimeHour, TimeMinute }

        public static DateTime? SelectDate()
        {
            DateTime today = DateTime.Now.Date;
            DateTime selectedDate = today; 
            int hour = 9;
            int minute = 0;
            
            CalFocus currentFocus = CalFocus.Grid;
            string[] monthNames = ["Январь","Февраль","Март","Апрель","Май","Июнь","Июль","Август","Сентябрь","Октябрь","Ноябрь","Декабрь"];

            void ChangeMonth(int delta)
            {
                if (delta > 0) 
                {
                    var nextMonth = selectedDate.AddMonths(1);
                    selectedDate = new DateTime(nextMonth.Year, nextMonth.Month, 1);
                }
                else 
                {
                    var prevMonth = selectedDate.AddMonths(-1);
                    int lastDay = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
                    selectedDate = new DateTime(prevMonth.Year, prevMonth.Month, lastDay);
                }
            }

            bool redraw = true;

            while (true)
            {
                string toast = UIState.CheckToast();

                if (UIState.RedrawRequested || redraw)
                {
                    UIState.RedrawRequested = false;
                    redraw = false;
                    DrawCalendar(selectedDate, today, monthNames, hour, minute, currentFocus, toast);
                }

                // Неблокирующее ожидание — позволяет перерисовать календарь из фона
                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(50);
                    continue;
                }

                var key = Console.ReadKey(true);
                redraw = true;

                if (key.Key == ConsoleKey.Escape) return null;
                
                if (key.Key == ConsoleKey.T) 
                { 
                    selectedDate = today; 
                    continue; 
                }

                if (key.Key == ConsoleKey.Tab)
                {
                    if (key.Modifiers.HasFlag(ConsoleModifiers.Shift))
                        currentFocus = (CalFocus)(((int)currentFocus - 1 + 4) % 4);
                    else
                        currentFocus = (CalFocus)(((int)currentFocus + 1) % 4);
                    continue;
                }

                if (currentFocus == CalFocus.Month)
                {
                    if (key.Key == ConsoleKey.LeftArrow) ChangeMonth(-1);
                    else if (key.Key == ConsoleKey.RightArrow) ChangeMonth(1);
                    else if (key.Key == ConsoleKey.DownArrow) currentFocus = CalFocus.Grid;
                    else if (key.Key == ConsoleKey.Enter) return selectedDate.AddHours(hour).AddMinutes(minute);
                }
                else if (currentFocus == CalFocus.Grid)
                {
                    switch (key.Key)
                    {
                        case ConsoleKey.LeftArrow:
                            if (key.Modifiers.HasFlag(ConsoleModifiers.Shift)) ChangeMonth(-1);
                            else selectedDate = selectedDate.AddDays(-1);
                            break;
                        case ConsoleKey.RightArrow:
                            if (key.Modifiers.HasFlag(ConsoleModifiers.Shift)) ChangeMonth(1);
                            else selectedDate = selectedDate.AddDays(1);
                            break;
                        case ConsoleKey.UpArrow:    
                            if (selectedDate.Day <= 7) currentFocus = CalFocus.Month;
                            else selectedDate = selectedDate.AddDays(-7); 
                            break;
                        case ConsoleKey.DownArrow:  selectedDate = selectedDate.AddDays(7);  break;
                        case ConsoleKey.Enter:      return selectedDate.AddHours(hour).AddMinutes(minute);
                    }
                }
                else 
                {
                    bool isHour = currentFocus == CalFocus.TimeHour;

                    if (key.Key == ConsoleKey.LeftArrow) currentFocus = CalFocus.TimeHour;
                    else if (key.Key == ConsoleKey.RightArrow) currentFocus = CalFocus.TimeMinute;
                    else if (key.Key == ConsoleKey.UpArrow)
                    {
                        int step = key.Modifiers.HasFlag(ConsoleModifiers.Shift) ? (isHour ? 3 : 15) : 1;
                        if (isHour) hour = (hour + step) % 24;
                        else minute = (minute + step) % 60;
                    }
                    else if (key.Key == ConsoleKey.DownArrow)
                    {
                        int step = key.Modifiers.HasFlag(ConsoleModifiers.Shift) ? (isHour ? 3 : 15) : 1;
                        if (isHour) hour = (hour - step + 24) % 24;
                        else minute = (minute - step + 60) % 60;
                    }
                    else if (char.IsDigit(key.KeyChar))
                    {
                        int val = key.KeyChar - '0';
                        if (isHour)
                        {
                            int newHr = (hour % 10) * 10 + val;
                            hour = newHr < 24 ? newHr : val;
                        }
                        else
                        {
                            int newMin = (minute % 10) * 10 + val;
                            minute = newMin < 60 ? newMin : val;
                        }
                    }
                    else if (key.Key == ConsoleKey.Enter) 
                    {
                        return selectedDate.AddHours(hour).AddMinutes(minute);
                    }
                }
            }
        }

        private static void DrawCalendar(DateTime selectedDate, DateTime today, string[] monthNames, int hour, int minute, CalFocus focus, string toast = "")
        {
            Console.CursorVisible = false;
            Console.Clear();

            // Отображаем Toast над календарем, если он есть
            if (!string.IsNullOrEmpty(toast))
            {
                AnsiConsole.MarkupLine($"[bold white on darkorange3_1] \u26A0 {Markup.Escape(toast)} [/]");
                AnsiConsole.WriteLine();
            }

            AnsiConsole.Write(new Rule("[mediumpurple1]ВЫБОР ДАТЫ[/]").RuleStyle("grey30"));
            AnsiConsole.WriteLine();

            string monthTitle = $"{monthNames[selectedDate.Month - 1].ToUpper()} {selectedDate.Year}";
            string monthPart = focus == CalFocus.Month
                ? $"[black on mediumpurple1] {monthTitle} [/]"
                : $" [bold white]{monthTitle}[/] ";

            AnsiConsole.MarkupLine($"  [grey50]Shift+\u25C0 [/]{monthPart}[grey50] \u25B6[/] +Shift");
            AnsiConsole.WriteLine();

            string[] dayHeaders = ["ПН", "ВТ", "СР", "ЧТ", "ПТ", "СБ", "ВС"];
            Console.Write("  ");
            foreach (var h in dayHeaders) AnsiConsole.Markup($"[grey50]{h,4}[/]");
            Console.WriteLine();
            AnsiConsole.MarkupLine("[grey30]  ────────────────────────────────[/]");

            int firstDow = (int)new DateTime(selectedDate.Year, selectedDate.Month, 1).DayOfWeek;
            firstDow = firstDow == 0 ? 6 : firstDow - 1;
            int daysInMonth = DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month);
            
            Console.Write("  ");
            for (int i = 0; i < firstDow; i++) Console.Write("    ");

            int col = firstDow;
            for (int d = 1; d <= daysInMonth; d++)
            {
                bool isSelected = d == selectedDate.Day && focus == CalFocus.Grid;
                bool isTargetDay = d == selectedDate.Day; 
                bool isToday = d == today.Day && selectedDate.Month == today.Month && selectedDate.Year == today.Year;
                bool isWeekend = col % 7 >= 5;

                if (isSelected) AnsiConsole.Markup($"[black on mediumpurple1] {d,2} [/]");
                else if (isToday)
                {
                    if (isTargetDay) AnsiConsole.Markup($"[black on cyan1] {d,2} [/]");
                    else AnsiConsole.Markup($" [underline cyan1]{d,2}[/] ");
                }
                else if (isTargetDay) AnsiConsole.Markup($" [mediumpurple1]{d,2}[/] ");
                else if (isWeekend) AnsiConsole.Markup($" [yellow3]{d,2}[/] ");
                else AnsiConsole.Markup($" [white]{d,2}[/] ");

                col++;
                if (col % 7 == 0 && d != daysInMonth) 
                { 
                    Console.WriteLine(); 
                    Console.Write("  "); 
                }
            }

            Console.WriteLine("\n");
            AnsiConsole.MarkupLine("[grey30]  ────────────────────────────────[/]");

            string hrPart = focus == CalFocus.TimeHour 
                ? $"[black on mediumpurple1] {hour:D2} [/]" 
                : $" [bold mediumpurple1]{hour:D2}[/] "; 
            
            string minPart = focus == CalFocus.TimeMinute 
                ? $"[black on mediumpurple1] {minute:D2} [/]" 
                : $" [bold mediumpurple1]{minute:D2}[/] ";

            AnsiConsole.Markup($"  [grey50]ВРЕМЯ [/] {hrPart}[grey30]:[/]{minPart}");
            
            if (focus == CalFocus.Month)
                AnsiConsole.Markup("   [grey30]\u2190\u2192 \u0441\u043c\u0435\u043d\u0430 \u043c\u0435\u0441\u044f\u0446\u0430[/]");
            else if (focus == CalFocus.Grid)
                AnsiConsole.Markup("   [grey30]\u2190\u2192\u2191\u2193 \u0434\u043d\u0438   Shift+\u2190\u2192 \u043c\u0435\u0441\u044f\u0446[/]");
            else
                AnsiConsole.Markup("   [grey30]\u2191\u2193 \u0448\u0430\u0433 1   Shift+\u2191\u2193 \u0448\u0430\u0433 15[/]");
            
            Console.WriteLine();
            
            var final = selectedDate.AddHours(hour).AddMinutes(minute);
            AnsiConsole.MarkupLine($"  [grey50]ИТОГО [/]  [bold white]{final:dd MMMM yyyy, HH:mm}[/]");
            
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[grey30]  Tab / Shift+Tab \u2014 фокус   T \u2014 сегодня   Enter \u2014 ок   Esc \u2014 назад[/]");
        }
    }
}

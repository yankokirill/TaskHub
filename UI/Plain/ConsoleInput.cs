using System;

namespace TaskHub.UI.Plain
{
    internal static class ConsoleInput
    {
        public static string ReadString(string prompt, string? defaultValue = null)
        {
            Console.Write($"{prompt} ");
            string? input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) && defaultValue != null ? defaultValue : (input ?? "");
        }

        public static bool Confirm(string prompt)
        {
            Console.Write($"{prompt} (да/нет): ");
            string? answer = Console.ReadLine();
            return string.Equals(answer?.Trim(), "да", StringComparison.OrdinalIgnoreCase);
        }

        public static T ReadEnum<T>(string prompt, T defaultValue) where T : struct, Enum
        {
            var values = (T[])Enum.GetValues(typeof(T));
            while (true)
            {
                Console.WriteLine($"\n{prompt}:");
                for (int i = 0; i < values.Length; i++)
                {
                    Console.WriteLine($"  {i} - {values[i]}");
                }
                
                string input = ReadString($"Выберите вариант [{defaultValue}]:").Trim();
                if (string.IsNullOrEmpty(input)) return defaultValue;

                if (int.TryParse(input, out int idx) && idx >= 0 && idx < values.Length)
                    return values[idx];

                if (Enum.TryParse<T>(input, ignoreCase: true, out T parsed)) 
                    return parsed;

                Console.WriteLine("Неверное значение.");
            }
        }

        public static T? ReadEnumNullable<T>(string prompt) where T : struct, Enum
        {
            var values = (T[])Enum.GetValues(typeof(T));
            while (true)
            {
                Console.WriteLine($"\n{prompt}:");
                Console.WriteLine("  0 - Все (сбросить)");
                for (int i = 0; i < values.Length; i++)
                {
                    Console.WriteLine($"  {i + 1} - {values[i]}");
                }

                string input = ReadString("Выберите вариант [Все (сбросить)]:").Trim();
                if (string.IsNullOrEmpty(input) || input == "0") return null;

                if (int.TryParse(input, out int idx) && idx >= 1 && idx <= values.Length)
                    return values[idx - 1];

                if (Enum.TryParse<T>(input, ignoreCase: true, out T parsed)) 
                    return parsed;

                Console.WriteLine("Неверное значение.");
            }
        }

        public static DateTime? ReadDate(string prompt, DateTime? defaultValue)
        {
            string hint = defaultValue.HasValue ? defaultValue.Value.ToString("dd.MM.yyyy HH:mm") : "пусто";
            while (true)
            {
                Console.Write($"{prompt} (дд.мм.гггг чч:мм) [{hint}]: ");
                string? input = Console.ReadLine()?.Trim();
                
                if (string.IsNullOrEmpty(input)) return defaultValue;
                
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", 
                    System.Globalization.CultureInfo.InvariantCulture, 
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                    return dt;
                    
                Console.WriteLine("Неверный формат. Пример: 31.12.2025 18:00");
            }
        }

        public static void PressEnter(string? message = null)
        {
            if (message != null) Console.WriteLine(message);
            Console.WriteLine("(Нажмите Enter для продолжения)");
            Console.ReadLine();
        }
    }
}

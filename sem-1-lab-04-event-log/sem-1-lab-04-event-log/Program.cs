using System;
using System.IO;
namespace sem_1_lab_04_event_log
{

    public class LogEntry
    {
        public DateTime Timestamp;
        public string Level;
        public string Category;
        public string Message;
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("event_server.log");

            LogEntry[] entries = ParseLog(lines);

            LogEntry[] errors = FilterByLevel(entries, "Error");
            Console.WriteLine($"Ошибок (Error): {errors.Length}");

            LogEntry[] warnings = FilterByLevel(entries, "Warning");
            Console.WriteLine($"Предупреждений (Warning): {warnings.Length}");

            LogEntry[] combat = FilterByCategory(entries, "Combat");
            Console.WriteLine($"Combat: {combat.Length}");

            LogEntry[] sept2 = FilterByDate(entries, new DateTime(2026, 9, 2));
            Console.WriteLine($"Записей за 2 сентября: {sept2.Length}");

            LogEntry[] hearts = Search(entries, "сердце эмберфанга");
            Console.WriteLine($"Найдено 'сердце эмберфанга': {hearts.Length}");
            Console.WriteLine();

            int fatalCount = CountByLevel(entries, "Fatal");
            Console.WriteLine($"Fatal: {fatalCount}");

            int errorCount = CountByLevel(entries, "Error");
            Console.WriteLine($"Error: {errorCount}");
            Console.WriteLine();

            Console.WriteLine($"Статус: {GetServerStatus(entries)}");
        }
        
        public static LogEntry[] ParseLog(string[] lines)
        {
            LogEntry[] result = new LogEntry[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                LogEntry entry = new LogEntry();

                entry.Timestamp = DateTime.Parse(line.Substring(0, 23));

                int firstOpenBracket = line.IndexOf('[');
                int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
                int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
                int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

                entry.Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
                entry.Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
                entry.Message = line.Substring(secondCloseBracket + 2);

                result[i] = entry;


            }

            return result;
        }

        public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    => General(entries, entry => entry.Timestamp.Date == date.Date);

        public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    => General(entries, entry => entry.Level == level);

        public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    => General(entries, entry => entry.Category == category);

        public static LogEntry[] Search(LogEntry[] entries, string text)
    => General(entries, entry => entry.Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);

        public static int CountByLevel(LogEntry[] entries, string level)
        {
            int resultCount = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    resultCount++;
                }
            }

            return resultCount;
        }

        public static string GetServerStatus(LogEntry[] entries)
        {
            bool error = false;

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
                {
                    return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
                }

                if (entries[i].Level == "Error")
                {
                    error = true;
                }

            }

            if (error)
            {
                return "Есть ошибки: требуется проверка";
            }

            return "Сервер работает штатно";
        }

        private static LogEntry[] General(LogEntry[] entries, Func <LogEntry, bool> condition)
        {
            LogEntry[] temporaryResult = new LogEntry[entries.Length];
            int resultCount = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (condition(entries[i]))
                {
                    temporaryResult[resultCount] = entries[i];
                    resultCount++;
                }
            }

            LogEntry[] result = new LogEntry[resultCount];
            Array.Copy(temporaryResult, result, resultCount);

            return result;
        }
    }
}
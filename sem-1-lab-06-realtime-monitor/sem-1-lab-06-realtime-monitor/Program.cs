using System;
using System.Threading;

internal class Program
{
    private static double[] cpuHistory = new double[20];
    private static double[] ramHistory = new double[20];
    private static double[] temperatureHistory = new double[20];

    private static readonly object dataLock = new object();

    private static void Main()
    {
        // Создаём объект, который будет получать данные о состоянии сервера.
        var monitor = new ServerMonitor();

        // Сообщаем библиотеке, какой метод нужно вызывать
        // каждый раз, когда появляются новые данные.
        monitor.DataReceived += OnDataReceived;
        // Запускаем получение данных.
        // После этого библиотека сама будет передавать новые значения примерно раз в секунду.
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.WriteLine("Для завершения нажмите Enter.");

        while (true)
        {
            lock (dataLock)
            {
                Console.Clear();

                Console.WriteLine("=== Мониторинг сервера ===");
                Console.WriteLine("Для завершения нажмите Enter.\n");

                Console.WriteLine($"CPU: {cpuHistory[19]:F0}%");
                Console.WriteLine($"RAM: {ramHistory[19]:F0}%");
                Console.WriteLine($"Temperature: {temperatureHistory[19]:F0} °C");

                DrawGraph("CPU", cpuHistory);
                DrawGraph("RAM", ramHistory);
                DrawGraph("Temperature", temperatureHistory);
            }

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    break;
                }
            }

            Thread.Sleep(1000);
        }

        // При желании можно остановить получение данных.
        monitor.Stop();

        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        lock (dataLock)
        {
            UpdateHistory(cpuHistory, cpu);
            UpdateHistory(ramHistory, ram);
            UpdateHistory(temperatureHistory, temperature);
        }
    }

    private static void UpdateHistory(double[] history, double newValue)
    {
        for (int i = 0; i < history.Length - 1; i++)
        {
            history[i] = history[i + 1];
        }

        history[history.Length - 1] = newValue;
    }

    private static void DrawGraph(string title, double[] history)
    {
        int height = 10;
        int width = history.Length;

        Console.WriteLine($"\n--- {title} ---");

        for (int row = height; row >= 1; row--)
        {
            Console.Write($"{row * 10,3} | ");

            for (int i = 0; i < width; i++)
            {
                int value = (int)Math.Round(history[i]);
                int filled = (int)Math.Round(value / 100.0 * height);

                if (row <= filled)
                {
                    Console.Write("#");
                }
                else
                {
                    Console.Write(".");
                }
            }

            Console.WriteLine();
        }

        Console.Write("    +");

        for (int i = 0; i < width; i++)
        {
            Console.Write("-");
        }

        Console.WriteLine();
    }
}

public class Monitor
{
    public static string RenderGraph(int[] history)
    {
        const int width = 20;

        if (history.Length == 0)
        {
            return new string('.', width);
        }

        int lastValue = Math.Clamp(history[history.Length - 1], 0, 100);

        int filled = (int)Math.Round(lastValue / 100.0 * width);

        return new string('#', filled) + new string('.', width - filled);
    }
}

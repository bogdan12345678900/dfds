using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("--- Завдання 2: Виключення в асинхронному методі ---");
        await Task2_AsyncException();

        Console.WriteLine("\n--- Завдання 3: AggregateException ---");
        Task3_AggregateException();

        Console.WriteLine("\n--- Завдання 4 & 5: Скасування операції ---");
        await Task4_5_Cancellation();

        Console.WriteLine("\n--- Завдання 6 & 7: Паралельне завантаження та помилки ---");
        await Task6_7_ParallelFiles();

        Console.WriteLine("\n--- Завдання 8: Скасування групи задач ---");
        await Task8_GroupCancellation();
    }

    // 2.
    static async Task Task2_AsyncException()
    {
        try
        {
            await SimulateErrorAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Перехоплено помилку: {ex.Message}");
        }
    }

    static async Task SimulateErrorAsync()
    {
        await Task.Delay(1000);
        throw new InvalidOperationException("Щось пішло не так в асинхронній операції!");
    }
    static void Task3_AggregateException()
    {
        var task1 = Task.Run(() => throw new Exception("Помилка першої задачі"));
        var task2 = Task.Run(() => throw new Exception("Помилка другої задачі"));

        try
        {
            Task.WaitAll(task1, task2);
        }
        catch (AggregateException ae)
        {
            foreach (var inner in ae.InnerExceptions)
            {
                Console.WriteLine($"Внутрішнє виключення: {inner.Message}");
            }
        }
    }

    // 4 & 5.
    static async Task Task4_5_Cancellation()
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        cts.CancelAfter(2500);
        try
        {
            await LongRunningWorkAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операцію було скасовано користувачем (оброблено OCE).");
        }
    }

    static async Task LongRunningWorkAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();

            Console.WriteLine($"Крок {i}: Виконання роботи...");
            await Task.Delay(1000);
        }
    }

    // 6 & 7.
    static async Task Task6_7_ParallelFiles()
    {
        var tasks = new List<Task>
        {
            DownloadFileAsync("photo.jpg", false),
            DownloadFileAsync("data.zip", true),
            DownloadFileAsync("music.mp3", false)
        };

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception)
        {
            Console.WriteLine("Помилка: Один або кілька файлів не вдалося завантажити.");
        }
    }

    static async Task DownloadFileAsync(string fileName, bool shouldFail)
    {
        Random rnd = new Random();
        await Task.Delay(rnd.Next(1000, 3000));

        if (shouldFail)
            throw new Exception($"Збій завантаження {fileName}");

        Console.WriteLine($"Файл {fileName} успішно завантажено.");
    }

    // 8.
    static async Task Task8_GroupCancellation()
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        
        var tasks = new[]
        {
            DownloadWithCancelAsync("File_1", cts.Token),
            DownloadWithCancelAsync("File_2", cts.Token),
            DownloadWithCancelAsync("File_3", cts.Token)
        };
        cts.CancelAfter(1500);
        try
        {
            await Task.WhenAll(tasks);
            Console.WriteLine("Усі файли завантажено.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Завантаження групи файлів скасовано.");
        }
    }
    static async Task DownloadWithCancelAsync(string name, CancellationToken token)
    {
        Console.WriteLine($"Початок завантаження {name}...");
        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(1000, token);
            Console.WriteLine($"{name}: завантажено { (i+1)*20 }%...");
        }
        
        Console.WriteLine($"{name} ГОТОВО.");
    }
}
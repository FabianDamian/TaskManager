using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Program
{
    private static string dataFile = "tasks.json";
    private static string logFile = "log.txt";
    private static string changeLogFile = "CHANGELOG.txt";

    private static List<TaskItem> tasks = new List<TaskItem>();

    static void Main(string[] args)
    {
        LoadTasks();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== TEAM TASK MANAGER ===");
            Console.WriteLine("1. Dodaj zadanie");
            Console.WriteLine("2. Wyświetl zadania");
            Console.WriteLine("3. Zakończ zadanie");
            Console.WriteLine("4. Usuń zadanie");
            Console.WriteLine("5. Wyjście");
            Console.Write("\nWybierz opcję: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddTask(); break;
                case "2": ShowTasks(); break;
                case "3": CompleteTask(); break;
                case "4": DeleteTask(); break;
                case "5": return;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    Pause();
                    break;
            }
        }
    }

    // ======================== LOGIKA ========================

    static void AddTask()
    {
        Console.Write("Podaj tytuł zadania: ");
        string title = Console.ReadLine();

        Console.Write("Przydziel do (imię): ");
        string assignedTo = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Tytuł nie może być pusty.");
            Pause();
            return;
        }

        var task = new TaskItem
        {
            Id = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1,
            Title = title,
            AssignedTo = assignedTo,
            CreatedAt = DateTime.Now,
            IsCompleted = false
        };

        tasks.Add(task);
        SaveTasks();

        Log($"Dodano zadanie ID {task.Id}");
        AddChangeLog($"Dodano zadanie: {task.Title}");

        Console.WriteLine("Zadanie dodane.");
        Pause();
    }

    static void ShowTasks()
    {
        Console.WriteLine("\n=== LISTA ZADAŃ ===");

        if (!tasks.Any())
        {
            Console.WriteLine("Brak zadań.");
        }
        else
        {
            foreach (var t in tasks)
            {
                Console.WriteLine(
                    $"ID: {t.Id} | {t.Title} | Osoba: {t.AssignedTo} | " +
                    $"Data: {t.CreatedAt:yyyy-MM-dd} | " +
                    $"Status: {(t.IsCompleted ? "ZAKOŃCZONE" : "AKTYWNE")}"
                );
            }
        }

        Pause();
    }

    static void CompleteTask()
    {
        Console.Write("Podaj ID zadania do zakończenia: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                task.IsCompleted = true;
                SaveTasks();

                Log($"Zakończono zadanie ID {id}");
                AddChangeLog($"Zakończono zadanie ID {id}");

                Console.WriteLine("Zadanie zakończone.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono zadania.");
            }
        }
        else
        {
            Console.WriteLine("Niepoprawne ID.");
        }

        Pause();
    }

    static void DeleteTask()
    {
        Console.Write("Podaj ID zadania do usunięcia: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                tasks.Remove(task);
                SaveTasks();

                Log($"Usunięto zadanie ID {id}");
                AddChangeLog($"Usunięto zadanie ID {id}");

                Console.WriteLine("Zadanie usunięte.");
            }
            else
            {
                Console.WriteLine("Nie znaleziono zadania.");
            }
        }
        else
        {
            Console.WriteLine("Niepoprawne ID.");
        }

        Pause();
    }

    // ======================== PLIK ========================

    static void LoadTasks()
    {
        if (!File.Exists(dataFile))
            return;

        var json = File.ReadAllText(dataFile);
        tasks = JsonSerializer.Deserialize<List<TaskItem>>(json)
                ?? new List<TaskItem>();
    }

    static void SaveTasks()
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(dataFile, json);
    }

    // ======================== LOGI ========================

    static void Log(string message)
    {
        var log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
        File.AppendAllText(logFile, log + Environment.NewLine);
    }

    static void AddChangeLog(string entry)
    {
        var logEntry = $"{DateTime.Now:yyyy-MM-dd} - {entry}";
        File.AppendAllText(changeLogFile, logEntry + Environment.NewLine);
    }

    // ======================== POMOCNICZE ========================

    static void Pause()
    {
        Console.WriteLine("\nNaciśnij dowolny klawisz...");
        Console.ReadKey();
    }
}

// ======================== MODEL ========================

class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsCompleted { get; set; }
}
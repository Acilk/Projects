using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace ToDoApp;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        string path  = "tasks.csv";
        List<TodoTask> tasks = new List<TodoTask>();

        CreateFile();
        tasks = LoadTasks(path);

        while(running)
        {
            Console.Clear();
            Welcomming();
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey key = keyInfo.Key;

            switch (key)
            {
                case ConsoleKey.D1: ChangeStatus(tasks, path); break;
                case ConsoleKey.D2: AddTask(tasks, path);      break;
                case ConsoleKey.D3: RemoveTask(tasks, path);   break;
                case ConsoleKey.D4: ShowHistory(tasks);        break;
                case ConsoleKey.D5: running = false;           break;
            }

            Console.Clear();
        }
    }
    

    class TodoTask
    {
        public string Name;
        public string Description;
        public string Status;
        public string Date;

        public TodoTask(string name, string description)
        {
            Name        = name;
            Description = description;
            Status      = "New"; 
            Date        = DateTime.Now.ToString("dd-MM-yyyy");
        }
    }

    static void Welcomming()
    {
        Console.WriteLine("Welcome in To-Do App!");
        Console.WriteLine();
        Console.WriteLine("Start Menu:");
        Console.WriteLine("1. Change Status");
        Console.WriteLine("2. Create New Task");
        Console.WriteLine("3. Remove Task");
        Console.WriteLine("4. Tasks's History");
        Console.WriteLine("5. Exit Program");
        Console.WriteLine();
    }

    static void CreateFile()
    {
        string path = "tasks.csv";

        if (!File.Exists(path))
        {
            File.Create(path).Close();
        }
    }

    static void AddTask(List<TodoTask> tasks, string path)
    {
        Console.WriteLine("Enter task name:");
        string name = Console.ReadLine();

        Console.Clear();

        Console.WriteLine("Enter task description:");
        string description = Console.ReadLine();

        Console.Clear();

        TodoTask task = new TodoTask(name, description);

        tasks.Add(task);

        SaveTasks(tasks, path);

        Console.WriteLine($"\nTask '{task.Name}' added successfully!");
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    static void ChangeStatus(List<TodoTask> tasks, string path)
    {
        int index = ShowTasks(tasks);

        if (index < 0 || index >= tasks.Count)
        {
            Console.WriteLine("Invalid choice!");
            return;
        }
        
        TodoTask selectedTask = tasks[index];
        Console.WriteLine($"You selected: {selectedTask.Name}");

        Console.WriteLine();
        Console.WriteLine("Please, choose status for task:");
        Console.WriteLine("1.New");
        Console.WriteLine("2.Started");
        Console.WriteLine("3.In progress");
        Console.WriteLine("4.Completed");
        Console.WriteLine("5.Abandoned");
        Console.WriteLine("6.Exit from ChangeStatus");

        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        ConsoleKey key = keyInfo.Key;

        switch (key)
        {
            case ConsoleKey.D1: selectedTask.Status = "New";         break;
            case ConsoleKey.D2: selectedTask.Status = "Started";     break;
            case ConsoleKey.D3: selectedTask.Status = "In progress"; break;
            case ConsoleKey.D4: selectedTask.Status = "Completed";   break;
            case ConsoleKey.D5: selectedTask.Status = "Abandoned";   break;
            case ConsoleKey.D6: return;
        }

        SaveTasks(tasks, path);

        Console.Clear();

        Console.WriteLine($"\nTask '{tasks[index].Name}' has been change status successfully!");
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    static void RemoveTask(List<TodoTask> tasks, string path)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks avilable!");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey(true);
            return;
        }

        int index = ShowTasks(tasks);

        TodoTask selectedTask = tasks[index];
        Console.WriteLine($"You selected: {selectedTask.Name}");

        Console.WriteLine();
        Console.WriteLine("Do you want to delete this task?");
        Console.WriteLine("1.Yes");
        Console.WriteLine("2.No");
        Console.WriteLine();

        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        ConsoleKey key = keyInfo.Key;

        int remove = 0;

        switch (key)
        {
            case ConsoleKey.D1: remove = 1; break;
            case ConsoleKey.D2: return;
        }

        if (remove == 1)
        {
            string taskName = tasks[index].Name;
            tasks.RemoveAt(index);
            Console.WriteLine($"\nTask '{tasks[index].Name}' has been remove successfully!");
            Console.WriteLine("Press any key to return to menu...");
        }
        SaveTasks(tasks, path);

        Console.ReadKey();
    }

    static void ShowHistory(List<TodoTask> tasks)
    {
        Console.WriteLine("Completed Task's History:");

        bool hasCompleted = false;

        foreach (var task in tasks)
        {
            if (task.Status == "Completed")
            {
                hasCompleted = true;
                Console.WriteLine($"{tasks.Count}.{task.Name} - {task.Description} | {task.Status} | {task.Date}");
            }
            
            if (!hasCompleted)
            {
                Console.WriteLine("You don't have a Completed tasks!");
            }
        }

        Console.WriteLine("Task's History has been showed successfully!");
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey(true);
    }

    static int ShowTasks(List<TodoTask> tasks)
    {
        Console.WriteLine("Choose task:");

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i].Name} - {tasks[i].Status}.");
        }
        Console.WriteLine();

        int numberTask = 0;

        numberTask = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("No Input"));

        int index = numberTask - 1;

        return index;
    }

    static void SaveTasks(List<TodoTask> tasks, string path)
    {
        using (StreamWriter writer = new StreamWriter(path, false))
        {
            foreach (var task in tasks)
            {
                writer.WriteLine($"{task.Name},{task.Description},{task.Status},{task.Date}");
            }
        }
    }

    static List<TodoTask> LoadTasks(string path)
    {
        List<TodoTask> tasks = new List<TodoTask>();

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split(',');

            if (parts.Length < 4)
                continue;
            

            TodoTask task  = new TodoTask(parts[0], parts[1]);
            task.Status    = parts[2];
            task.Date      = parts[3];

            tasks.Add(task);
        }
        return tasks;
    }
}

using TaskFlow.Models;

namespace TaskFlow.Services;

public class TaskManager
{
    private readonly List<TaskItem> _tasks;
    private readonly TaskStorage _storage;

    public TaskManager()
    {
        _storage = new TaskStorage();
        _tasks = _storage.LoadTasks();
    }

    public void AddTask(string title)
    {
        int nextId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;

        var newTask = new TaskItem
        {
            Id = nextId,
            Title = title,
            IsCompleted = false
        };

        _tasks.Add(newTask);
        _storage.SaveTasks(_tasks);
        Console.WriteLine("Task added successfully!");
    }

    public void ShowAllTasks()
    {
        if (_tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        Console.WriteLine("\n--- Your Tasks ---");
        foreach (var task in _tasks)
        {
            string status = task.IsCompleted ? "[X]" : "[ ]";
            Console.WriteLine($"{task.Id}. {status} {task.Title}");
        }
    }

    public void CompleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        task.IsCompleted = true;
        _storage.SaveTasks(_tasks);
        Console.WriteLine("Task marked as completed!");
    }

    public void DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        _tasks.Remove(task);
        _storage.SaveTasks(_tasks);
        Console.WriteLine("Task deleted!");
    }
}

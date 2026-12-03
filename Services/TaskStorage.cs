using System.Text.Json;
using TaskFlow.Models;

namespace TaskFlow.Services;

public class TaskStorage
{
    private readonly string _filePath = "tasks.json";

    public List<TaskItem> LoadTasks()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<TaskItem>();
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TaskItem>();
            }

            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Warning] Could not load tasks: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public void SaveTasks(List<TaskItem> tasks)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error] Could not save tasks: {ex.Message}");
        }
    }
}

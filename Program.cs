using TaskFlow.Services;

var manager = new TaskManager();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== TASKFLOW: TO-DO APP ===");
    Console.WriteLine("1. View all tasks");
    Console.WriteLine("2. Add a new task");
    Console.WriteLine("3. Mark task as completed");
    Console.WriteLine("4. Delete a task");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            manager.ShowAllTasks();
            break;

        case "2":
            Console.Write("Enter task title: ");
            string? title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title))
                manager.AddTask(title.Trim());
            else
                Console.WriteLine("Title cannot be empty.");
            break;

        case "3":
            Console.Write("Enter task ID to complete: ");
            if (int.TryParse(Console.ReadLine(), out int completeId))
                manager.CompleteTask(completeId);
            else
                Console.WriteLine("Invalid ID.");
            break;

        case "4":
            Console.Write("Enter task ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
                manager.DeleteTask(deleteId);
            else
                Console.WriteLine("Invalid ID.");
            break;

        case "5":
            isRunning = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid option, please try again.");
            break;
    }
}
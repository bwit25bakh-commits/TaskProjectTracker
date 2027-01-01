
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Globalization;

namespace TaskProjectTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonTaskRepository repository = new JsonTaskRepository();
            ActivityLogger logger = new ActivityLogger();
            TaskManager manager = new TaskManager(repository, logger);

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==============================================");
                Console.WriteLine("          TASK & PROJECT TRACKER");
                Console.WriteLine("==============================================");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("           PROJECT MANAGEMENT CONSOLE");
                Console.ResetColor();

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(" 1. TASK MANAGEMENT");
                Console.ResetColor();

                Console.WriteLine("    1. Create New Task");
                Console.WriteLine("    2. View All Tasks");
                Console.WriteLine("    3. Update Task");
                Console.WriteLine("    4. Delete Task");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n 2. SEARCH & SORT");
                Console.ResetColor();

                Console.WriteLine("    5. Search Tasks");
                Console.WriteLine("    6. Sort Tasks");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n 3. REPORTS & ACTIVITY");
                Console.ResetColor();

                Console.WriteLine("    7. Generate Reports");
                Console.WriteLine("    8. View Activity Log");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  0. Exit Application");
                Console.ResetColor();

                Console.WriteLine("\n==============================================");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(" Enter your choice: ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateTask(manager);
                        break;

                    case "2":
                        ViewAllTasks(manager);
                        break;

                    case "3":
                        UpdateTask(manager);
                        break;

                    case "4":
                        DeleteTask(manager);
                        break;

                    case "5":
                        SearchTasks(manager);
                        break;

                    case "6":
                        SortTasks(manager);
                        break;

                    case "7":
                        GenerateReports(manager);
                        break;

                    case "8":
                        ViewActivityLog();
                        break;

                    case "0":
                        running = false;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(
                            "\nThank you for using Task & Project Tracker!");
                        Console.ResetColor();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        Console.ResetColor();
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        // CREATE TASK
        static void CreateTask(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== CREATE NEW TASK ==========");

            Console.Write("Task ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Task Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Due Date (dd/MM/yyyy): ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dueDate))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            Console.Write("Priority (Low/Medium/High): ");

            if (!Enum.TryParse(
                Console.ReadLine(),
                true,
                out Priority priority) ||
                !Enum.IsDefined(typeof(Priority), priority))
            {
                Console.WriteLine("Invalid priority.");
                return;
            }

            Console.Write("Assignee: ");
            string assignee = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(assignee))
            {
                Console.WriteLine("Required fields cannot be empty.");
                return;
            }

            try
            {
                Task task = new Task(
                    id, title, description, dueDate, priority, assignee);

                manager.CreateTask(task);

                Console.WriteLine("\nTask created successfully!");
                Console.WriteLine($"Task ID: {id}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // VIEW ALL TASKS
        static void ViewAllTasks(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== ALL TASKS ==========");

            List<Task> tasks = manager.GetAllTasks();

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            Console.WriteLine($"\nTotal Tasks: {tasks.Count}");
            Console.WriteLine($"To Do: {tasks.Count(t => t.Status == TaskStatus.ToDo)}");
            Console.WriteLine($"In Progress: {tasks.Count(t => t.Status == TaskStatus.InProgress)}");
            Console.WriteLine($"Completed: {tasks.Count(t => t.Status == TaskStatus.Done)}");

            foreach (Task task in tasks)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine($"ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Due Date: {task.DueDate:dd/MM/yyyy}");
                Console.WriteLine($"Priority: {task.Priority}");
                Console.WriteLine($"Assignee: {task.Assignee}");
                Console.WriteLine($"Status: {task.Status}");
            }
        }

        // UPDATE TASK
        static void UpdateTask(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== UPDATE TASK ==========");

            Console.Write("Enter Task ID: ");
            string id = Console.ReadLine() ?? "";

            Task? task = manager.GetAllTasks()
                .FirstOrDefault(t =>
                    string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));

            if (task == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }

            Console.WriteLine("\n1. To Do");
            Console.WriteLine("2. In Progress");
            Console.WriteLine("3. Done");

            Console.Write("Select new status: ");

            TaskStatus status;

            switch (Console.ReadLine())
            {
                case "1":
                    status = TaskStatus.ToDo;
                    break;

                case "2":
                    status = TaskStatus.InProgress;
                    break;

                case "3":
                    status = TaskStatus.Done;
                    break;

                default:
                    Console.WriteLine("Invalid status.");
                    return;
            }

            task.UpdateStatus(status);
            manager.UpdateTask(task);

            Console.WriteLine("Task status updated successfully!");
        }

        // DELETE TASK
        static void DeleteTask(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== DELETE TASK ==========");

            Console.Write("Enter Task ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Are you sure? (Y/N): ");

            if (!string.Equals(
                Console.ReadLine(),
                "Y",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Deletion cancelled.");
                return;
            }

            bool deleted = manager.DeleteTask(id);

            Console.WriteLine(deleted
                ? "Task deleted successfully!"
                : "Task not found.");
        }

        // SEARCH TASKS
        static void SearchTasks(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== SEARCH TASKS ==========");

            Console.Write("Enter Task ID, Title or Assignee: ");
            string keyword = Console.ReadLine() ?? "";

            List<Task> results = manager.SearchTasks(keyword);

            if (results.Count == 0)
            {
                Console.WriteLine("No matching tasks found.");
                return;
            }

            foreach (Task task in results)
            {
                Console.WriteLine(
                    $"{task.Id} | {task.Title} | {task.Assignee} | {task.Status}");
            }
        }

        // SORT TASKS
        static void SortTasks(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== SORT TASKS ==========");

            Console.WriteLine("1. Sort by Priority");
            Console.WriteLine("2. Sort by Deadline");

            Console.Write("Choose an option: ");

            List<Task> sortedTasks;

            switch (Console.ReadLine())
            {
                case "1":
                    sortedTasks = manager.SortByPriority();
                    Console.WriteLine("\nSorted by Priority (High to Low):");
                    break;

                case "2":
                    sortedTasks = manager.SortByDeadline();
                    Console.WriteLine("\nSorted by Deadline (Earliest First):");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            foreach (Task task in sortedTasks)
            {
                Console.WriteLine(
                    $"{task.Id} | {task.Title} | {task.Priority} | " +
                    $"{task.DueDate:dd/MM/yyyy}");
            }
        }

        // GENERATE REPORTS
        static void GenerateReports(TaskManager manager)
        {
            Console.Clear();
            Console.WriteLine("========== GENERATE REPORTS ==========");

            List<Task> tasks = manager.GetAllTasks();

            ReportGenerator overdue =
                new OverdueReportGenerator(tasks);

            ReportGenerator upcoming =
                new UpcomingReportGenerator(tasks);

            string overdueReport = overdue.GenerateReport();
            string upcomingReport = upcoming.GenerateReport();

            Console.WriteLine(overdueReport);
            Console.WriteLine(upcomingReport);

            try
            {
                File.WriteAllText("OverdueReport.txt", overdueReport);
                File.WriteAllText("UpcomingReport.txt", upcomingReport);

                Console.WriteLine("\nReports saved successfully!");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not save reports: {ex.Message}");
            }
        }

        // VIEW ACTIVITY LOG
        static void ViewActivityLog()
        {
            Console.Clear();
            Console.WriteLine("========== ACTIVITY LOG ==========");

            if (!File.Exists("activity.log"))
            {
                Console.WriteLine("No activity log found.");
                return;
            }

            try
            {
                string log = File.ReadAllText("activity.log");

                Console.WriteLine(string.IsNullOrWhiteSpace(log)
                    ? "Activity log is empty."
                    : log);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not read activity log: {ex.Message}");
            }
        }
    }
}
 
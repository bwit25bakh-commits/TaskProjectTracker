using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TaskProjectTracker
{
    public class TaskManager
    {
        private List<Task> tasks;
        private readonly ITaskRepository repository;
        private readonly ActivityLogger logger;

        public TaskManager(ITaskRepository repository, ActivityLogger logger)
        {
            this.repository = repository;
            this.logger = logger;
            tasks = repository.LoadTasks();
        }

        // 1. CREATE TASK SCREEN
        public void CreateTaskScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== CREATE NEW TASK =====");
            Console.ResetColor();

            Console.Write("Enter Task ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Enter Task Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Enter Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Enter Due Date (dd/MM/yyyy): ");
            string dateInput = Console.ReadLine() ?? "";

            DateTime dueDate;

            if (DateTime.TryParseExact(
                dateInput,"dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dueDate))
            {
                Console.WriteLine("Date accepted.");
            }
            else
            {
                Console.WriteLine("Invalid date format.");
                return;
            }

            Console.WriteLine("\nPriority:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");
            Console.Write("Choose priority: ");

            string priorityInput = Console.ReadLine() ?? "";

            Priority priority;

            if (priorityInput == "1")
            {
                priority = Priority.Low;
            }
            else if (priorityInput == "2")
            {
                priority = Priority.Medium;
            }
            else if (priorityInput == "3")
            {
                priority = Priority.High;
            }
            else
            {
                Console.WriteLine("Invalid priority.");
                return;
            }

            Console.Write("Enter Assignee: ");
            string assignee = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(assignee))
            {
                Console.WriteLine("Required information cannot be empty.");
                return;
            }
            else
            {
                Task newTask = new Task(
                    id, title, description, dueDate, priority, assignee);

                try
                {
                    CreateTask(newTask);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Task created successfully!");
                    Console.ResetColor();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // 2. VIEW ALL TASKS SCREEN
        public void ViewAllTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== ALL TASKS =====");
            Console.ResetColor();

            List<Task> allTasks = GetAllTasks();

            if (allTasks.Count > 0)
            {
                DisplayTasks(allTasks);
            }
            else
            {
                Console.WriteLine("No tasks available.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // 3. UPDATE TASK SCREEN
        public void UpdateTaskScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== UPDATE TASK =====");
            Console.ResetColor();

            Console.Write("Enter Task ID: ");
            string id = Console.ReadLine() ?? "";

            Task? task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                Console.WriteLine("\nCurrent Status: " + task.Status);

                Console.WriteLine("\nSelect New Status:");
                Console.WriteLine("1. To Do");
                Console.WriteLine("2. In Progress");
                Console.WriteLine("3. Done");
                Console.Write("Choose: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    task.UpdateStatus(TaskStatus.ToDo);
                }
                else if (choice == "2")
                {
                    task.UpdateStatus(TaskStatus.InProgress);
                }
                else if (choice == "3")
                {
                    task.UpdateStatus(TaskStatus.Done);
                }
                else
                {
                    Console.WriteLine("Invalid status selection.");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    return;
                }

                UpdateTask(task);
                Console.WriteLine("Task updated successfully.");
            }
            else
            {
                Console.WriteLine("Task not found.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // 4. DELETE TASK SCREEN
        public void DeleteTaskScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== DELETE TASK =====");
            Console.ResetColor();

            Console.Write("Enter Task ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Are you sure? (Y/N): ");
            string confirmation = Console.ReadLine() ?? "";

            if (confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                bool deleted = DeleteTask(id);

                if (deleted)
                {
                    Console.WriteLine("Task deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // 5. SEARCH TASKS SCREEN
        public void SearchTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== SEARCH TASKS =====");
            Console.ResetColor();

            Console.Write("Enter ID, title or assignee: ");
            string keyword = Console.ReadLine() ?? "";

            List<Task> results = SearchTasks(keyword);

            if (results.Count > 0)
            {
                DisplayTasks(results);
            }
            else
            {
                Console.WriteLine("No matching tasks found.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // 6. SORT TASKS SCREEN
        public void SortTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== SORT TASKS =====");
            Console.ResetColor();

            Console.WriteLine("1. Sort by Priority");
            Console.WriteLine("2. Sort by Deadline");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                DisplayTasks(SortByPriority());
            }
            else if (choice == "2")
            {
                DisplayTasks(SortByDeadline());
            }
            else
            {
                Console.WriteLine("Invalid sorting option.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // DISPLAY TASK INFORMATION
        private void DisplayTasks(List<Task> taskList)
        {
            foreach (Task task in taskList)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("ID: " + task.Id);
                Console.WriteLine("Title: " + task.Title);
                Console.WriteLine("Description: " + task.Description);
                Console.WriteLine("Due Date: " + task.DueDate.ToString("dd/MM/yyyy"));
                Console.WriteLine("Priority: " + task.Priority);
                Console.WriteLine("Assignee: " + task.Assignee);
                Console.WriteLine("Status: " + task.Status);
            }

            Console.WriteLine("--------------------------------");
        }

        // TASK BUSINESS OPERATIONS

        public void CreateTask(Task task)
        {
            if (tasks.Any(t => t.Id == task.Id))
            {
                throw new InvalidOperationException("Task ID already exists.");
            }
            else
            {
                tasks.Add(task);
                repository.SaveTasks(tasks);
                logger.LogActivity($"Task {task.Id} created.");
            }
        }

        public void UpdateTask(Task updatedTask)
        {
            int index = tasks.FindIndex(t => t.Id == updatedTask.Id);

            if (index == -1)
            {
                throw new InvalidOperationException("Task not found.");
            }
            else
            {
                tasks[index] = updatedTask;
                repository.SaveTasks(tasks);
                logger.LogActivity($"Task {updatedTask.Id} updated.");
            }
        }

        public bool DeleteTask(string id)
        {
            Task? task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return false;
            }
            else
            {
                tasks.Remove(task);
                repository.SaveTasks(tasks);
                logger.LogActivity($"Task {id} deleted.");
                return true;
            }
        }

        public List<Task> GetAllTasks()
        {
            return new List<Task>(tasks);
        }

        // LINEAR SEARCH
        public List<Task> SearchTasks(string keyword)
        {
            List<Task> results = new List<Task>();

            foreach (Task task in tasks)
            {
                if (task.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    task.Assignee.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(task);
                }
                else
                {
                    // This task does not match the search keyword.
                }
            }

            return results;
        }

        // BUBBLE SORT BY PRIORITY
        public List<Task> SortByPriority()
        {
            List<Task> sortedTasks = new List<Task>(tasks);

            for (int i = 0; i < sortedTasks.Count - 1; i++)
            {
                for (int j = 0; j < sortedTasks.Count - i - 1; j++)
                {
                    if (sortedTasks[j].Priority < sortedTasks[j + 1].Priority)
                    {
                        (sortedTasks[j], sortedTasks[j + 1]) =
                        (sortedTasks[j + 1], sortedTasks[j]);
                    }
                    else
                    {
                        // No swap is required.
                    }
                }
            }

            return sortedTasks;
        }

        // BUBBLE SORT BY DEADLINE
        public List<Task> SortByDeadline()
        {
            List<Task> sortedTasks = new List<Task>(tasks);

            for (int i = 0; i < sortedTasks.Count - 1; i++)
            {
                for (int j = 0; j < sortedTasks.Count - i - 1; j++)
                {
                    if (sortedTasks[j].DueDate > sortedTasks[j + 1].DueDate)
                    {
                        (sortedTasks[j], sortedTasks[j + 1]) =
                        (sortedTasks[j + 1], sortedTasks[j]);
                    }
                    else
                    {
                        // No swap is required.
                    }
                }
            }

            return sortedTasks;
        }
    }
}

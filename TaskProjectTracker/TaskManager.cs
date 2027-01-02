using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace TaskProjectTracker
{
    public class TaskManager
    {
        // DEPENDENCIES AND TASK COLLECTION
        private List<Task> tasks;
        private readonly ITaskRepository repository;
        private readonly ActivityLogger logger;

        // CONSTRUCTOR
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

            try
            {
                Console.Write("\nEnter Task ID: ");
                string id = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(id))
                {
                    Console.WriteLine("Task ID cannot be empty.");
                }
                else if (tasks.Any(t => t.Id.Equals(id, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("This Task ID already exists.");
                }
                else
                {
                    Console.Write("Enter Task Title: ");
                    string title = Console.ReadLine()?.Trim() ?? "";
                    Console.Write("Enter Task Description: ");
                    string description = Console.ReadLine()?.Trim() ?? "";
                    Console.Write("Enter Assignee Name: ");
                    string assignee = Console.ReadLine()?.Trim() ?? "";
                    Console.Write("Enter Due Date (dd/MM/yyyy): ");
                    string dateInput = Console.ReadLine() ?? "";

                    DateTime dueDate;
                    bool validDate = DateTime.TryParseExact( dateInput,
                        "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dueDate);

                    if (string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine("Task title cannot be empty.");
                    }
                    else if (string.IsNullOrWhiteSpace(description))
                    {
                        Console.WriteLine("Description cannot be empty.");
                    }
                    else if (string.IsNullOrWhiteSpace(assignee))
                    {
                        Console.WriteLine("Assignee cannot be empty.");
                    }
                    else if (!validDate)
                    {
                        Console.WriteLine("Invalid date. Use dd/MM/yyyy.");
                    }
                    else
                    {
                        Console.WriteLine("\nSelect Priority:");
                        Console.WriteLine("1. Low");
                        Console.WriteLine("2. Medium");
                        Console.WriteLine("3. High");
                        Console.Write("Enter priority: ");
                        string priorityChoice = Console.ReadLine() ?? "";

                        Priority priority;

                        if (priorityChoice == "1")
                        {
                            priority = Priority.Low;
                        }
                        else if (priorityChoice == "2")
                        {
                            priority = Priority.Medium;
                        }
                        else if (priorityChoice == "3")
                        {
                            priority = Priority.High;
                        }
                        else
                        {
                            Console.WriteLine("Invalid priority.");
                            Pause();
                            return;
                        }

                        Task newTask = new Task(
                            id,
                            title,
                            description,
                            dueDate,
                            priority,
                            assignee);

                        CreateTask(newTask);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nTask created successfully!");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nUnable to create task: " + ex.Message);
            }

            Pause();
        }

        // 2. VIEW ALL TASKS SCREEN
        public void ViewAllTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== ALL TASKS =====");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks available.");
            }
            else
            {
                DisplayTasks(tasks);
            }

            Pause();
        }

        // 3. UPDATE TASK SCREEN
        public void UpdateTaskScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== UPDATE TASK STATUS =====");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks available.");
            }
            else
            {
                Console.Write("\nEnter Task ID: ");
                string id = Console.ReadLine()?.Trim() ?? "";
                Task? task = tasks.FirstOrDefault(t => t.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

                if (task == null)
                {
                    Console.WriteLine("\nTask not found.");
                }
                else
                {
                    Console.WriteLine("\nTask: " + task.Title);
                    Console.WriteLine("Current Status: " + task.Status);
                    Console.WriteLine("\nSelect New Status:");
                    Console.WriteLine("1. To Do");
                    Console.WriteLine("2. In Progress");
                    Console.WriteLine("3. Done");
                    Console.Write("\nEnter your choice: ");
                    string choice = Console.ReadLine() ?? "";

                    TaskStatus newStatus;

                    if (choice == "1")
                    {
                        newStatus = TaskStatus.ToDo;
                    }
                    else if (choice == "2")
                    {
                        newStatus = TaskStatus.InProgress;
                    }
                    else if (choice == "3")
                    {
                        newStatus = TaskStatus.Done;
                    }
                    else
                    {
                        Console.WriteLine("Invalid status choice.");
                        Pause();
                        return;
                    }

                    try
                    {
                        task.UpdateStatus(newStatus);
                        UpdateTask(task);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nTask status updated successfully!");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("\nUnable to update task: " + ex.Message);
                    }
                }
            }

            Pause();
        }

        // 4. DELETE TASK SCREEN
        public void DeleteTaskScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== DELETE TASK =====");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks available.");
            }
            else
            {
                Console.Write("\nEnter Task ID: ");
                string id = Console.ReadLine()?.Trim() ?? "";
                Task? task = tasks.FirstOrDefault(t => t.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

                if (task == null)
                {
                    Console.WriteLine("\nTask not found.");
                }
                else
                {
                    Console.WriteLine("\nTask: " + task.Title);
                    Console.Write("Are you sure you want to delete it? (Y/N): ");
                    string confirmation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

                    if (confirmation == "Y")
                    {
                        try
                        {
                            DeleteTask(task.Id);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nTask deleted successfully!");
                            Console.ResetColor();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("\nUnable to delete task: " + ex.Message);
                        }
                    }
                    else if (confirmation == "N")
                    {
                        Console.WriteLine("\nDeletion cancelled.");
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid confirmation.");
                    }
                }
            }

            Pause();
        }

        // 5. SEARCH TASKS SCREEN
        public void SearchTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== SEARCH TASKS =====");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks available.");
            }
            else
            {
                Console.Write("\nEnter Task ID, Title or Assignee: ");
                string keyword = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    Console.WriteLine("\nSearch keyword cannot be empty.");
                }
                else
                {
                    List<Task> results = SearchTasks(keyword);

                    if (results.Count == 0)
                    {
                        Console.WriteLine("\nNo matching tasks found.");
                    }
                    else
                    {
                        Console.WriteLine("\nSearch Results:");
                        DisplayTasks(results);
                    }
                }
            }

            Pause();
        }

        // 6. SORT TASKS SCREEN
        public void SortTasksScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== SORT TASKS =====");
            Console.ResetColor();

            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks available.");
            }
            else
            {
                Console.WriteLine("\n1. Sort by Priority (High to Low)");
                Console.WriteLine("2. Sort by Deadline (Earliest First)");
                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine() ?? "";

                List<Task> sortedTasks;

                if (choice == "1")
                {
                    sortedTasks = SortByPriority();
                    Console.WriteLine("\nTasks sorted by priority:");
                    DisplayTasks(sortedTasks);
                }
                else if (choice == "2")
                {
                    sortedTasks = SortByDeadline();
                    Console.WriteLine("\nTasks sorted by deadline:");
                    DisplayTasks(sortedTasks);
                }
                else
                {
                    Console.WriteLine("\nInvalid sorting choice.");
                }
            }

            Pause();
        }

        // 7. CREATE TASK
        public void CreateTask(Task task)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }
            else if (tasks.Any(t => t.Id.Equals(task.Id, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("A task with this ID already exists.");
            }
            else
            {
                tasks.Add(task);

                try
                {
                    repository.SaveTasks(tasks);
                    logger.LogActivity("Created task: " + task.Id + " - " + task.Title);
                }
                catch
                {
                    tasks.Remove(task);
                    throw;
                }
            }
        }

        // 8. UPDATE TASK
        public void UpdateTask(Task updatedTask)
        {
            if (updatedTask == null)
            {
                throw new ArgumentNullException(nameof(updatedTask));
            }
            else
            {
                int taskIndex = tasks.FindIndex(t => t.Id.Equals(updatedTask.Id, StringComparison.OrdinalIgnoreCase));

                if (taskIndex == -1)
                {
                    throw new InvalidOperationException("Task not found.");
                }
                else
                {
                    Task previousTask = tasks[taskIndex];
                    tasks[taskIndex] = updatedTask;

                    try
                    {
                        repository.SaveTasks(tasks);
                        logger.LogActivity("Updated task status: " + updatedTask.Id + " - " + updatedTask.Status);
                    }
                    catch
                    {
                        tasks[taskIndex] = previousTask;
                        throw;
                    }
                }
            }
        }

        // 9. DELETE TASK
        public void DeleteTask(string id)
        {
            Task? task = tasks.FirstOrDefault(t => t.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

            if (task == null)
            {
                throw new InvalidOperationException("Task not found.");
            }
            else
            {
                tasks.Remove(task);

                try
                {
                    repository.SaveTasks(tasks);
                    logger.LogActivity("Deleted task: " + task.Id + " - " + task.Title);
                }
                catch
                {
                    tasks.Add(task);
                    throw;
                }
            }
        }

        // 10. GET ALL TASKS
        public List<Task> GetAllTasks()
        {
            return new List<Task>(tasks);
        }

        // 11. SEARCH ALGORITHM
        public List<Task> SearchTasks(string keyword)
        {
            List<Task> results = new List<Task>();

            foreach (Task task in tasks)
            {
                bool matchesId = task.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase);
                bool matchesTitle = task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase);
                bool matchesAssignee = task.Assignee.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                if (matchesId || matchesTitle || matchesAssignee)
                {
                    results.Add(task);
                }
            }

            return results;
        }

        // 12. BUBBLE SORT BY PRIORITY
        public List<Task> SortByPriority()
        {
            List<Task> sortedTasks = new List<Task>(tasks);

            for (int i = 0; i < sortedTasks.Count - 1; i++)
            {
                for (int j = 0; j < sortedTasks.Count - i - 1; j++)
                {
                    if (sortedTasks[j].Priority < sortedTasks[j + 1].Priority)
                    {
                        Task temporaryTask = sortedTasks[j];
                        sortedTasks[j] = sortedTasks[j + 1];
                        sortedTasks[j + 1] = temporaryTask;
                    }
                }
            }

            return sortedTasks;
        }

        // 13. BUBBLE SORT BY DEADLINE
        public List<Task> SortByDeadline()
        {
            List<Task> sortedTasks = new List<Task>(tasks);

            for (int i = 0; i < sortedTasks.Count - 1; i++)
            {
                for (int j = 0; j < sortedTasks.Count - i - 1; j++)
                {
                    if (sortedTasks[j].DueDate > sortedTasks[j + 1].DueDate)
                    {
                        Task temporaryTask = sortedTasks[j];
                        sortedTasks[j] = sortedTasks[j + 1];
                        sortedTasks[j + 1] = temporaryTask;
                    }
                }
            }

            return sortedTasks;
        }

        // 14. DISPLAY TASKS
        private void DisplayTasks(List<Task> taskList)
        {
            foreach (Task task in taskList)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Task ID:     " + task.Id);
                Console.WriteLine("Title:       " + task.Title);
                Console.WriteLine("Description: " + task.Description);
                Console.WriteLine("Due Date:    " + task.DueDate.ToString("dd/MM/yyyy"));
                Console.WriteLine("Priority:    " + task.Priority);
                Console.WriteLine("Assignee:    " + task.Assignee);
                Console.WriteLine("Status:      " + task.Status);

                if (task.IsOverdue())
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Task Status: OVERDUE");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("----------------------------------------");
        }

        // 15. GENERATE REPORTS SCREEN
        public void GenerateReportsScreen()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== GENERATE REPORTS =====");
                Console.ResetColor();
                Console.WriteLine("\n1. Overdue Tasks Report");
                Console.WriteLine("2. Upcoming Tasks Report");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("\nChoose an option: ");
                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    GenerateAndSaveReport(true);
                }
                else if (choice == "2")
                {
                    GenerateAndSaveReport(false);
                }
                else if (choice == "0")
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("\nInvalid choice.");
                    Pause();
                }
            }
        }

        // 16. GENERATE AND SAVE SELECTED REPORT
        private void GenerateAndSaveReport(bool isOverdueReport)
        {
            try
            {
                ReportGenerator reportGenerator;

                if (isOverdueReport)
                {
                    reportGenerator = new OverdueReportGenerator(GetAllTasks());
                }
                else
                {
                    reportGenerator = new UpcomingReportGenerator(GetAllTasks());
                }

                string reportContent = reportGenerator.GenerateReport();
                string reportsFolder = Path.Combine(AppContext.BaseDirectory, "Data", "Reports");
                Directory.CreateDirectory(reportsFolder);

                string fileName;

                if (isOverdueReport)
                {
                    fileName = "OverdueReport.txt";
                }
                else
                {
                    fileName = "UpcomingReport.txt";
                }

                string filePath = Path.Combine(reportsFolder, fileName);
                File.WriteAllText(filePath, reportContent);

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== REPORT RESULT =====");
                Console.ResetColor();
                Console.WriteLine("\n" + reportContent);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nReport saved successfully!");
                Console.ResetColor();
                Console.WriteLine("Saved location: " + filePath);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("\nPermission denied: " + ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine("\nFile error while saving report: " + ex.Message);
            }

            Pause();
        }

        // 17. COMMON PAUSE METHOD
        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}

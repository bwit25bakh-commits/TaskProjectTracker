using System;
using System.Collections.Generic;
using System.Text;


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

        public void CreateTask(Task task)
        {
            if (tasks.Any(t => t.Id == task.Id))
            {
                throw new InvalidOperationException("Task ID already exists.");
            }

            tasks.Add(task);
            repository.SaveTasks(tasks);
            logger.LogActivity($"Task {task.Id} created.");
        }

        public void UpdateTask(Task updatedTask)
        {
            int index = tasks.FindIndex(t => t.Id == updatedTask.Id);

            if (index == -1)
            {
                throw new InvalidOperationException("Task not found.");
            }

            tasks[index] = updatedTask;
            repository.SaveTasks(tasks);
            logger.LogActivity($"Task {updatedTask.Id} updated.");
        }

        public bool DeleteTask(string id)
        {
            Task? task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return false;
            }

            tasks.Remove(task);
            repository.SaveTasks(tasks);
            logger.LogActivity($"Task {id} deleted.");

            return true;
        }

        public List<Task> GetAllTasks()
        {
            return new List<Task>(tasks);
        }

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
            }

            return results;
        }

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
                }
            }

            return sortedTasks;
        }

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
                }
            }

            return sortedTasks;
        }
    }
}


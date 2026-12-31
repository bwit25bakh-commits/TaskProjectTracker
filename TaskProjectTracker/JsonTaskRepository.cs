using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TaskProjectTracker
{
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string filePath = "tasks.json";

        public List<Task> LoadTasks()
        {
            if (!File.Exists(filePath))
            {
                return new List<Task>();
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Task>>(json)
                   ?? new List<Task>();
        }

        public void SaveTasks(List<Task> tasks)
        {
            string json = JsonSerializer.Serialize(
                tasks,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(filePath, json);
        }
    }
}


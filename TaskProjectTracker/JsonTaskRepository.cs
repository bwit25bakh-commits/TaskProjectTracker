using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaskProjectTracker
{
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string dataFolder =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private string FilePath =>
            Path.Combine(dataFolder, "tasks.json");

        public JsonTaskRepository()
        {
            Directory.CreateDirectory(dataFolder);
        }

        public List<Task> LoadTasks()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return new List<Task>();
                }

                string json = File.ReadAllText(FilePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Task>();
                }

                return JsonSerializer.Deserialize<List<Task>>(json)
                       ?? new List<Task>();
            }
            catch (JsonException)
            {
                Console.WriteLine(
                    "Warning: The task JSON file contains invalid data.");

                return new List<Task>();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"File reading error: {ex.Message}");
                return new List<Task>();
            }
        }

        public void SaveTasks(List<Task> tasks)
        {
            Directory.CreateDirectory(dataFolder);

            string json = JsonSerializer.Serialize(
                tasks,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }
    }
}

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

        // LOAD TASKS FROM JSON FILE
        public List<Task> LoadTasks()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return new List<Task>();
                }
                else
                {
                    string json = File.ReadAllText(FilePath);

                    if (string.IsNullOrWhiteSpace(json))
                    {
                        return new List<Task>();
                    }
                    else
                    {
                        return JsonSerializer.Deserialize<List<Task>>(json)
                               ?? new List<Task>();
                    }
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine(
                    $"Invalid JSON data: {ex.Message}");

                return new List<Task>();
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    $"File reading error: {ex.Message}");

                return new List<Task>();
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    $"Permission denied: {ex.Message}");

                return new List<Task>();
            }
        }

        // SAVE TASKS TO JSON FILE
        public void SaveTasks(List<Task> tasks)
        {
            try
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
            catch (IOException ex)
            {
                throw new IOException(
                    "Unable to save tasks to the JSON file.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException(
                    "Permission denied while saving tasks.", ex);
            }
        }
    }
}

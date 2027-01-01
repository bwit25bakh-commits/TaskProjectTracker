using System;
using System.IO;

namespace TaskProjectTracker
{
    public class ActivityLogger
    {
        private readonly string dataFolder =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private string LogFilePath =>
            Path.Combine(dataFolder, "activity.log");

        public ActivityLogger()
        {
            Directory.CreateDirectory(dataFolder);
        }

        // Record an activity
        public void LogActivity(string message)
        {
            try
            {
                string logEntry =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

                File.AppendAllText(
                    LogFilePath,
                    logEntry + Environment.NewLine);

                Console.WriteLine("Activity recorded successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    $"Unable to write activity log: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine(
                    $"Permission denied: {ex.Message}");
            }
        }

        // Read activity history
        public string ReadActivityLog()
        {
            try
            {
                if (File.Exists(LogFilePath))
                {
                    string content = File.ReadAllText(LogFilePath);

                    if (string.IsNullOrWhiteSpace(content))
                    {
                        return "Activity log is empty.";
                    }
                    else
                    {
                        return content;
                    }
                }
                else
                {
                    return "No activity history found.";
                }
            }
            catch (IOException ex)
            {
                return $"Unable to read activity log: {ex.Message}";
            }
            catch (UnauthorizedAccessException ex)
            {
                return $"Permission denied: {ex.Message}";
            }
        }
    }
}

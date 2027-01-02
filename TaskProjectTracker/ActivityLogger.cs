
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

        // RECORD AN ACTIVITY
        public void LogActivity(string message)
        {
            try
            {
                string logEntry =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

                File.AppendAllText(
                    LogFilePath,
                    logEntry + Environment.NewLine);
            }
            catch (IOException ex)
            {
                throw new IOException(
                    "Unable to write activity log.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException(
                    "Permission denied while writing activity log.", ex);
            }
        }

        // READ ACTIVITY HISTORY
        public string ReadActivityLog()
        {
            try
            {
                if (!File.Exists(LogFilePath))
                {
                    return "No activity history found.";
                }
                else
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

        // VIEW ACTIVITY LOG SCREEN
        public void ViewActivityLogScreen()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== ACTIVITY HISTORY =====");
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine(ReadActivityLog());

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}

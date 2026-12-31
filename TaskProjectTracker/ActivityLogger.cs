using System;
using System.Collections.Generic;
using System.Text;


namespace TaskProjectTracker
{
    public class ActivityLogger
    {
        private readonly string logFilePath = "activity.log";

        public void LogActivity(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }
}


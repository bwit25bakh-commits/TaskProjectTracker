using System;
using System.Collections.Generic;
using System.Text;


namespace TaskProjectTracker
{
    public class UpcomingReportGenerator : ReportGenerator
    {
        public UpcomingReportGenerator(List<Task> tasks)
            : base(tasks)
        {
        }

        public override string GenerateReport()
        {
            var upcomingTasks = tasks
                .Where(t => t.DueDate.Date >= DateTime.Today &&
                            t.DueDate.Date <= DateTime.Today.AddDays(7) &&
                            t.Status != TaskStatus.Done)
                .ToList();

            if (upcomingTasks.Count == 0)
            {
                return "No upcoming tasks found within the next 7 days.";
            }

            string report = "===== UPCOMING TASK REPORT =====\n";

            foreach (Task task in upcomingTasks)
            {
                report += $"ID: {task.Id} | Title: {task.Title} | Due Date: {task.DueDate:dd/MM/yyyy}\n";
            }

            return report;
        }
    }
}


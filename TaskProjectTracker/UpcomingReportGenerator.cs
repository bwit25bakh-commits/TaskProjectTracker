
using System;
using System.Collections.Generic;
using System.Linq;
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
            List<Task> upcomingTasks = tasks
                .Where(t => t.DueDate.Date >= DateTime.Today &&
                            t.DueDate.Date <= DateTime.Today.AddDays(7) &&
                            t.Status != TaskStatus.Done)
                .OrderBy(t => t.DueDate)
                .ToList();

            if (upcomingTasks.Count == 0)
            {
                return "No upcoming tasks found within the next 7 days.";
            }
            else
            {
                StringBuilder report = new StringBuilder();

                report.AppendLine("===== UPCOMING TASK REPORT =====");
                report.AppendLine("Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                report.AppendLine("Period: Today to the next 7 days");
                report.AppendLine();

                foreach (Task task in upcomingTasks)
                {
                    report.AppendLine(
                        $"ID: {task.Id} | Title: {task.Title} | " +
                        $"Due Date: {task.DueDate:dd/MM/yyyy} | " +
                        $"Priority: {task.Priority} | " +
                        $"Assignee: {task.Assignee} | " +
                        $"Status: {task.Status}");
                }

                return report.ToString();
            }
        }
    }
}

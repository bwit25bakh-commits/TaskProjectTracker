using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TaskProjectTracker
{
    public class OverdueReportGenerator : ReportGenerator
    {
        public OverdueReportGenerator(List<Task> tasks)
            : base(tasks)
        {
        }

        public override string GenerateReport()
        {
            List<Task> overdueTasks = tasks
                .Where(t => t.IsOverdue())
                .OrderBy(t => t.DueDate)
                .ToList();

            if (overdueTasks.Count == 0)
            {
                return "No overdue tasks found.";
            }
            else
            {
                StringBuilder report = new StringBuilder();

                report.AppendLine("===== OVERDUE TASK REPORT =====");
                report.AppendLine("Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                report.AppendLine();

                foreach (Task task in overdueTasks)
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

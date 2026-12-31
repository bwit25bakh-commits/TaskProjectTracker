using System;
using System.Collections.Generic;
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
            var overdueTasks = tasks.Where(t => t.IsOverdue()).ToList();

            if (overdueTasks.Count == 0)
            {
                return "No overdue tasks found.";
            }

            string report = "===== OVERDUE TASK REPORT =====\n";

            foreach (Task task in overdueTasks)
            {
                report += $"ID: {task.Id} | Title: {task.Title} | Due Date: {task.DueDate:dd/MM/yyyy}\n";
            }

            return report;
        }
    }
}


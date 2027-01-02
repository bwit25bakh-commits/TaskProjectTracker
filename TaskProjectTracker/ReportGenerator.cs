
using System;
using System.Collections.Generic;

namespace TaskProjectTracker
{
    public abstract class ReportGenerator
    {
        protected readonly List<Task> tasks;

        protected ReportGenerator(List<Task> tasks)
        {
            if (tasks == null)
            {
                throw new ArgumentNullException(nameof(tasks));
            }
            else
            {
                this.tasks = new List<Task>(tasks);
            }
        }

        // Each child class must implement its own report.
        public abstract string GenerateReport();
    }
}

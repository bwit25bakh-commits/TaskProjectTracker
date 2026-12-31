using System;
using System.Collections.Generic;
using System.Text;


namespace TaskProjectTracker
{
    public abstract class ReportGenerator
    {
        protected List<Task> tasks;

        protected ReportGenerator(List<Task> tasks)
        {
            this.tasks = tasks;
        }

        public abstract string GenerateReport();
    }
}


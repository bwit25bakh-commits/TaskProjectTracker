using System;
using System.Collections.Generic;
using System.Text;


namespace TaskProjectTracker
{
    public interface ITaskRepository
    {
        List<Task> LoadTasks();

        void SaveTasks(List<Task> tasks);
    }
}


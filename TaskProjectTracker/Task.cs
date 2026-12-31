using System;
using System.Collections.Generic;
using System.Text;


namespace TaskProjectTracker
{
    public class Task
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }
        public string Assignee { get; set; }
        public TaskStatus Status { get; set; }

        public Task(string id, string title, string description,
                    DateTime dueDate, Priority priority, string assignee)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Assignee = assignee;
            Status = TaskStatus.ToDo;
        }

        public void UpdateStatus(TaskStatus status)
        {
            Status = status;
        }

        public bool IsOverdue()
        {
            return DueDate.Date < DateTime.Today &&
                   Status != TaskStatus.Done;
        }
    }
}

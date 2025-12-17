using System.Reflection;

namespace TaskSystem.Models
{
    using Service;
    public enum TaskItemStatus
    {
        Backlog = 0,
        Doing = 1,
        Done = 2,
        History = 3    
    }
    
    
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }

        public TaskItemStatus TaskItemStatus { get; set; } = TaskItemStatus.Backlog;
        


        public TaskItem(string title, string description, int priority)
        {
            this.Id = Memory.taskItems.Count +1;
            this.Title = title;
            this.Description = description;
            this.Priority = priority;
            TaskItemStatus = TaskItemStatus.Backlog;
        }
    }
}

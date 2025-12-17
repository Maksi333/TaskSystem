using Microsoft.AspNetCore.Mvc;

namespace TaskSystem.Controller
{
    using Models;
    using Service;
    public class TaskItemController
    {
        public TaskItem CreateTaskItem(string title, string description, int priority)
        {
            TaskItem taskItem = new TaskItem(title, description, priority);
            Service.Memory.taskItems.Add(taskItem);
            return taskItem;
        }
    }
}

using TaskSystem.Models;

namespace TaskSystem.Service
{
    using Models;
    public class Memory
    {
        public static List<Employee> Employees { get; set; } = new List<Employee>();
        public static List<TaskItem> taskItems { get; set; } = new List<TaskItem>();
        public static List<TaskItem> taskItemsHistory { get; set; } = new List<TaskItem>();

        static Memory()
        {
            TaskItem task1 = new TaskItem("Øvelse", "Du Skal øve dig", 1);
            taskItems.Add(task1);
            TaskItem task2 = new TaskItem("Wow", "Du Skal øve dig mere", 2);
            taskItems.Add(task2);
            TaskItem task3 = new TaskItem("Maks Øvelse", "Du Skal øve dig Meget mere", 3);
            taskItems.Add(task3);

        }
    }
}

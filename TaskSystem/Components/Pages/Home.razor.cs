using Microsoft.AspNetCore.Components;

using TaskSystem.Models;

namespace TaskSystem.Components.Pages
{
    using Models;
    using Service;
    public partial class Home
    {
        protected bool IsVisible { get; set; } = false;

        protected void NewTaskWindow()
        {
            Memory.taskItems.Add(new TaskItem("Hello", "Test", 3));
            IsVisible = true;
        }

        protected void ClosePopup()
        {
            IsVisible = false;
        }
    }
}

namespace TaskSystem.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }

        public Employee(int employeeID, string employeeName)
        {
            this.EmployeeID = employeeID;
            this.EmployeeName = employeeName;
        }
    }
}

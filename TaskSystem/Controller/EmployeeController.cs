using Microsoft.AspNetCore.Mvc;

namespace TaskSystem.Controller
{
    using Models;
    using Service;
    public class EmployeeController
    {
        public Employee CreateEmployee(int id, string name)
        {
            Employee employee = new Employee(id, name);
            Service.Memory.Employees.Add(employee);
            return employee;
        }
    }
}

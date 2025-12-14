namespace BZKManage.Models
{
    public class EmployeeDisplay : Employee
    {
        public string DepartmentName { get; set; } = string.Empty;
        public string PositionName { get; set; } = string.Empty;
    }
}
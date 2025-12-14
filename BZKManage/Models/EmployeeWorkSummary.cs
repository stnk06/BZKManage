namespace BZKManage.Models
{
    public class EmployeeWorkSummary
    {
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string PositionName { get; set; } = string.Empty;
        public int TotalDaysWorked { get; set; }
        public double TotalHoursWorked { get; set; }
    }
}
using BZKManage.Models;

namespace BZKManage.Models
{
    public class TimeLogDisplay : TimeLog
    {
        public string EmployeeFullName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
    }
}
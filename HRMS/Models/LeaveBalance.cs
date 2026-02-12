using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    public class LeaveBalance
    {
        [Key, ForeignKey("Employee")]
        public string EmployeeId { get; set; }

        public ApplicationUser Employee { get; set; }

        public int SickLeaveBalance { get; set; } = 12;
        public int VacationLeaveBalance { get; set; } = 15;
    }
}

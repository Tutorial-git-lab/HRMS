using Microsoft.AspNetCore.Identity;

namespace HRMS.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; }
        public string Role { get; set; } // "HRManager" or "Employee"
        public string Department { get; set; }
        public string JobTitle { get; set; }
        public decimal Salary { get; set; }
        public string Status { get; set; } // Active / Inactive

    }
}

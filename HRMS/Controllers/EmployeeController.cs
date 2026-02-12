using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Authorize(Roles = "HRManager")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
      

        // List all employees
        public async Task<IActionResult> Index()
        {
            var employees = await _userManager.Users.ToListAsync();
            return View(employees);
        }

        // Add Employee - GET
        public IActionResult Create()
        {
            return View();
        }

        // Add Employee - POST
        [HttpPost]
        public async Task<IActionResult> Create(ApplicationUser model, string password)
        {
            if (ModelState.IsValid)
            {
                model.UserName = model.Email;
                var result = await _userManager.CreateAsync(model, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(model, "Employee");

                    // Initialize Leave Balance
                    var leaveBalance = new LeaveBalance
                    {
                        EmployeeId = model.Id,
                        SickLeaveBalance = 10, // Default 10 days
                        VacationLeaveBalance = 15 // Default 15 days
                    };
                    _context.LeaveBalances.Add(leaveBalance);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        // Edit Employee - GET
        public async Task<IActionResult> Edit(string id)
        {
            var employee = await _userManager.FindByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // Edit Employee - POST
        [HttpPost]
        public async Task<IActionResult> Edit(ApplicationUser model)
        {
            if (ModelState.IsValid)
            {
                var employee = await _userManager.FindByIdAsync(model.Id);
                if (employee == null) return NotFound();

                employee.FullName = model.FullName;
                employee.Department = model.Department;
                employee.JobTitle = model.JobTitle;
                employee.Salary = model.Salary;
                employee.Status = model.Status;

                await _userManager.UpdateAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // Delete Employee
        public async Task<IActionResult> Delete(string id)
        {
            var employee = await _userManager.FindByIdAsync(id);
            if (employee == null) return NotFound();

            await _userManager.DeleteAsync(employee);
            return RedirectToAction(nameof(Index));
        }

    }
}

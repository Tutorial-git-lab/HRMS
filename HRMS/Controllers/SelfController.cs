using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HRMS.Controllers
{
    [Authorize(Roles = "Employee")]

    public class SelfController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SelfController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }


        [HttpPost]
        public async Task<IActionResult> Profile(ApplicationUser model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Employees can edit limited info only
            user.PhoneNumber = model.PhoneNumber;
            user.NormalizedUserName = model.NormalizedUserName;

            await _userManager.UpdateAsync(user);
            ViewBag.Message = "Profile updated successfully!";
            return View(user);
        }


        //public async Task<IActionResult> Attendance()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    if (user == null) return NotFound();

        //    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);
        //    if (employee == null) return NotFound();

        //    var todayAttendance = await _context.Attendances
        //        .FirstOrDefaultAsync(a => a.EmployeeId == employee.Id && a.Date.Date == DateTime.Now.Date);

        //    ViewBag.TodayAttendance = todayAttendance;

        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> ClockIn()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);

        //    var existing = await _context.Attendances
        //        .FirstOrDefaultAsync(a => a.EmployeeId == employee.Id && a.Date.Date == DateTime.Now.Date);

        //    if (existing != null && existing.ClockInTime.HasValue)
        //    {
        //        TempData["Error"] = "You have already clocked in today.";
        //        return RedirectToAction("Attendance");
        //    }

        //    var attendance = new Attendance
        //    {
        //        EmployeeId = employee.Id,
        //        Date = DateTime.Now.Date,
        //        ClockInTime = DateTime.Now
        //    };

        //    _context.Attendances.Add(attendance);
        //    await _context.SaveChangesAsync();

        //    TempData["Success"] = "Clocked in successfully!";
        //    return RedirectToAction("Attendance");
        //}

        //[HttpPost]
        //public async Task<IActionResult> ClockOut()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);

        //    var attendance = await _context.Attendances
        //        .FirstOrDefaultAsync(a => a.EmployeeId == employee.Id && a.Date.Date == DateTime.Now.Date);

        //    if (attendance == null || attendance.ClockOutTime.HasValue)
        //    {
        //        TempData["Error"] = "You have not clocked in today or already clocked out.";
        //        return RedirectToAction("Attendance");
        //    }

        //    attendance.ClockOutTime = DateTime.Now;
        //    attendance.TotalHours = (attendance.ClockOutTime.Value - attendance.ClockInTime.Value).TotalHours;

        //    _context.Update(attendance);
        //    await _context.SaveChangesAsync();

        //    TempData["Success"] = "Clocked out successfully!";
        //    return RedirectToAction("Attendance");
        //}


        //// View Leave Requests
        //public async Task<IActionResult> LeaveRequests()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);

        //    var leaves = await _context.Leaves
        //        .Where(l => l.EmployeeId == employee.Id)
        //        .OrderByDescending(l => l.StartDate)
        //        .ToListAsync();

        //    return View(leaves);
        //}

        // Submit Leave Request (GET)
        public IActionResult SubmitLeave()
        {
            return View();
        }

        // Submit Leave Request (POST)
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> SubmitLeave(Leave model)
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == user.Email);

        //    var balance = await _context.LeaveBalances.FirstOrDefaultAsync(lb => lb.EmployeeId == employee.Id);

        //    // Validation 1: Overlapping leaves
        //    bool overlap = await _context.Leaves.AnyAsync(l =>
        //        l.EmployeeId == employee.Id &&
        //        l.Status != "Rejected" &&
        //        l.StartDate <= model.EndDate &&
        //        l.EndDate >= model.StartDate);

        //    if (overlap)
        //    {
        //        TempData["Error"] = "You already have a leave overlapping these dates.";
        //        return RedirectToAction("LeaveRequests");
        //    }

        //    // Validation 2: Sufficient balance
        //    int requestedDays = (model.EndDate - model.StartDate).Days + 1;
        //    if (model.LeaveType == "Sick" && requestedDays > balance.SickLeaveBalance)
        //    {
        //        TempData["Error"] = "Insufficient Sick leave balance.";
        //        return RedirectToAction("LeaveRequests");
        //    }
        //    if (model.LeaveType == "Vacation" && requestedDays > balance.VacationLeaveBalance)
        //    {
        //        TempData["Error"] = "Insufficient Vacation leave balance.";
        //        return RedirectToAction("LeaveRequests");
        //    }

        //    model.EmployeeId = employee.Id;
        //    model.Status = "Pending";
        //    _context.Leaves.Add(model);
        //    await _context.SaveChangesAsync();

        //    TempData["Success"] = "Leave request submitted successfully!";
        //    return RedirectToAction("LeaveRequests");
        //}



    }
}

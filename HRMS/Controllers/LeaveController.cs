using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Authorize(Roles = "HRManager")]
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LeaveController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Employee - View Leave Requests
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var leaves = await _context.Leaves
                .Where(l => l.EmployeeId == user.Id)
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();

            var leaveBalance = await _context.LeaveBalances
                .FirstOrDefaultAsync(lb => lb.EmployeeId == user.Id);

            ViewBag.LeaveBalance = leaveBalance;
            return View(leaves);
        }

        // Employee - Submit Leave Request
        [Authorize(Roles = "Employee")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create(Leave model)
        {
            var user = await _userManager.GetUserAsync(User);
            model.EmployeeId = user.Id;
            model.Status = "Pending";

            // Validation: overlapping leave
            var overlap = await _context.Leaves
                .Where(l => l.EmployeeId == user.Id && l.Status != "Rejected")
                .AnyAsync(l => l.StartDate <= model.EndDate && model.StartDate <= l.EndDate);

            if (overlap)
            {
                ModelState.AddModelError("", "Leave dates overlap with an existing leave request.");
                return View(model);
            }

            // Validation: sufficient balance
            var leaveBalance = await _context.LeaveBalances.FirstOrDefaultAsync(lb => lb.EmployeeId == user.Id);
            if (model.LeaveType == "Sick" && leaveBalance.SickLeaveBalance < (model.EndDate - model.StartDate).TotalDays + 1)
            {
                ModelState.AddModelError("", "Insufficient sick leave balance.");
                return View(model);
            }
            if (model.LeaveType == "Vacation" && leaveBalance.VacationLeaveBalance < (model.EndDate - model.StartDate).TotalDays + 1)
            {
                ModelState.AddModelError("", "Insufficient vacation leave balance.");
                return View(model);
            }

            _context.Leaves.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Leave request submitted!";
            return RedirectToAction(nameof(Index));
        }

        // HRManager - View All Leave Requests
        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> Manage()
        {
            var leaves = await _context.Leaves.Include(l => l.Employee).ToListAsync();
            return View(leaves);
        }

        // HRManager - Approve/Reject Leave
        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> Approve(int id)
        {
            var leave = await _context.Leaves.Include(l => l.Employee).FirstOrDefaultAsync(l => l.Id == id);
            if (leave == null) return NotFound();

            leave.Status = "Approved";

            // Update leave balance
            var balance = await _context.LeaveBalances.FirstOrDefaultAsync(lb => lb.EmployeeId == leave.EmployeeId);
            int days = (int)((leave.EndDate - leave.StartDate).TotalDays + 1);

            if (leave.LeaveType == "Sick") balance.SickLeaveBalance -= days;
            else if (leave.LeaveType == "Vacation") balance.VacationLeaveBalance -= days;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }

        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> Reject(int id)
        {
            var leave = await _context.Leaves.FirstOrDefaultAsync(l => l.Id == id);
            if (leave == null) return NotFound();

            leave.Status = "Rejected";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }

    }
}

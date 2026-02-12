using ClosedXML.Excel;
using HRMS.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Authorize(Roles = "HRManager")]


    public class AttendanceController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttendanceController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Employee Clock In / Clock Out page
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var today = DateTime.Today;
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == user.Id && a.Date == today);

            return View(attendance);
        }

        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> ClockIn()
        {
            var user = await _userManager.GetUserAsync(User);
            var today = DateTime.Today;

            // Prevent double clock-in
            var existing = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == user.Id && a.Date == today);

            if (existing != null && existing.ClockInTime != null)
            {
                TempData["Error"] = "You have already clocked in today.";
                return RedirectToAction("Index");
            }

            if (existing == null)
            {
                existing = new Attendance
                {
                    EmployeeId = user.Id,
                    Date = today,
                    ClockInTime = DateTime.Now
                };
                _context.Attendances.Add(existing);
            }
            else
            {
                existing.ClockInTime = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Clocked In Successfully!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> ClockOut()
        {
            var user = await _userManager.GetUserAsync(User);
            var today = DateTime.Today;

            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == user.Id && a.Date == today);

            if (attendance == null || attendance.ClockInTime == null)
            {
                TempData["Error"] = "You must clock in before clocking out.";
                return RedirectToAction("Index");
            }

            if (attendance.ClockOutTime != null)
            {
                TempData["Error"] = "You have already clocked out today.";
                return RedirectToAction("Index");
            }

            attendance.ClockOutTime = DateTime.Now;
            attendance.TotalHours = (attendance.ClockOutTime.Value - attendance.ClockInTime.Value).TotalHours;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Clocked Out Successfully!";
            return RedirectToAction("Index");
        }

        // HR Manager - View Attendance History
        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> History()
        {
            var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();
            return View(records);
        }

        // Export Attendance to Excel
        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> ExportExcel()
        {
            var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Attendance");
            worksheet.Cell(1, 1).Value = "Employee";
            worksheet.Cell(1, 2).Value = "Date";
            worksheet.Cell(1, 3).Value = "Clock In";
            worksheet.Cell(1, 4).Value = "Clock Out";
            worksheet.Cell(1, 5).Value = "Total Hours";

            int row = 2;
            foreach (var a in records)
            {
                worksheet.Cell(row, 1).Value = a.Employee.FullName;
                worksheet.Cell(row, 2).Value = a.Date.ToShortDateString();
                worksheet.Cell(row, 3).Value = a.ClockInTime?.ToString("HH:mm") ?? "";
                worksheet.Cell(row, 4).Value = a.ClockOutTime?.ToString("HH:mm") ?? "";
                worksheet.Cell(row, 5).Value = a.TotalHours;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Attendance.xlsx");
        }

        // Export Attendance to PDF
        // Export Attendance to PDF
        [Authorize(Roles = "HRManager")]
        public async Task<IActionResult> ExportPdf()
        {
            var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            doc.Add(new iText.Layout.Element.Paragraph().Add(new iText.Layout.Element.Text("Attendance Report")));

            var table = new iText.Layout.Element.Table(5);
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Employee")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Date")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Clock In")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Clock Out")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Total Hours")));

            foreach (var a in records)
            {
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(a.Employee.FullName ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(a.Date.ToShortDateString())));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(a.ClockInTime?.ToString("HH:mm") ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(a.ClockOutTime?.ToString("HH:mm") ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(a.TotalHours.ToString("F2"))));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Attendance.pdf");
        }


    }
}

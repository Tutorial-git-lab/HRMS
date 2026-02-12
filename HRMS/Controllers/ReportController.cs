using ClosedXML.Excel;
using HRMS.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Controllers
{
    [Authorize(Roles = "HRManager")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }


        // --------------------------
        // 1️⃣ Attendance Report
        // --------------------------
        public async Task<IActionResult> Attendance()
        {
            var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();
            return View(records);
        }

        public async Task<IActionResult> AttendanceExcel()
        {
            var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Attendance Report");

            ws.Cell(1, 1).Value = "Employee";
            ws.Cell(1, 2).Value = "Date";
            ws.Cell(1, 3).Value = "Clock In";
            ws.Cell(1, 4).Value = "Clock Out";
            ws.Cell(1, 5).Value = "Total Hours";

            int row = 2;
            foreach (var a in records)
            {
                ws.Cell(row, 1).Value = a.Employee.FullName;
                ws.Cell(row, 2).Value = a.Date.ToShortDateString();
                ws.Cell(row, 3).Value = a.ClockInTime?.ToString("HH:mm") ?? "";
                ws.Cell(row, 4).Value = a.ClockOutTime?.ToString("HH:mm") ?? "";
                ws.Cell(row, 5).Value = a.TotalHours;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Attendance.xlsx");
        }

        //public async Task<IActionResult> AttendancePdf()
        //{
        //    var records = await _context.Attendances.Include(a => a.Employee).ToListAsync();
        //    using var ms = new MemoryStream();
        //    var writer = new PdfWriter(ms);
        //    var pdf = new PdfDocument(writer);
        //    var doc = new Document(pdf);

        //    doc.Add(new Paragraph("Attendance Report").SetBold().SetFontSize(16));

        //    foreach (var a in records)
        //    {
        //        doc.Add(new Paragraph($"{a.Employee.FullName} | {a.Date.ToShortDateString()} | In: {a.ClockInTime?.ToString("HH:mm")} | Out: {a.ClockOutTime?.ToString("HH:mm")} | Total: {a.TotalHours:F2} hrs"));
        //    }

        //    doc.Close();
        //    return File(ms.ToArray(), "application/pdf", "Attendance.pdf");
        //}

        // --------------------------
        // 2️⃣ Leave Usage Report
        // --------------------------
        public async Task<IActionResult> Leave()
        {
            var leaves = await _context.Leaves.Include(l => l.Employee).ToListAsync();
            return View(leaves);
        }

        public async Task<IActionResult> LeaveExcel()
        {
            var leaves = await _context.Leaves.Include(l => l.Employee).ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Leave Report");

            ws.Cell(1, 1).Value = "Employee";
            ws.Cell(1, 2).Value = "Leave Type";
            ws.Cell(1, 3).Value = "Start Date";
            ws.Cell(1, 4).Value = "End Date";
            ws.Cell(1, 5).Value = "Status";

            int row = 2;
            foreach (var l in leaves)
            {
                ws.Cell(row, 1).Value = l.Employee.FullName;
                ws.Cell(row, 2).Value = l.LeaveType;
                ws.Cell(row, 3).Value = l.StartDate.ToShortDateString();
                ws.Cell(row, 4).Value = l.EndDate.ToShortDateString();
                ws.Cell(row, 5).Value = l.Status;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "LeaveReport.xlsx");
        }

        public async Task<IActionResult> LeavePdf()
        {
            var leaves = await _context.Leaves.Include(l => l.Employee).ToListAsync();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            doc.Add(new iText.Layout.Element.Paragraph().Add(new iText.Layout.Element.Text("Leave Usage Report")));

            var table = new iText.Layout.Element.Table(5);
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Employee")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Leave Type")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Start Date")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("End Date")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Status")));

            foreach (var l in leaves)
            {
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(l.Employee.FullName ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(l.LeaveType ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(l.StartDate.ToShortDateString())));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(l.EndDate.ToShortDateString())));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(l.Status ?? "")));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "LeaveReport.pdf");
        }

        // --------------------------
        // 3️⃣ Employee Overview
        // --------------------------
        public async Task<IActionResult> Employees()
        {
            var employees = await _context.Employees.ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> EmployeesExcel()
        {
            var employees = await _context.Employees.ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Employee Overview");

            ws.Cell(1, 1).Value = "Full Name";
            ws.Cell(1, 2).Value = "Email";
            ws.Cell(1, 3).Value = "Department";
            ws.Cell(1, 4).Value = "Job Title";
            ws.Cell(1, 5).Value = "Status";

            int row = 2;
            foreach (var e in employees)
            {
                ws.Cell(row, 1).Value = e.FullName;
                ws.Cell(row, 2).Value = e.Email;
                ws.Cell(row, 3).Value = e.Department;
                ws.Cell(row, 4).Value = e.JobTitle;
                ws.Cell(row, 5).Value = e.Status;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Employees.xlsx");
        }

        public async Task<IActionResult> EmployeesPdf()
        {
            var employees = await _context.Employees.ToListAsync();
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            doc.Add(new iText.Layout.Element.Paragraph().Add(new iText.Layout.Element.Text("Employee Overview")));
            
            var table = new iText.Layout.Element.Table(5);
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Full Name")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Email")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Department")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Job Title")));
            table.AddHeaderCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph("Status")));

            foreach (var e in employees)
            {
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(e.FullName ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(e.Email ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(e.Department ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(e.JobTitle ?? "")));
                table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(e.Status ?? "")));
            }

            doc.Add(table);
            doc.Close();
            return File(ms.ToArray(), "application/pdf", "Employees.pdf");
        }


    }
}

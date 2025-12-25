using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Linq;

namespace Excell_On_Services.Controllers
{
    public class ReportsController : Controller
    {
        private readonly SqlContext _context;

        public ReportsController(SqlContext context)
        {
            _context = context;
        }

        // Daily Payments
        public IActionResult Daily()
        {
            var today = DateTime.Today;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.CreatedAt.Date == today)
                .ToList();

            return View(payments);
        }

        // Weekly Payments
        public IActionResult Weekly()
        {
            var startOfWeek = DateTime.Today.AddDays(-7);

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.CreatedAt.Date >= startOfWeek)
                .ToList();

            return View(payments);
        }

        // Monthly Payments
        public IActionResult Monthly()
        {
            var month = DateTime.Today.Month;
            var year = DateTime.Today.Year;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.CreatedAt.Month == month && p.CreatedAt.Year == year)
                .ToList();

            return View(payments);
        }

        // Yearly Payments
        public IActionResult Yearly()
        {
            var year = DateTime.Today.Year;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.CreatedAt.Year == year)
                .ToList();

            return View(payments);
        }

        // Client Summary
        public IActionResult ClientWise()
        {
            var clientServices = _context.ClientServices
                .Include(cs => cs.Client)
                .Include(cs => cs.Service)
                .ToList();

            return View(clientServices);
        }

        // Employee Summary
        public IActionResult EmployeeWise()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.User)
                .Include(e => e.Service)
                .Include(e => e.EmployeeAssignments)
                    .ThenInclude(a => a.Client)
                .Include(e => e.EmployeeAssignments)
                    .ThenInclude(a => a.ClientService)
                        .ThenInclude(cs => cs.Service)
                .ToList();

            return View(employees);
        }

        // Daily Logs
        public IActionResult DailyCallLogs()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var data = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.CallDateTime.Date == today)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Daily Call Logs";
            ViewBag.ReportPeriod = today.ToString("dddd, dd MMMM yyyy");

            return View(data);
        }

        // Weekly Logs
        public IActionResult WeeklyCallLogs()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);

            var data = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.CallDateTime.Date >= weekStart &&
                            c.CallDateTime.Date <= today)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Weekly Call Logs";
            ViewBag.ReportPeriod = $"{weekStart:dd MMM yyyy} - {today:dd MMM yyyy}";

            return View(data);
        }

        // Monthly Logs
        public IActionResult MonthlyCallLogs()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var data = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.CallDateTime.Month == today.Month &&
                            c.CallDateTime.Year == today.Year)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Monthly Call Logs";
            ViewBag.ReportPeriod = today.ToString("MMMM yyyy");

            return View(data);
        }

        // Yearly Logs
        public IActionResult YearlyCallLogs()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Main");

            var year = DateTime.Today.Year;

            var data = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.CallDateTime.Year == year)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Yearly Call Logs";
            ViewBag.ReportPeriod = year.ToString();

            return View(data);
        }

        // Payment PDF
        public IActionResult ExportPDF()
        {
            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .ToList();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 10f, 10f, 20f, 20f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                Paragraph title = new Paragraph("Payments Report")
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                doc.Add(title);

                PdfPTable table = new PdfPTable(8);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2f, 2f, 1f, 1f, 1f, 1f, 1f, 2f });

                string[] headers = { "Client Name", "Service Name", "Employees Used", "Total Days", "Rate Per Day", "Total Amount", "Status", "Created At" };
                foreach (var header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                foreach (var item in payments)
                {
                    table.AddCell(item.Client.ClientName);
                    table.AddCell(item.ClientService.Service.ServiceName);
                    table.AddCell(item.EmployeesUsed.ToString());
                    table.AddCell(item.TotalDays.ToString());
                    table.AddCell(item.RatePerDay.ToString("C"));
                    table.AddCell(item.TotalAmount.ToString("C"));
                    table.AddCell(item.Status);
                    table.AddCell(item.CreatedAt.ToString("yyyy-MM-dd"));
                }

                doc.Add(table);
                doc.Close();

                return File(ms.ToArray(), "application/pdf", "Payments_Report.pdf");
            }
        }

        // Logs PDF
        public IActionResult ExportCallLogsPDF()
        {
            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 10f, 10f, 20f, 20f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();


                Paragraph title = new Paragraph("Call Logs Report")
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                doc.Add(title);


                PdfPTable table = new PdfPTable(9);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2f, 2f, 2f, 1f, 2f, 1f, 1f, 1f, 2f });

                string[] headers = { "Customer Name", "Phone", "Issue", "Service Type", "Employee", "Call Date", "Duration (min)", "Status", "Client" };
                foreach (var header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                foreach (var log in callLogs)
                {
                    table.AddCell(log.CustomerName);
                    table.AddCell(log.CustomerPhone);
                    table.AddCell(log.IssueDescription);
                    table.AddCell(log.ServiceType);
                    table.AddCell(log.Employee?.User?.UserName ?? "N/A");
                    table.AddCell(log.CallDateTime.ToString("yyyy-MM-dd HH:mm"));
                    table.AddCell(log.CallDuration.ToString());
                    table.AddCell(log.Status);
                    table.AddCell(log.Client?.ClientName ?? "N/A");
                }

                doc.Add(table);
                doc.Close();

                return File(ms.ToArray(), "application/pdf", "CallLogs_Report.pdf");
            }
        }

        // Client Daily
        public IActionResult DailyPayments()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.ClientId == clientId.Value && p.CreatedAt.Date == today)
                .ToList();

            return View(payments);
        }

        // Client Weekly
        public IActionResult WeeklyPayments()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var startOfWeek = DateTime.Today.AddDays(-7);

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.ClientId == clientId.Value && p.CreatedAt.Date >= startOfWeek)
                .ToList();

            return View(payments);
        }

        // Client Monthly
        public IActionResult MonthlyPayments()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.ClientId == clientId.Value && p.CreatedAt.Month == today.Month && p.CreatedAt.Year == today.Year)
                .ToList();

            return View(payments);
        }

        // Client Yearly
        public IActionResult YearlyPayments()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var year = DateTime.Today.Year;

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.ClientId == clientId.Value && p.CreatedAt.Year == year)
                .ToList();

            return View(payments);
        }

        // Client Daily Log
        public IActionResult DailyClientCallLogs()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId.Value && c.CallDateTime.Date == today)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Daily Call Logs";
            ViewBag.ReportPeriod = today.ToString("dddd, dd MMMM yyyy");

            return View(callLogs);
        }

        // Client Weekly Log
        public IActionResult WeeklyClientCallLogs()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);

            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId.Value && c.CallDateTime.Date >= weekStart && c.CallDateTime.Date <= today)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Weekly Call Logs";
            ViewBag.ReportPeriod = $"{weekStart:dd MMM yyyy} - {today:dd MMM yyyy}";

            return View(callLogs);
        }

        // Client Monthly Log
        public IActionResult MonthlyClientCallLogs()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var today = DateTime.Today;

            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId.Value && c.CallDateTime.Month == today.Month && c.CallDateTime.Year == today.Year)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Monthly Call Logs";
            ViewBag.ReportPeriod = today.ToString("MMMM yyyy");

            return View(callLogs);
        }

        // Client Yearly Log
        public IActionResult YearlyClientCallLogs()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var year = DateTime.Today.Year;

            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId.Value && c.CallDateTime.Year == year)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            ViewBag.ReportTitle = "Yearly Call Logs";
            ViewBag.ReportPeriod = year.ToString();

            return View(callLogs);
        }

        // Client PDF
        public IActionResult ExportPaymentsPDF()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(p => p.ClientId == clientId.Value)
                .ToList();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 10f, 10f, 20f, 20f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                Paragraph title = new Paragraph("Payments Report")
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                doc.Add(title);

                PdfPTable table = new PdfPTable(8);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2f, 2f, 1f, 1f, 1f, 1f, 1f, 2f });

                string[] headers = { "Client Name", "Service Name", "Employees Used", "Total Days", "Rate Per Day", "Total Amount", "Status", "Created At" };
                foreach (var header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                foreach (var item in payments)
                {
                    table.AddCell(item.Client.ClientName);
                    table.AddCell(item.ClientService.Service.ServiceName);
                    table.AddCell(item.EmployeesUsed.ToString());
                    table.AddCell(item.TotalDays.ToString());
                    table.AddCell(item.RatePerDay.ToString("C"));
                    table.AddCell(item.TotalAmount.ToString("C"));
                    table.AddCell(item.Status);
                    table.AddCell(item.CreatedAt.ToString("yyyy-MM-dd"));
                }

                doc.Add(table);
                doc.Close();

                return File(ms.ToArray(), "application/pdf", "Payments_Report.pdf");
            }
        }

        // Client Log PDF
        public IActionResult ExportClientCallLogsPDF()
        {
            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            var callLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId.Value)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 10f, 10f, 20f, 20f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                Paragraph title = new Paragraph("Call Logs Report")
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                doc.Add(title);

                PdfPTable table = new PdfPTable(9);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2f, 2f, 2f, 1f, 2f, 1f, 1f, 1f, 2f });

                string[] headers = { "Customer Name", "Phone", "Issue", "Service Type", "Employee", "Call Date", "Duration (min)", "Status", "Client" };
                foreach (var header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                foreach (var log in callLogs)
                {
                    table.AddCell(log.CustomerName);
                    table.AddCell(log.CustomerPhone);
                    table.AddCell(log.IssueDescription);
                    table.AddCell(log.ServiceType);
                    table.AddCell(log.Employee?.User?.UserName ?? "N/A");
                    table.AddCell(log.CallDateTime.ToString("yyyy-MM-dd HH:mm"));
                    table.AddCell(log.CallDuration.ToString());
                    table.AddCell(log.Status);
                    table.AddCell(log.Client?.ClientName ?? "N/A");
                }

                doc.Add(table);
                doc.Close();

                return File(ms.ToArray(), "application/pdf", "CallLogs_Report.pdf");
            }
        }
    }
}
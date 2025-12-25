using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Excell_On_Services.Controllers
{
    public class PaymentController : Controller
    {
        private readonly SqlContext _context;
        IWebHostEnvironment env;

        public PaymentController(SqlContext context, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
        }

    
        private void GetNotifications()
        {
            string userRole = HttpContext.Session.GetString("UserRole") ?? "Guest";
            int? currentClientId = HttpContext.Session.GetInt32("ClientId");

           
            var query = _context.Notifications.Where(n => !n.IsRead);

            if (userRole == "Admin")
            {
             
                query = query.Where(n => n.TargetRole == "Admin");
            }
            else if (userRole == "Client")
            {
              
                query = query.Where(n => n.TargetRole == "Client" && n.TargetUserId == currentClientId);
            }
            else
            {
              
                query = query.Where(n => false);
            }

        
            var list = query.OrderByDescending(n => n.CreatedAt).Take(5).ToList();
            ViewBag.NotificationList = list;
            ViewBag.NotificationCount = list.Count;
        }

        // Add Payment View
        public IActionResult AddPayment()
        {
            GetNotifications();
            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName");

            // Populate Dropdown with "ClientName - ServiceName" format
            var clientServices = _context.ClientServices
                .Include(cs => cs.Client)
                .Include(cs => cs.Service)
                .Select(cs => new
                {
                    cs.ClientServiceId,
                    DisplayText = cs.Client.ClientName + " - " + cs.Service.ServiceName
                }).ToList();

            ViewBag.ClientServiceId = new SelectList(clientServices, "ClientServiceId", "DisplayText");

            return View();
        }

        // POST: Process New Payment
        [HttpPost]
        public IActionResult AddPayment(Payment payment)
        {
            if (payment.ClientServiceId == 0)
            {
                TempData["Error"] = "Please select a valid client service.";
                return RedirectToAction("AddPayment");
            }

            var cs = _context.ClientServices
                .Include(x => x.Service)
                .Include(x => x.Client)
                .FirstOrDefault(x => x.ClientServiceId == payment.ClientServiceId);

            if (cs == null)
            {
                TempData["Error"] = "Selected client service does not exist.";
                return RedirectToAction("AddPayment");
            }

           
            payment.ClientId = cs.ClientId;
            payment.EmployeesUsed = Math.Max(cs.EmployeesRequired, 1);
            payment.TotalDays = (cs.StartDate != null && cs.EndDate != null)
                                ? Math.Max((cs.EndDate - cs.StartDate).Days, 1)
                                : 1;

         
            var serviceName = cs.Service.ServiceName
                .ToLower()
                .Replace("-", "")
                .Replace(" ", "");

            decimal rate = 0;
            if (serviceName.Contains("inbound"))
                rate = 4500;
            else if (serviceName.Contains("outbound"))
                rate = 6000;
            else if (serviceName.Contains("telemarketing"))
                rate = 5500;

            payment.RatePerDay = rate;
            payment.TotalAmount = payment.EmployeesUsed * payment.TotalDays * rate;

            payment.Status = "Pending";
            payment.CreatedAt = DateTime.Now;

            _context.Payments.Add(payment);

            // Notify Admin
            _context.Notifications.Add(new Notification
            {
                Title = "New Payment Entry",
                Message = $"Bill created for {cs.Client.ClientName} of ${payment.TotalAmount}",
                TargetRole = "Admin",
                IconClass = "text-warning",
                CreatedAt = DateTime.Now
            });

            // Notify Client (Invoice Generated)
            _context.Notifications.Add(new Notification
            {
                Title = "Invoice Generated",
                Message = $"New bill of ${payment.TotalAmount} is pending for payment.",
                TargetRole = "Client",
                TargetUserId = cs.ClientId,
                IconClass = "text-info",
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();

            TempData["Success"] = "Payment added and Client notified!";
            return RedirectToAction("ShowPayments");
        }

        // View All Payments
        public IActionResult ShowPayments()
        {
            GetNotifications();
            var payments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .ToList();

            return View(payments);
        }

        // GET: Edit Payment
        public IActionResult EditPayment(int id)
        {
            GetNotifications();
            var payment = _context.Payments.Find(id);
            if (payment == null)
                return RedirectToAction("ShowPayments");

            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", payment.ClientId);

            var clientServices = _context.ClientServices
                .Include(cs => cs.Client)
                .Include(cs => cs.Service)
                .Select(cs => new
                {
                    cs.ClientServiceId,
                    DisplayText = cs.Client.ClientName + " - " + cs.Service.ServiceName
                }).ToList();

            ViewBag.ClientServiceId = new SelectList(clientServices, "ClientServiceId", "DisplayText", payment.ClientServiceId);

            return View(payment);
        }

        // POST: Update Payment
        [HttpPost]
        public IActionResult EditPayment(Payment payment)
        {
            var existing = _context.Payments.Find(payment.PaymentId);
            if (existing == null)
                return RedirectToAction("ShowPayments");

            var cs = _context.ClientServices
                .Include(x => x.Service)
                .Include(x => x.Client)
                .FirstOrDefault(x => x.ClientServiceId == payment.ClientServiceId);

            if (cs == null)
            {
                TempData["Error"] = "Selected client service does not exist.";
                return RedirectToAction("EditPayment", new { id = payment.PaymentId });
            }

           
            string oldStatus = existing.Status;

         
            existing.ClientServiceId = payment.ClientServiceId;
            existing.ClientId = cs.ClientId;
            existing.EmployeesUsed = Math.Max(cs.EmployeesRequired, 1);
            existing.TotalDays = Math.Max((cs.EndDate - cs.StartDate).Days, 1);

            var serviceName = cs.Service.ServiceName
                .ToLower()
                .Replace("-", "")
                .Replace(" ", "");

            decimal rate = 0;
            if (serviceName.Contains("inbound"))
                rate = 4500;
            else if (serviceName.Contains("outbound"))
                rate = 6000;
            else if (serviceName.Contains("telemarketing"))
                rate = 5500;

            existing.RatePerDay = rate;
            existing.TotalAmount = existing.EmployeesUsed * existing.TotalDays * rate;

            existing.Status = payment.Status;
            existing.CreatedAt = payment.CreatedAt;

          
            if (payment.Status == "Paid" && oldStatus != "Paid")
            {
            
                _context.Notifications.Add(new Notification
                {
                    Title = "Payment Confirmed",
                    Message = $"Payment for {cs.Client.ClientName} is PAID.",
                    TargetRole = "Admin",
                    IconClass = "text-success",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });

                // Notify Client: Payment Received
                _context.Notifications.Add(new Notification
                {
                    Title = "Payment Received",
                    TargetUserId = cs.ClientId,
                    TargetRole = "Client",
                    Message = $"Your payment of {existing.TotalAmount} was successful.",
                    IconClass = "text-success",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
            }

            _context.SaveChanges();

            return RedirectToAction("ShowPayments");
        }

        // Delete Payment
        public IActionResult DeletePayment(int id)
        {
            var payment = _context.Payments.Find(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowPayments");
        }


        public IActionResult GetClientServiceDetails(int id)
        {
            var cs = _context.ClientServices
                .Include(x => x.Service)
                .Include(x => x.Client)
                .FirstOrDefault(x => x.ClientServiceId == id);

            if (cs == null)
                return Json(null);

            decimal rate = 0;
            var serviceName = cs.Service.ServiceName.ToLower().Replace("-", "").Replace(" ", "");
            if (serviceName.Contains("inbound"))
                rate = 4500;
            else if (serviceName.Contains("outbound"))
                rate = 6000;
            else if (serviceName.Contains("telemarketing"))
                rate = 5500;

            int totalDays = 1;
            if (cs.StartDate != null && cs.EndDate != null)
            {
                totalDays = Math.Max((cs.EndDate - cs.StartDate).Days, 1);
            }

            return Json(new
            {
                employeesUsed = cs.EmployeesRequired,
                totalDays = totalDays,
                ratePerDay = rate,
                totalAmount = cs.EmployeesRequired * totalDays * rate
            });
        }


        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            string userRole = HttpContext.Session.GetString("UserRole");
            int? currentClientId = HttpContext.Session.GetInt32("ClientId");

            var notification = _context.Notifications.FirstOrDefault(n => n.NotificationId == id);

            if (notification != null)
            {
                bool canMarkRead = false;

         
                if (userRole == "Admin" && notification.TargetRole == "Admin")
                {
                    canMarkRead = true;
                }
         
                else if (userRole == "Client" && notification.TargetRole == "Client" && notification.TargetUserId == currentClientId)
                {
                    canMarkRead = true;
                }

                if (canMarkRead)
                {
                    notification.IsRead = true;
                    _context.SaveChanges();
                    return Json(new { success = true });
                }
            }

            return Json(new { success = false, message = "Unauthorized or Not Found" });
        }

        // Data for Charts/Graphs (Today, Weekly, Monthly, Yearly)
        [HttpGet]
        public IActionResult GetChartData(string period)
        {
            var query = _context.Payments.Where(p => p.Status == "Paid");

            List<string> labels = new List<string>();
            List<decimal> data = new List<decimal>();
            decimal totalRevenue = 0;

            var now = DateTime.Now;

            switch (period)
            {
                case "today":

                    var pakDate = DateTime.UtcNow.AddHours(5).Date;

                    var rawData = query
                        .Where(p => p.CreatedAt >= DateTime.UtcNow.AddDays(-2))
                        .ToList();

                
                    var todayRecords = rawData
                        .Where(p => p.CreatedAt.Date == pakDate)
                        .ToList();

                    totalRevenue = todayRecords.Sum(x => x.TotalAmount);

                    for (int i = 0; i <= 23; i++)
                    {
                        string timeLabel = "";

                        if (i == 0) timeLabel = "12 AM";
                        else if (i < 12) timeLabel = i + " AM";
                        else if (i == 12) timeLabel = "12 PM";
                        else timeLabel = (i - 12) + " PM";

                        labels.Add(timeLabel);

                  
                        var sum = todayRecords
                            .Where(p => p.CreatedAt.Hour == i)
                            .Sum(p => p.TotalAmount);

                        data.Add(sum);
                    }
                    break;

                case "weekly":
            
                    for (int i = 6; i >= 0; i--)
                    {
                        var date = now.AddDays(-i).Date;
                        labels.Add(date.ToString("ddd"));

                        var sum = query.Where(p => p.CreatedAt.Date == date).Sum(p => p.TotalAmount);
                        data.Add(sum);
                    }
                    totalRevenue = data.Sum();
                    break;

                case "monthly":
           
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);

                    var monthData = query.Where(p => p.CreatedAt.Month == now.Month && p.CreatedAt.Year == now.Year).ToList();

                    labels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4", "Week 5" };

                    data.Add(monthData.Where(p => p.CreatedAt.Day <= 7).Sum(x => x.TotalAmount)); // Week 1
                    data.Add(monthData.Where(p => p.CreatedAt.Day > 7 && p.CreatedAt.Day <= 14).Sum(x => x.TotalAmount)); // Week 2
                    data.Add(monthData.Where(p => p.CreatedAt.Day > 14 && p.CreatedAt.Day <= 21).Sum(x => x.TotalAmount)); // Week 3
                    data.Add(monthData.Where(p => p.CreatedAt.Day > 21 && p.CreatedAt.Day <= 28).Sum(x => x.TotalAmount)); // Week 4
                    data.Add(monthData.Where(p => p.CreatedAt.Day > 28).Sum(x => x.TotalAmount)); // Remaining

                    totalRevenue = monthData.Sum(x => x.TotalAmount);
                    break;

                case "yearly":
           
                    for (int i = 1; i <= 12; i++)
                    {
                        var monthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(i);
                        labels.Add(monthName);

                        var sum = query.Where(p => p.CreatedAt.Year == now.Year && p.CreatedAt.Month == i).Sum(p => p.TotalAmount);
                        data.Add(sum);
                    }
                    totalRevenue = data.Sum();
                    break;
            }

            return Json(new { labels, data, totalRevenue });
        }
    }
}
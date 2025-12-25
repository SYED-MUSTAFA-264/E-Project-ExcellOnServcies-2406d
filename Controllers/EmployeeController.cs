using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Excell_On_Services.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly SqlContext _context;
        IWebHostEnvironment env;

        // Constructor
        public EmployeeController(SqlContext context, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
        }

        // Employee Dashboard / Index
        public IActionResult Index()
        {

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToAction("Login", "Main");
            }
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";


            int? empId = HttpContext.Session.GetInt32("EmployeeId");
            if (!empId.HasValue)
            {
                return RedirectToAction("Login", "Main");
            }
            int employeeId = empId.Value;

            // Dashboard Stats
            ViewBag.TotalAssigned = _context.EmployeeAssignments
                .Count(a => a.EmployeeId == employeeId && a.Status == "Assigned");

            ViewBag.TotalCompleted = _context.EmployeeAssignments
                .Count(a => a.EmployeeId == employeeId && a.Status == "Completed");

            ViewBag.TotalCallLogs = _context.CallLogs
                .Count(c => c.EmployeeId == employeeId);



            // Recent Visitors
            ViewBag.AllVisitors = _context.ClientServices
                                    .Include(x => x.Client)
                                    .Include(x => x.Service)
                                    .OrderByDescending(x => x.ClientServiceId)
                                    .Take(6)
                                    .ToList();



            // Recent Assignments
            var assignments = _context.EmployeeAssignments
                .Include(ea => ea.Employee)
                    .ThenInclude(e => e.User)
                .Include(ea => ea.Client)
                .Include(ea => ea.ClientService)
                    .ThenInclude(cs => cs.Service)
                .Where(ea => ea.EmployeeId == employeeId)
                .OrderByDescending(ea => ea.AssignedAt)
                .ToList();


            return View(assignments);
        }

        // Add Assignment View
        public IActionResult AddEmployeeAssignments()
        {

            ViewBag.EmployeeId = new SelectList(
                _context.Employees
                    .Include(e => e.User)
                    .Select(e => new
                    {
                        EmployeeId = e.EmployeeId,
                        EmployeeName = e.User != null ? e.User.UserName : "No Name"
                    })
                    .ToList(),
                "EmployeeId",
                "EmployeeName"
            );


            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName");


            ViewBag.ClientServiceId = new SelectList(
                _context.ClientServices
                    .Include(cs => cs.Service)
                    .Select(cs => new
                    {
                        ClientServiceId = cs.ClientServiceId,
                        ServiceName = cs.Service != null ? cs.Service.ServiceName : "No Service"
                    })
                    .ToList(),
                "ClientServiceId",
                "ServiceName"
            );

            return View();
        }

        // Edit Assignment View
        public IActionResult EditEmployeeAssignments(int id)
        {
            var emp = _context.EmployeeAssignments.Find(id);


            ViewBag.EmployeeId = new SelectList(
                _context.Employees
                    .Include(e => e.User)
                    .Select(e => new { EmployeeId = e.EmployeeId, EmployeeName = e.User != null ? e.User.UserName : "No Name" })
                    .ToList(),
                "EmployeeId",
                "EmployeeName",
                emp.EmployeeId
            );


            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", emp.ClientId);


            ViewBag.ClientServiceId = new SelectList(
                _context.ClientServices
                    .Include(cs => cs.Service)
                    .Select(cs => new { ClientServiceId = cs.ClientServiceId, ServiceName = cs.Service != null ? cs.Service.ServiceName : "No Service" })
                    .ToList(),
                "ClientServiceId",
                "ServiceName",
                emp.ClientServiceId
            );

            return View(emp);
        }

        // List All Assignments
        public IActionResult ShowEmployeeAssignments()
        {
            var EmpAssignment = _context.EmployeeAssignments
                .Include(ea => ea.Employee)
                    .ThenInclude(e => e.User)
                .Include(ea => ea.Client)
                .Include(ea => ea.ClientService)
                    .ThenInclude(cs => cs.Service)
                .ToList();

            return View(EmpAssignment);
        }

        // Save New Assignment
        [HttpPost]
        public IActionResult AddEmployeeAssignments(EmployeeAssignment emp)
        {

            emp.AssignedAt = DateTime.Now;
            _context.EmployeeAssignments.Add(emp);

            // Create Notification
            var notification = new employeenotification
            {
                EmployeeId = emp.EmployeeId,
                Message = "You have been assigned a new task.",
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _context.employeenotification.Add(notification);


            _context.SaveChanges();

            return RedirectToAction("ShowEmployeeAssignments");
        }

        // Update Assignment
        [HttpPost]
        public IActionResult EditEmployeeAssignments(EmployeeAssignment emp)
        {
            var employee = _context.EmployeeAssignments.Find(emp.AssignmentId);
            if (employee != null)
            {
                employee.EmployeeId = emp.EmployeeId;
                employee.ClientId = emp.ClientId;
                employee.ClientServiceId = emp.ClientServiceId;
                employee.AssignedAt = DateTime.Now;
                employee.Status = emp.Status;
                _context.SaveChanges();
                return RedirectToAction("ShowEmployeeAssignments");
            }

            ViewBag.EmployeeId = new SelectList(
                _context.Employees
                    .Include(e => e.User)
                    .Select(e => new { EmployeeId = e.EmployeeId, EmployeeName = e.User != null ? e.User.UserName : "No Name" })
                    .ToList(),
                "EmployeeId",
                "EmployeeName",
                emp.EmployeeId
            );

            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", emp.ClientId);

            ViewBag.ClientServiceId = new SelectList(
                _context.ClientServices
                    .Include(cs => cs.Service)
                    .Select(cs => new { ClientServiceId = cs.ClientServiceId, ServiceName = cs.Service != null ? cs.Service.ServiceName : "No Service" })
                    .ToList(),
                "ClientServiceId",
                "ServiceName",
                emp.ClientServiceId
            );

            return View(emp);
        }


        // Delete Assignment
        public IActionResult DeleteEmployeeAssignment(int id)
        {
            var employee = _context.EmployeeAssignments.Find(id);
            if (employee != null)
            {
                _context.EmployeeAssignments.Remove(employee);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowEmployeeAssignments");
        }

        // Show Admin Call Logs
        public IActionResult ShowCallLogsAdmin()
        {
            var allLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                .ThenInclude(e => e.User)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            return View("ShowCallLogsAdmin", allLogs);
        }

        // Show Employee Call Logs
        public IActionResult ShowCallLogsEmployee()
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            var logs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                .ThenInclude(e => e.User)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            return View("ShowCallLogsEmployee", logs);
        }

        // Show Client Call Logs
        public IActionResult ShowCallLogsClient()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (clientId == null || userRole != "Client")
            {
                return RedirectToAction("Login", "Main");
            }
            var clientLogs = _context.CallLogs
                .Include(c => c.Client)
                .Include(c => c.Employee)
                .ThenInclude(e => e.User)
                .Where(c => c.ClientId == clientId)
                .OrderByDescending(c => c.CallDateTime)
                .ToList();

            return View(clientLogs);
        }

        // Add Call Log View
        public IActionResult AddCallLog()
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            // Null-safe dropdowns
            var clients = _context.Clients.ToList();
            ViewBag.ClientId = clients.Any()
                ? new SelectList(clients, "ClientId", "ClientName")
                : new SelectList(new List<Client>(), "ClientId", "ClientName");

            var employees = _context.Employees
                .Include(e => e.User)
                .Select(e => new
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.User != null ? e.User.UserName : "No Name"
                }).ToList();

            ViewBag.EmployeeId = employees.Any()
                ? new SelectList(employees, "EmployeeId", "EmployeeName")
                : new SelectList(new List<object>(), "EmployeeId", "EmployeeName");

            return View();
        }


        // Save Call Log
        [HttpPost]
        public IActionResult AddCallLog(CallLog log)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            log.CallDateTime = DateTime.Now;
            _context.CallLogs.Add(log);
            _context.SaveChanges();

            return RedirectToAction("ShowCallLogsEmployee");
        }

        // Edit Call Log View
        public IActionResult EditCallLog(int id)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            var log = _context.CallLogs.Find(id);
            if (log == null)
                return NotFound();


            var clients = _context.Clients.ToList();
            ViewBag.ClientId = clients.Any()
                ? new SelectList(clients, "ClientId", "ClientName", log.ClientId)
                : new SelectList(new List<Client>(), "ClientId", "ClientName");

            var employees = _context.Employees
                .Include(e => e.User)
                .Select(e => new
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.User != null ? e.User.UserName : "No Name"
                }).ToList();

            ViewBag.EmployeeId = employees.Any()
                ? new SelectList(employees, "EmployeeId", "EmployeeName", log.EmployeeId)
                : new SelectList(new List<object>(), "EmployeeId", "EmployeeName");

            return View(log);
        }


        // Update Call Log
        [HttpPost]
        public IActionResult EditCallLog(CallLog log)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            var existingLog = _context.CallLogs.Find(log.CallLogId);
            if (existingLog != null)
            {
                existingLog.ClientId = log.ClientId;
                existingLog.CustomerName = log.CustomerName;
                existingLog.CustomerPhone = log.CustomerPhone;
                existingLog.IssueDescription = log.IssueDescription;
                existingLog.ServiceType = log.ServiceType;
                existingLog.EmployeeId = log.EmployeeId;
                existingLog.CallDuration = log.CallDuration;
                existingLog.Status = log.Status;

                _context.SaveChanges();
            }

            return RedirectToAction("ShowCallLogsEmployee");
        }

        // Delete Call Log
        public IActionResult DeleteCallLog(int id)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            var log = _context.CallLogs.Find(id);
            if (log != null)
            {
                _context.CallLogs.Remove(log);
                _context.SaveChanges();
            }

            return RedirectToAction("ShowCallLogsEmployee");
        }

        // Create Complaint View
        public IActionResult CreateComplaint()
        {

            var employees = _context.Employees
      .Include(e => e.User)
      .Select(e => new
      {
          EmployeeId = e.EmployeeId,
          EmployeeName = e.User != null ? e.User.UserName : "No Name"
      })
      .ToList();


            ViewBag.EmployeeId = new SelectList(
                employees.Count > 0 ? employees : new List<object>(),
                "EmployeeId",
                "EmployeeName"
            );

            return View();
        }

        // Save Complaint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateComplaint(Complaint c)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Employee")
                return Unauthorized();

            int? empId = HttpContext.Session.GetInt32("EmployeeId");
            if (empId == null)
                return RedirectToAction("Login", "Main");

            c.EmployeeId = empId.Value;
            c.Status = "Pending";
            c.CreatedAt = DateTime.Now;

            _context.Complaints.Add(c);
            _context.SaveChanges();


            return RedirectToAction("ShowComplaint");
        }

        // Show Complaints
        public IActionResult ShowComplaint()
        {
            int? empId = HttpContext.Session.GetInt32("EmployeeId");
            if (empId == null)
                return RedirectToAction("Login", "Main");

            var complaints = _context.Complaints
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .Where(c => c.EmployeeId == empId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(complaints);
        }

        // View Profile
        public IActionResult Profile()
        {
            int? employeeId = HttpContext.Session.GetInt32("EmployeeId");

            if (employeeId == null)
                return RedirectToAction("Login", "Main");

            var employee = _context.Employees
                .Include(e => e.User)
                .Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null) return RedirectToAction("Login", "Main");

            return View(employee);
        }

        // Update Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(int employeeId, string userName, string phone, string address, string oldPassword, string newPassword, IFormFile userImage)
        {
            var employee = _context.Employees.Include(e => e.User).FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null) return NotFound();

            bool isUpdated = false;

            // Update Username
            if (!string.IsNullOrEmpty(userName) && employee.User.UserName != userName)
            {
                employee.User.UserName = userName;
                isUpdated = true;
            }

            // Update Password
            if (!string.IsNullOrEmpty(newPassword))
            {
                if (employee.User.UserPassword != oldPassword)
                {
                    TempData["Error"] = "Old password does not match!";
                    return RedirectToAction("Profile");
                }
                employee.User.UserPassword = newPassword;
                isUpdated = true;
            }

            // Update Details
            if (employee.Phone != phone || employee.Address != address)
            {
                employee.Phone = phone;
                employee.Address = address;
                isUpdated = true;
            }

            // Update Image
            if (userImage != null && userImage.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploaded_Images");
                string fileName = Guid.NewGuid().ToString() + "_" + userImage.FileName;
                string filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await userImage.CopyToAsync(stream);
                }
                employee.User.UserImage = fileName;
                HttpContext.Session.SetString("userImage", fileName);
                isUpdated = true;
            }

            if (isUpdated)
            {
                _context.SaveChanges();
                TempData["Success"] = "Profile updated successfully!";
            }
            else
            {
                TempData["Error"] = "No changes were detected.";
            }

            return RedirectToAction("Profile");
        }

        // My Assignments (Employee Specific)
        public IActionResult MyAssignments(string searchString)
        {
            int? empId = HttpContext.Session.GetInt32("EmployeeId");
            if (!empId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }

            int EmployeeId = empId.Value;


            var assignmentsQuery = _context.EmployeeAssignments
                .Include(ea => ea.Employee).ThenInclude(e => e.User)
                .Include(ea => ea.Client)
                .Include(ea => ea.ClientService).ThenInclude(cs => cs.Service)
                .Where(a => a.EmployeeId == EmployeeId)
                .AsQueryable();


            if (!string.IsNullOrEmpty(searchString))
            {
                assignmentsQuery = assignmentsQuery.Where(a =>
                    a.Client.ClientName.Contains(searchString) ||
                    a.ClientService.Service.ServiceName.Contains(searchString) ||
                    a.Status.Contains(searchString));

                ViewData["CurrentFilter"] = searchString;
            }

            var assignments = assignmentsQuery
                .OrderByDescending(a => a.AssignedAt)
                .ToList();

            return View(assignments);
        }

        // Edit Assignment Status View
        [HttpGet]
        public IActionResult EditAssignment(int id)
        {
            int? empId = HttpContext.Session.GetInt32("EmployeeId");

            if (!empId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }


            var assignment = _context.EmployeeAssignments
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.Client)
                .Include(a => a.ClientService)
                    .ThenInclude(cs => cs.Service)
                .FirstOrDefault(a => a.AssignmentId == id && a.EmployeeId == empId.Value);

            if (assignment == null)
            {
                return NotFound();
            }

            return View(assignment);
        }


        // Update Assignment Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAssignment(EmployeeAssignment model)
        {
            int? empId = HttpContext.Session.GetInt32("EmployeeId");

            if (!empId.HasValue)
                return RedirectToAction("Login", "User");

            var assignment = _context.EmployeeAssignments
                .FirstOrDefault(a => a.AssignmentId == model.AssignmentId && a.EmployeeId == empId.Value);

            if (assignment == null)
                return NotFound();


            assignment.Status = model.Status;
            _context.SaveChanges();

            return RedirectToAction("MyAssignments");
        }

        // Employee Dashboard Stats
        public IActionResult EmployeeDashboard()
        {
            int? empId = HttpContext.Session.GetInt32("EmployeeId");
            if (!empId.HasValue)
                return RedirectToAction("Login", "User");

            int employeeId = empId.Value;


            ViewBag.TotalServicesAssigned = _context.EmployeeAssignments
                .Count(a => a.EmployeeId == employeeId);


            ViewBag.CompletedWork = _context.EmployeeAssignments
                .Count(a => a.EmployeeId == employeeId && a.Status == "Completed");

            ViewBag.PendingWork = ViewBag.TotalServicesAssigned - ViewBag.CompletedWork;

            ViewBag.TotalCallLogs = _context.CallLogs
                .Count(c => c.EmployeeId == employeeId);

            return View();
        }

        // Mark Notifications as Read
        [HttpPost]
        public IActionResult MarkAsRead()
        {
            var empId = HttpContext.Session.GetInt32("EmployeeId");
            if (empId.HasValue)
            {
                var unreadNotes = _context.employeenotification
                                                .Where(n => n.EmployeeId == empId.Value && !n.IsRead)
                                                .ToList();

                foreach (var note in unreadNotes)
                {
                    note.IsRead = true;
                }

                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // Dismiss Notification
        [HttpPost]
        public IActionResult DismissNotification(int id)
        {
            var notif = _context.employeenotification.Find(id);
            if (notif != null)
            {
                notif.IsRead = true;
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
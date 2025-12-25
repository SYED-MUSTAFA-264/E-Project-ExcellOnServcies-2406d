using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Excell_On_Services.Controllers
{
    public class AdminController : Controller
    {
        private readonly SqlContext _context;
        IWebHostEnvironment env;

        public AdminController(SqlContext context, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
        }

        // Dashboard View
        public IActionResult Index()
        {

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToAction("Login", "Main");
            }


            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";


            ViewBag.TotalClients = _context.Clients.Count();
            ViewBag.TotalServicesAssigned = _context.Services.Count();
            ViewBag.TotalEmployees = _context.Employees.Count();


            ViewBag.CompletedWork = _context.ClientServices.Count(cs => cs.Status == "Completed");
            ViewBag.PendingWork = _context.ClientServices.Count(cs => cs.Status == "Inactive");


            ViewBag.TotalRevenueGenerated = _context.Payments
                                            .Where(p => p.Status == "Paid")
                                            .Sum(p => p.TotalAmount);


            var recentPayments = _context.Payments
                .Include(p => p.Client)
                .Include(p => p.ClientService)
                    .ThenInclude(cs => cs.Service)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToList();

            return View(recentPayments);
        }


        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Main");
        }

        // Registered Users
        public IActionResult RegisteredUsers()
        {
            var UserRef = _context.Users.ToList();
            return View(UserRef);
        }

        private string AdminLockFile => Path.Combine(env.ContentRootPath, "admin.lock");

        // Delete User
        public IActionResult Delete(int id)
        {
            var UserRef = _context.Users.Find(id);

            if (UserRef != null)
            {

                if (UserRef.Role == "Admin" && System.IO.File.Exists(AdminLockFile))
                {
                    System.IO.File.Delete(AdminLockFile);
                }

                _context.Users.Remove(UserRef);
                _context.SaveChanges();
            }

            return RedirectToAction("RegisteredUsers");
        }


        // Services List
        public IActionResult Services()
        {
            var services = _context.Services.ToList();
            return View(services);
        }

        // Add Service View
        public IActionResult AddService()
        {
            return View();
        }

        // Add Service Post
        [HttpPost]
        public IActionResult AddService(ServiceModel s)
        {
            if (ModelState.IsValid)
            {
                s.CreatedAt = DateTime.Now;
                _context.Services.Add(s);
                _context.SaveChanges();
                return RedirectToAction("Services");
            }
            return View(s);
        }

        // Edit Service View
        public IActionResult EditService(int id)
        {
            var service = _context.Services.Find(id);
            if (service == null)
                return NotFound();
            return View(service);
        }

        // Edit Service Post
        [HttpPost]
        public IActionResult EditService(ServiceModel s)
        {
            var service = _context.Services.Find(s.ServiceId);
            if (service == null)
                return NotFound();

            service.ServiceName = s.ServiceName;
            service.Description = s.Description;
            service.ServicePrice = s.ServicePrice;
            service.UpdatedAt = DateTime.Now;
            service.IsActive = s.IsActive;

            _context.SaveChanges();
            return RedirectToAction("Services");
        }

        // Delete Service
        public IActionResult DeleteService(int id)
        {
            var service = _context.Services.Find(id);
            if (service == null)
                return NotFound();

            _context.Services.Remove(service);
            _context.SaveChanges();
            return RedirectToAction("Services");
        }

        // Show Employees
        public IActionResult ShowEmployees()
        {
            var employees = _context.Employees
                .Include(d => d.Department)
                .Include(s => s.Service)
                .Include(u => u.User)
                .ToList();

            return View(employees);
        }

        // Add Employee View
        public IActionResult AddEmployees()
        {
            LoadDropDowns();
            return View();
        }

        // Add Employee Post
        [HttpPost]
        public IActionResult AddEmployees(Employee emp)
        {
            var selectedUser = _context.Users.FirstOrDefault(x => x.UserId == emp.UserId);

            if (selectedUser == null)
            {
                ModelState.AddModelError("", "Please select a valid user.");
                LoadDropDowns();
                return View(emp);
            }

            if (selectedUser.Role == "Admin")
            {
                ModelState.AddModelError("", "Admin cannot be added as an Employee.");
                LoadDropDowns();
                return View(emp);
            }

            if (selectedUser.Role == "Client")
            {
                ModelState.AddModelError("", "Client cannot be converted to Employee.");
                LoadDropDowns();
                return View(emp);
            }

            bool isAlreadyEmployee = _context.Employees.Any(e => e.UserId == emp.UserId);
            if (isAlreadyEmployee)
            {
                ModelState.AddModelError("", "This user is already an Employee.");
                LoadDropDowns();
                return View(emp);
            }

            if (selectedUser.Role == "User")
            {
                selectedUser.Role = "Employee";
            }

            _context.Employees.Add(emp);
            _context.SaveChanges();

            return RedirectToAction("ShowEmployees");
        }

        // Edit Employee View
        public IActionResult EditEmployee(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            LoadDropDowns(emp.UserId, emp.DepartmentId, emp.ServiceId);
            return View(emp);
        }

        // Edit Employee Post
        [HttpPost]
        public IActionResult EditEmployee(Employee emp)
        {
            var employee = _context.Employees.Find(emp.EmployeeId);
            if (employee != null)
            {
                employee.UserId = emp.UserId;
                employee.DepartmentId = emp.DepartmentId;
                employee.ServiceId = emp.ServiceId;
                employee.Designation = emp.Designation;
                employee.Salary = emp.Salary;
                employee.JoiningDate = emp.JoiningDate;
                employee.Phone = emp.Phone;
                employee.Address = emp.Address;
                employee.Status = emp.Status;

                _context.SaveChanges();
                return RedirectToAction("ShowEmployees");
            }

            LoadDropDowns(emp.UserId, emp.DepartmentId, emp.ServiceId);
            return View(emp);
        }

        // Delete Employee
        public IActionResult DeleteEmployees(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowEmployees");
        }

        // Load Dropdowns
        private void LoadDropDowns(int? selectedUserId = null, int? selectedDepartmentId = null, int? selectedServiceId = null)
        {
            ViewBag.DepartmentId = new SelectList(
                _context.Departments.Select(d => new { d.DepartmentId, d.DepartmentName }),
                "DepartmentId",
                "DepartmentName",
                selectedDepartmentId
            );

            ViewBag.ServiceId = new SelectList(
                _context.Services.Select(s => new { s.ServiceId, s.ServiceName }),
                "ServiceId",
                "ServiceName",
                selectedServiceId
            );

            var existingEmployeeUserIds = _context.Employees.Select(e => e.UserId).ToList();

            var usersQuery = _context.Users.AsQueryable();

            if (selectedUserId == null)
            {
                usersQuery = usersQuery.Where(u => u.Role == "User" && !existingEmployeeUserIds.Contains(u.UserId));
            }
            else
            {
                usersQuery = usersQuery.Where(u => u.UserId == selectedUserId || (u.Role == "User" && !existingEmployeeUserIds.Contains(u.UserId)));
            }

            var finalUserList = usersQuery
                .Select(u => new
                {
                    u.UserId,
                    FullName = u.UserName + " (" + u.UserEmail + ")"
                })
                .ToList();

            ViewBag.UserId = new SelectList(finalUserList, "UserId", "FullName", selectedUserId);
        }


        // Admin Complaints
        public IActionResult AdminComplaints()
        {
            var complaints = _context.Complaints
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(complaints);
        }


        // Edit Complaint View
        public IActionResult EditComplaint(int id)
        {
            var complaint = _context.Complaints
                .Include(c => c.Employee)
                    .ThenInclude(e => e.User)
                .FirstOrDefault(c => c.TicketId == id);

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }


        // Edit Complaint Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditComplaint(int id, Complaint updated)
        {
            var complaint = _context.Complaints.Find(id);
            if (complaint == null)
                return NotFound();


            complaint.Status = updated.Status;
            complaint.ResolvedAt = updated.ResolvedAt;

            _context.SaveChanges();
            return RedirectToAction("AdminComplaints");
        }

        // Delete Complaint
        public IActionResult DeleteComplaint(int id)
        {
            var complaint = _context.Complaints.Find(id);
            _context.Complaints.Remove(complaint);
            _context.SaveChanges();
            return RedirectToAction("AdminComplaints");

        }


        // Admin Profile
        public IActionResult Profile()
        {
            // Login Controller mein "userName" set ho raha hai, hum wahi uthayenge
            string sessionName = HttpContext.Session.GetString("userName");

            if (string.IsNullOrEmpty(sessionName))
            {
                return RedirectToAction("Login", "Main");
            }


            var admin = _context.Users.FirstOrDefault(u => u.UserName == sessionName && u.Role == "Admin");

            if (admin == null)
            {

                return RedirectToAction("Index");
            }

            return View(admin);
        }


        // Update Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(int userId, string userName, string userEmail, string oldPassword, string newPassword, IFormFile userImage)
        {
            var admin = _context.Users.Find(userId);

            if (admin == null)
            {
                TempData["Error"] = "User account not found.";
                return RedirectToAction("Profile");
            }

            bool isModified = false;

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (string.IsNullOrWhiteSpace(oldPassword))
                {
                    TempData["Error"] = "The current password is required to set a new password.";
                    return RedirectToAction("Profile");
                }

                if (admin.UserPassword != oldPassword)
                {
                    TempData["Error"] = "The current password provided is incorrect.";
                    return RedirectToAction("Profile");
                }

                admin.UserPassword = newPassword;
                isModified = true;
            }


            if (!string.IsNullOrWhiteSpace(userName) && userName != admin.UserName)
            {
                admin.UserName = userName;
                isModified = true;


                HttpContext.Session.SetString("userName", admin.UserName);
            }

            if (!string.IsNullOrWhiteSpace(userEmail) && userEmail != admin.UserEmail)
            {
                admin.UserEmail = userEmail;
                isModified = true;
            }


            if (userImage != null && userImage.Length > 0)
            {
                string uploadFolder = Path.Combine(env.WebRootPath, "Uploaded_Images");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(userImage.FileName)}";
                string filePath = Path.Combine(uploadFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    userImage.CopyTo(fileStream);
                }

                admin.UserImage = uniqueFileName;
                isModified = true;


                HttpContext.Session.SetString("userImage", admin.UserImage);
            }


            if (isModified)
            {
                _context.SaveChanges();
                TempData["Success"] = "Your profile has been updated successfully.";
            }
            else
            {
                TempData["Info"] = "No changes were detected.";
            }

            return RedirectToAction("Profile");
        }

    }
}
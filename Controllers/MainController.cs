using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Excell_On_Services.Controllers
{
    public class MainController : Controller
    {
       
        private readonly SqlContext _context;
        private readonly IWebHostEnvironment env;
        private readonly IConfiguration _configuration;

        public MainController(SqlContext context, IConfiguration configuration, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
            _configuration = configuration;
        }

        private string AdminLockFile => Path.Combine(env.ContentRootPath, "admin.lock");

        // Home / Dashboard
        public IActionResult Index()
        {

            ViewBag.TotalClients = _context.Clients.Count();
            ViewBag.ActiveClients = _context.Clients.Count(c => c.Status == "Active");
            ViewBag.PendingRequests = _context.Clients.Count(c => c.Status == "Pending");

            return View();
        }

        // Register View
        public IActionResult Register()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToAction("Index", "Main");
            }
            ViewBag.ShowAdminCode = !System.IO.File.Exists(AdminLockFile);
            return View();
        }

        // Register Logic
        [HttpPost]
        public IActionResult Register(users u)
        {
            try
            {
                // Check if Email Exists
                var emailExists = _context.Users.Any(x => x.UserEmail == u.UserEmail);
                if (emailExists)
                {
                    ModelState.AddModelError("", "This email is already registered. Try logging in.");
                    ViewBag.ShowAdminCode = !System.IO.File.Exists(AdminLockFile);
                    return View(u);
                }

                // Image Upload
                string fileName = "Profile.jpg";
                if (u.UserImage != null)
                {
                    string uploadFolder = Path.Combine(env.WebRootPath, "Uploaded_Images");
                    fileName = Guid.NewGuid() + Path.GetExtension(u.UserImage.FileName);
                    if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
                    string filepath = Path.Combine(uploadFolder, fileName);
                    using (var stream = new FileStream(filepath, FileMode.Create))
                    {
                        u.UserImage.CopyTo(stream);
                    }
                }

                // Assign Role
                string role = "User";
                bool adminAlreadyCreated = System.IO.File.Exists(AdminLockFile);
                string secretCode = _configuration["AdminSettings:SecretCode"];

                if (!adminAlreadyCreated && !string.IsNullOrEmpty(u.AdminCode))
                {
                    if (u.AdminCode == secretCode)
                    {
                        role = "Admin";
                        System.IO.File.WriteAllText(AdminLockFile, "ADMIN_CREATED");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid Admin Secret Code");
                        ViewBag.ShowAdminCode = true;
                        return View(u);
                    }
                }

                // Save User
                UserModel userdata = new UserModel()
                {
                    UserName = u.UserName,
                    UserEmail = u.UserEmail,
                    UserPassword = u.UserPassword,
                    UserImage = fileName,
                    Role = role
                };

                _context.Users.Add(userdata);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.error = "Error: " + ex.Message;
                return View(u);
            }
        }

        // Login View
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToAction("Index", "Main");
            }
            return View();
        }

        // Login Logic
        [HttpPost]
        public IActionResult Login(UserModel u)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserEmail == u.UserEmail && x.UserPassword == u.UserPassword);

            if (user != null)
            {
                // Set Session
                HttpContext.Session.SetString("UserEmail", user.UserEmail);
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("userName", user.UserName);
                HttpContext.Session.SetString("userImage", string.IsNullOrEmpty(user.UserImage) ? "Profile.jpg" : user.UserImage);

                // Set Employee ID
                if (user.Role == "Employee")
                {
                    var emp = _context.Employees.FirstOrDefault(e => e.UserId == user.UserId);
                    if (emp != null) HttpContext.Session.SetInt32("EmployeeId", emp.EmployeeId);
                }

                // Set Client ID
                var clientData = _context.Clients.FirstOrDefault(c => c.UserEmail == user.UserEmail);
                if (clientData != null)
                {
                    HttpContext.Session.SetInt32("ClientId", clientData.ClientId);
                }

                return RedirectToAction("Index", "Main");
            }

            ViewBag.invalid = "Invalid Email or Password";
            return View(u);
        }

       

        // Download File
        public IActionResult DownloadSingleFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return Content("File name is empty.");

            var filePath = Path.Combine(env.WebRootPath, "files", fileName);

            if (System.IO.File.Exists(filePath))
            {
                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, "application/octet-stream", fileName);
            }
            return Content("File not found on server.");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
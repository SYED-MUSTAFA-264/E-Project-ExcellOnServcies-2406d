using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Excell_On_Services.Controllers
{
    public class ClientController : Controller
    {
        private readonly SqlContext _context;
        IWebHostEnvironment env;

        public ClientController(SqlContext context, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
        }

        // Client Dashboard
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
            {
                return RedirectToAction("Login", "Main");
            }

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            int? clientId = HttpContext.Session.GetInt32("ClientId");
            if (!clientId.HasValue)
                return RedirectToAction("Login", "Main");

            // Load Statistics
            ViewBag.TotalServicesAssigned = _context.ClientServices.Count(cs => cs.ClientId == clientId);
            ViewBag.CompletedWork = _context.ClientServices.Count(cs => cs.ClientId == clientId && cs.Status == "Completed");
            ViewBag.PendingWork = _context.ClientServices.Count(cs => cs.ClientId == clientId && cs.Status == "Inactive");
            ViewBag.TotalPaymentsMade = _context.Payments.Where(p => p.ClientId == clientId).Sum(p => (decimal?)p.TotalAmount) ?? 0;
            ViewBag.TotalProducts = _context.ClientProducts.Count(cp => cp.ClientId == clientId);

            ViewBag.AllVisitors = _context.ClientServices
                                    .Include(x => x.Client)
                                    .Include(x => x.Service)
                                    .OrderByDescending(x => x.ClientServiceId)
                                    .Take(6).ToList();

            var payments = _context.Payments
                            .Where(p => p.ClientId == clientId)
                            .Include(p => p.ClientService).ThenInclude(cs => cs.Service)
                            .Include(p => p.ClientService).ThenInclude(cs => cs.Client)
                            .OrderByDescending(p => p.PaymentId).ToList();

            return View(payments);
        }

        // Add Client View
        [HttpGet]
        public IActionResult AddClient()
        {

            return View();
        }

        // Save Client Data
        [HttpPost]
        public IActionResult AddClient(Client c, string Email, string Password)
        {
            var sessionEmail = HttpContext.Session.GetString("UserEmail");
            var sessionRole = HttpContext.Session.GetString("UserRole");


            if (sessionRole == "Admin" && !string.IsNullOrEmpty(Email))
            {
                // Database Transaction
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        if (_context.Users.Any(u => u.UserEmail == Email))
                        {
                            TempData["Error"] = "This email is already registered.";
                            return RedirectToAction("AddClient");
                        }

                        var newUser = new UserModel
                        {
                            UserName = c.ClientName,
                            UserEmail = Email,
                            UserPassword = Password,
                            UserImage = "Profile.jpg",
                            Role = "Client"
                        };
                        _context.Users.Add(newUser);
                        _context.SaveChanges();

                        c.UserEmail = Email;
                        c.Status = c.Status ?? "Active";
                        _context.Clients.Add(c);
                        _context.SaveChanges();

                        transaction.Commit();


                        return RedirectToAction("ShowClient");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        TempData["Error"] = "Database Error: " + ex.Message;
                        return RedirectToAction("AddClient");
                    }
                }
            }


            if (string.IsNullOrEmpty(sessionEmail))
            {
                return Json(new { success = false, message = "Session expired. Please login again." });
            }

            var alreadyExists = _context.Clients.Any(x => x.UserEmail == sessionEmail);
            if (alreadyExists)
            {
                return Json(new { success = false, message = "You have already submitted a request." });
            }

            if (c.ClientName != null)
            {
                c.UserEmail = sessionEmail;
                c.Status = "Pending";

                _context.Clients.Add(c);
                _context.SaveChanges();

                HttpContext.Session.SetInt32("ClientId", c.ClientId);


                return Json(new { success = true, clientId = c.ClientId });
            }

            return Json(new { success = false, message = "Invalid data submitted." });
        }


        // Approve Client
        [HttpPost]
        public IActionResult ApproveClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client != null)
            {
                client.Status = "Active";


                var user = _context.Users.FirstOrDefault(u => u.UserEmail == client.UserEmail);
                if (user != null)
                {
                    user.Role = "Client";
                    _context.Update(user);
                }

                _context.SaveChanges();
                return RedirectToAction("ShowClient");
            }
            return NotFound();
        }

        // List Clients
        public IActionResult ShowClient()
        {
            return View(_context.Clients.ToList());
        }

        // Edit Client View
        public IActionResult EditClient(int id)
        {
            return View(_context.Clients.Find(id));
        }

        // Update Client
        [HttpPost]
        public IActionResult EditClient(Client c)
        {
            var client = _context.Clients.Find(c.ClientId);
            if (client != null)
            {
                client.ClientName = c.ClientName;
                client.Address = c.Address;
                client.ContactPerson = c.ContactPerson;
                client.Phone = c.Phone;
                client.TypeOfBusiness = c.TypeOfBusiness;
                client.Status = c.Status;

                _context.SaveChanges();
                return RedirectToAction("ShowClient");
            }
            return View(c);
        }

        // Search Client
        public IActionResult ClientSearch(string searchitem)
        {
            var clients = _context.Clients.Where(c => c.ClientName.Contains(searchitem) || c.UserEmail.Contains(searchitem) || searchitem == null).ToList();
            return View("ShowClient", clients);
        }

        // Delete Client
        public IActionResult DeleteClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client != null)
            {

                _context.Clients.Remove(client);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowClient");
        }

        // Get Active Services
        [HttpGet]
        public IActionResult GetActiveServices()
        {

            var services = _context.Services
                           .Where(x => x.IsActive == true)
                           .Select(x => new
                           {

                               serviceId = x.ServiceId,
                               serviceName = x.ServiceName,
                               servicePrice = x.ServicePrice
                           })
                           .ToList();

            return Json(services);
        }

        // Add Assignment View
        [HttpGet]
        public IActionResult AddClientService()
        {

            ViewBag.Clients = _context.Clients.ToList();
            ViewBag.Services = _context.Services.ToList();

            return View();
        }

        // Save Assignment
        [HttpPost]
        public IActionResult AddClientService(ClientService cs)
        {
            var sessionRole = HttpContext.Session.GetString("UserRole");


            if (cs.ClientId == 0 || cs.ServiceId == 0)
            {
                if (sessionRole == "Admin")
                {
                    TempData["Error"] = "Please select both Client and Service.";
                    return RedirectToAction("AddClientService");
                }
                return Json(new { success = false, message = "Error: Client or Service not selected." });
            }


            cs.Status = (sessionRole == "Admin") ? "Active" : "Inactive";

            try
            {
                _context.ClientServices.Add(cs);
                _context.SaveChanges();

                if (sessionRole == "Admin")
                {
                    TempData["Success"] = "Service assigned successfully!";
                    return RedirectToAction("ShowClientServices");
                }


                return Json(new { success = true, message = "Service details saved successfully!" });
            }
            catch (Exception ex)
            {
                if (sessionRole == "Admin")
                {
                    TempData["Error"] = "Database Error: " + ex.Message;
                    return RedirectToAction("AddClientService");
                }
                return Json(new { success = false, message = "Database Error: " + ex.Message });
            }
        }

        // Search Service
        [HttpGet]
        public IActionResult SearchService(string searchitem)
        {

            if (string.IsNullOrEmpty(searchitem))
            {
                return RedirectToAction("ShowClientServices");
            }


            var results = _context.ClientServices
                .Include(cs => cs.Client)
                .Include(cs => cs.Service)
                .Where(x => x.Client.ClientName.Contains(searchitem) ||
                            x.Service.ServiceName.Contains(searchitem) ||
                            x.Status.Contains(searchitem))
                .ToList();


            return View("ShowClientServices", results);
        }

        // Edit Assignment View
        public IActionResult EditClientServices(int id)
        {
            var clientService = _context.ClientServices.Find(id);
            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", clientService.ClientId);
            ViewBag.ServiceId = new SelectList(_context.Services, "ServiceId", "ServiceName", clientService.ServiceId);
            return View(clientService);
        }

        // Update Assignment
        [HttpPost]
        public IActionResult EditClientServices(ClientService cs)
        {
            var clientService = _context.ClientServices.Find(cs.ClientServiceId);
            if (clientService != null)
            {
                clientService.ClientId = cs.ClientId;
                clientService.ServiceId = cs.ServiceId;
                clientService.EmployeesRequired = cs.EmployeesRequired;
                clientService.StartDate = cs.StartDate;
                clientService.EndDate = cs.EndDate;
                clientService.Status = cs.Status;
                _context.SaveChanges();
                return RedirectToAction("ShowClientServices");
            }
            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", cs.ClientId);
            ViewBag.ServiceId = new SelectList(_context.Services, "ServiceId", "ServiceName", cs.ServiceId);
            return View(clientService);
        }

        // Delete Assignment
        public IActionResult DeleteClientServices(int id)
        {
            var clientService = _context.ClientServices.Find(id);
            if (clientService != null)
            {
                _context.ClientServices.Remove(clientService);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowClientServices");
        }

        // Add Product View
        [HttpGet]
        public IActionResult AddClientProducts()
        {

            var clients = _context.Clients.ToList();


            ViewBag.ClientId = new SelectList(clients, "ClientId", "ClientName");

            return View();
        }

        // Save Product
        [HttpPost]
        public IActionResult AddClientProducts(ClientProduct product)
        {
            var sessionRole = HttpContext.Session.GetString("UserRole");

            try
            {

                if (sessionRole == "Admin")
                {
                    if (product.ClientId == 0)
                    {
                        TempData["Error"] = "Please select a client first.";
                        return RedirectToAction("AddClientProducts");
                    }
                }
                else
                {

                    if (product.ClientId == 0)
                    {
                        var s_id = HttpContext.Session.GetInt32("ClientId");
                        if (s_id != null)
                        {
                            product.ClientId = s_id.Value;
                        }
                        else
                        {
                            return Json(new { success = false, message = "Client session not found. Please login again." });
                        }
                    }
                }


                product.CreatedAt = DateTime.Now;
                _context.ClientProducts.Add(product);
                _context.SaveChanges();


                if (sessionRole == "Admin")
                {
                    TempData["Success"] = "Product added successfully!";
                    return RedirectToAction("ShowClientProducts");
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                string errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                if (sessionRole == "Admin")
                {
                    TempData["Error"] = "Database Error: " + errorMsg;
                    return RedirectToAction("AddClientProducts");
                }
                return Json(new { success = false, message = "Database Error: " + errorMsg });
            }
        }

        // List Products
        public IActionResult ShowClientProducts(string searchString)
        {

            var clientProductsQuery = _context.ClientProducts
                .Include(cs => cs.Client)
                .AsQueryable();


            if (!string.IsNullOrEmpty(searchString))
            {
                clientProductsQuery = clientProductsQuery.Where(p =>
                    p.ProductName.Contains(searchString) ||
                    p.Client.ClientName.Contains(searchString) ||
                    p.ProductType.Contains(searchString));


                ViewData["CurrentFilter"] = searchString;
            }

            var clientProduct = clientProductsQuery.ToList();
            return View(clientProduct);
        }

        // Edit Product View
        public IActionResult EditClientProducts(int id)
        {
            var product = _context.ClientProducts.Find(id);
            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", product.ClientId);
            return View(product);
        }


        // Update Product
        [HttpPost]
        public IActionResult EditClientProducts(ClientProduct product)
        {
            var clientProduct = _context.ClientProducts.Find(product.ClientProductId);
            if (clientProduct != null)
            {
                clientProduct.ClientId = product.ClientId;
                clientProduct.ProductName = product.ProductName;
                clientProduct.ProductDescription = product.ProductDescription;
                clientProduct.ProductType = product.ProductType;
                clientProduct.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                return RedirectToAction("ShowClientProducts");
            }
            ViewBag.ClientId = new SelectList(_context.Clients, "ClientId", "ClientName", product.ClientId);
            return View(clientProduct);
        }

        // Delete Product
        public IActionResult DeleteClientProducts(int id)
        {
            var product = _context.ClientProducts.Find(id);
            if (product != null)
            {
                _context.ClientProducts.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("ShowClientProducts");
        }


        // Show Assignments
        public IActionResult ShowClientServices() => View(_context.ClientServices.Include(cs => cs.Client).Include(cs => cs.Service).ToList());


        // User Profile
        public IActionResult Profile()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Main");


            var client = _context.Clients.FirstOrDefault(c => c.UserEmail == userEmail);

            string userImage = HttpContext.Session.GetString("userImage");
            ViewBag.UserImage = !string.IsNullOrEmpty(userImage) ? "/Uploaded_Images/" + userImage : "/Uploaded_Images/default-user.png";

            return View(client);
        }

        // Update Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(int clientId, string phone, string address, string oldPassword, string newPassword, IFormFile ProfileImage)
        {
            var client = _context.Clients.Find(clientId);
            if (client == null) return NotFound();

            var user = _context.Users.FirstOrDefault(u => u.UserEmail == client.UserEmail);
            if (user == null) return RedirectToAction("Profile");

            if (!string.IsNullOrEmpty(newPassword))
            {
                if (user.UserPassword == oldPassword) user.UserPassword = newPassword;
                else { TempData["Error"] = "Old password incorrect"; return RedirectToAction("Profile"); }
            }

            client.Phone = phone;
            client.Address = address;

            if (ProfileImage != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);
                string path = Path.Combine(env.WebRootPath, "Uploaded_Images", fileName);
                using (var stream = new FileStream(path, FileMode.Create)) ProfileImage.CopyTo(stream);
                user.UserImage = fileName;
                HttpContext.Session.SetString("userImage", fileName);
            }

            _context.SaveChanges();
            TempData["Success"] = "Profile Updated!";
            return RedirectToAction("Profile");
        }

        // Client Services
        public IActionResult MyServices()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (clientId == null || userRole != "Client")
            {
                return RedirectToAction("Login", "Main");
            }

            var services = _context.ClientServices
                            .Where(cs => cs.ClientId == clientId)
                            .Include(cs => cs.Service)
                            .Include(cs => cs.Client)

                            .ToList();

            return View(services);
        }

        // Client Products
        public IActionResult MyProducts(string searchString)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (clientId == null || userRole != "Client")
            {
                return RedirectToAction("Login", "Main");
            }


            var productsQuery = _context.ClientProducts
                                .Include(cs => cs.Client)
                                .Where(p => p.ClientId == clientId);


            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p =>
                    p.ProductName.Contains(searchString) ||
                    p.ProductType.Contains(searchString));

                ViewData["CurrentFilter"] = searchString;
            }

            var products = productsQuery.ToList();
            return View(products);
        }

        // Client Payments
        public IActionResult MyPayments()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (clientId == null || userRole != "Client")
            {
                return RedirectToAction("Login", "Main");
            }

            var payments = _context.Payments
                            .Where(p => p.ClientId == clientId)
                            .Include(p => p.ClientService)
                            .ThenInclude(cs => cs.Service)
                              .Include(cs => cs.Client)
                            .ToList();

            return View(payments);
        }

        // Employee Assignments
        public IActionResult MyAssignments()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (clientId == null || userRole != "Client")
            {
                return RedirectToAction("Login", "Main");
            }

            var assignments = _context.EmployeeAssignments
                                .Where(a => a.ClientId == clientId)
                                .Include(a => a.Employee)
                                 .ThenInclude(e => e.User)
                                .Include(a => a.ClientService)
                                .ThenInclude(cs => cs.Service)
                                  .Include(cs => cs.Client)
                                .ToList();

            return View(assignments);
        }
    }
}
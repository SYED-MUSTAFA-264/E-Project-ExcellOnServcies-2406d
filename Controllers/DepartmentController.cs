using Excell_On_Services.Context;
using Excell_On_Services.Models;
using Microsoft.AspNetCore.Mvc;

namespace Excell_On_Services.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly SqlContext _context;
        public DepartmentController(SqlContext context)
        {
            _context = context;
        }

        // List Departments
        public IActionResult Index()
        {
            var data = _context.Departments.ToList();
            return View(data);
        }

        // Add Department View
        public IActionResult AddDepartment()
        {
            return View();
        }

        // Save Department
        [HttpPost]
        public IActionResult AddDepartment(Departments d)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(d);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(d);
        }

        // Edit Department View
        public IActionResult EditDepartment(int id)
        {
            var dept = _context.Departments.Find(id);
            return View(dept);
        }

        // Update Department
        [HttpPost]
        public IActionResult EditDepartment(Departments d)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Update(d);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(d);
        }

        // Delete Department
        public IActionResult DeleteDepartment(int id)
        {
            var dept = _context.Departments.Find(id);
            _context.Departments.Remove(dept);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
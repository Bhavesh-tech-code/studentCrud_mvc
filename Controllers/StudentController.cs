using Microsoft.AspNetCore.Mvc;
using studentCrud_mvc.Models;
using System.Linq;

namespace studentCrud_mvc.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Student/Index
        public IActionResult Index()
        {
            var students = _context.Students.ToList();

            // Concepts for Interview
            ViewBag.TotalStudents = students.Count;      // ViewBag concept
            ViewData["Message"] = "Student List Page";  // ViewData concept

            return View(students);
        }
    }
}

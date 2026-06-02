using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectSMS.Data;

namespace ProjectSMS.Controllers
{
    [Authorize] // ✅ Ensure user must be logged in
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dashboardData = new
            {
                TotalClasses = _context.Classes.Count(),
                TotalLectures = _context.Lectures.Count(),
                TotalStudents = _context.Students.Count(),
                TotalCourses = _context.Courses.Count()
            };
            return View(dashboardData);
        }
    }
}
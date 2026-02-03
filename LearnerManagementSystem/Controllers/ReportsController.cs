using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LearnerManagementSystem.ViewModels;
using System.Threading.Tasks;
using System.Linq;



namespace LearnerManagementSystem.Controllers
{
    // Controllers/ReportsController.cs
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> StudentReport()
        {
            var report = await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .Include(s => s.Grades)
                .ToListAsync();

            return View(report);
        }

        public async Task<IActionResult> CourseReport()
        {
            var report = await _context.Courses
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .Select(c => new CourseReportViewModel
                {
                    CourseCode = c.CourseCode,
                    Title = c.Title,
                    TotalStudents = c.Enrollments.Count(e => e.Status == "Enrolled"),
                    AverageGrade = (double)c.Enrollments
                        .SelectMany(e => e.Grades)
                        .Average(g => g.Percentage)
                })
                .ToListAsync();

            return View(report);
        }
    }
}

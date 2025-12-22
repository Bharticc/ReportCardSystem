using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportCardSystem.Data;
using System.Linq;

namespace ReportCardSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult DashboardIndex()
        {
            var totalStudents = _context.Students.Count();
            var totalSubjects = _context.Subjects.Count();

            double averagePercentage = 0;
            int passed = 0, failed = 0;

            var studentIds = _context.Students.Select(s => s.StudentId).ToList();
            foreach (var id in studentIds)
            {
                var marks = _context.Marks.Where(m => m.StudentId == id).ToList();
                if (marks.Any())
                {
                    var total = marks.Sum(m => m.MarksObtained);
                    var max = marks.Count * 100; // assume 100 max
                    var percent = (double)total / max * 100;
                    averagePercentage += percent;

                    if (percent >= 40) passed++;
                    else failed++;
                }
            }
            if (studentIds.Count > 0)
                averagePercentage /= studentIds.Count;

            // Subject averages for bar chart
            var subjectAverages = _context.Subjects
                .Select(s => new
                {
                    s.SubjectId,
                    AverageMarks = _context.Marks
                        .Where(m => m.SubjectId == s.SubjectId)
                        .Average(m => (double?)m.MarksObtained) ?? 0
                })
                .ToList();

            var dashboard = new
            {
                TotalStudents = totalStudents,
                TotalSubjects = totalSubjects,
                AveragePercentage = averagePercentage,
                Passed = passed,
                Failed = failed,
                SubjectAverages = subjectAverages
            };

            return View(dashboard);
        }
    }
}

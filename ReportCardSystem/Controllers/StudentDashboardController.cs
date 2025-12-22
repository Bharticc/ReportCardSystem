using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Models.ViewModels;
using Rotativa.AspNetCore;

namespace ReportCardSystem.Controllers
{
    public class StudentDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public StudentDashboardController(AppDbContext context)
        {
            _context = context;
        }

        [Route("Views/Student/Dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var studentIdClaim = User.FindFirst("StudentId")?.Value;
            if (string.IsNullOrEmpty(studentIdClaim))
                return RedirectToAction("Login", "Account");

            int studentId = int.Parse(studentIdClaim);

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
                return RedirectToAction("Login", "Account");

            ViewData["Title"] = "Student Dashboard";
            ViewBag.StudentName = student.FirstName + " " + student.LastName;
            ViewBag.RollNo = student.RollNo;
            ViewBag.Class = student.Class;

            return View(); // Views/Student/Dashboard.cshtml
        }
    }
}




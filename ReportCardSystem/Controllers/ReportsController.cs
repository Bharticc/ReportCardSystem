using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Models;
using ReportCardSystem.Models.ViewModels;
using Rotativa;
using Rotativa.AspNetCore;

namespace ReportCardSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // Step 1: Show student dropdown
        [HttpGet]
        public async Task<IActionResult> CreateReport()
        {
            ViewBag.Students = await _context.Students
                .Select(s => new
                {
                    s.RollNo,
                    FullName = s.RollNo + " - " + s.FirstName + " " + s.LastName
                })
                .ToListAsync();

            return View();
        }

        // Step 2: Generate report for selected student (HTML View)
        [HttpPost]
        public async Task<IActionResult> Generate(string rollNumber)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.RollNo == rollNumber);

            if (student == null) return NotFound();

            var marks = await _context.Marks
                .Include(m => m.Subject)
                .Where(m => m.StudentId == student.StudentId) // Still using StudentId internally
                .ToListAsync();

            if (!marks.Any())
            {
                TempData["ErrorMessage"] = "No marks found for this student.";
                return RedirectToAction("CreateReport");
            }

            var subjectMarks = marks.ToDictionary(m => m.Subject.Name, m => m.MarksObtained ?? 0);

            decimal totalMarks = marks.Sum(m => m.MarksObtained ?? 0);
            int subjectCount = marks.Count;
            double percentage = subjectCount > 0 ? (double)(totalMarks / subjectCount) : 0;

            string grade;
            if (percentage >= 90) grade = "A+";
            else if (percentage >= 80) grade = "A";
            else if (percentage >= 70) grade = "B+";
            else if (percentage >= 60) grade = "B";
            else if (percentage >= 50) grade = "C";
            else grade = "F";

            string status = grade == "F" ? "Fail" : "Pass";

            var report = new ReportCardViewModel
            {
                RollNo = student.RollNo,
                StudentName = student.FirstName + " " + student.LastName,
                SubjectMarks = subjectMarks,
                TotalMarks = totalMarks,
                Percentage = percentage,
                Grade = grade,
                ResultStatus = status
            };

            return View("ReportCard", report);
        }

        // Step 3: Generate PDF
        [HttpGet]
        public async Task<IActionResult> DownloadPdf(string rollNumber)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.RollNo == rollNumber);

            if (student == null) return NotFound();

            var marks = await _context.Marks
                .Include(m => m.Subject)
                .Where(m => m.StudentId == student.StudentId)
                .ToListAsync();

            if (!marks.Any())
            {
                TempData["ErrorMessage"] = "No marks found for this student.";
                return RedirectToAction("CreateReport");
            }

            var subjectMarks = marks.ToDictionary(m => m.Subject.Name, m => m.MarksObtained ?? 0);

            decimal totalMarks = marks.Sum(m => m.MarksObtained ?? 0);
            int subjectCount = marks.Count;
            double percentage = subjectCount > 0 ? (double)(totalMarks / subjectCount) : 0;

            string grade;
            if (percentage >= 90) grade = "A+";
            else if (percentage >= 80) grade = "A";
            else if (percentage >= 70) grade = "B+";
            else if (percentage >= 60) grade = "B";
            else if (percentage >= 50) grade = "C";
            else grade = "F";

            string status = grade == "F" ? "Fail" : "Pass";

            var report = new ReportCardViewModel
            {
                RollNo = student.RollNo,
                StudentName = student.FirstName + " " + student.LastName,
                SubjectMarks = subjectMarks,
                TotalMarks = totalMarks,
                Percentage = percentage,
                Grade = grade,
                ResultStatus = status
            };
            return new ViewAsPdf("DownloadPdf", report)
            {
                FileName = $"ReportCard_{student.RollNo}.pdf",
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                PageSize = Rotativa.AspNetCore.Options.Size.A4
            };

        }
    }
}

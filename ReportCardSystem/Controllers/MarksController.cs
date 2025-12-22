using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities;
using ReportCardSystem.Data;
using ReportCardSystem.Models;

namespace ReportCardSystem.Controllers
{
    [Authorize]
    public class MarksController : Controller
    {
        private readonly AppDbContext _context;

        public MarksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Marks
        public async Task<IActionResult> MarkIndex()
        {
            var marks = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .ToListAsync();

            // Students for dropdown
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "FirstName");

            // Subjects for dropdown (all subjects)
            ViewBag.Subjects = await _context.Subjects.ToListAsync();

            return View(marks);
        }


        // POST: Marks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkIndex(int StudentId, int SubjectId, decimal MarksObtained)
        {
            if (StudentId == 0 || SubjectId == 0)
            {
                TempData["ErrorMessage"] = "Please select both Student and Subject.";
                return RedirectToAction(nameof(MarkIndex));
            }

            // Check if marks already exist for this student+subject
            var existingMark = await _context.Marks
                .FirstOrDefaultAsync(m => m.StudentId == StudentId && m.SubjectId == SubjectId);

            if (existingMark != null)
            {
                // Update existing marks
                existingMark.MarksObtained = MarksObtained;
                existingMark.ExamType = "Regular"; // default or keep as existing
                existingMark.ExamDate = DateTime.Now;
                _context.Update(existingMark);
                TempData["SuccessMessage"] = "✅ Marks updated successfully!";
            }
            else
            {
                // Add new record
                var mark = new Mark
                {
                    StudentId = StudentId,
                    SubjectId = SubjectId,
                    MarksObtained = MarksObtained,
                    ExamType = "Regular", // or make it selectable
                    ExamDate = DateTime.Now,
                    CreatedAt = DateTime.Now
                };
                _context.Add(mark);
                TempData["SuccessMessage"] = "🎉 Marks added successfully!";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MarkIndex));
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var mark = await _context.Marks
                .Include(m => m.Student)
                .Include(m => m.Subject)
                .FirstOrDefaultAsync(m => m.MarkId == id);

            if (mark == null) return NotFound();

            return View(mark);
        }

        // POST: Marks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, decimal MarksObtained)
        {
            var mark = await _context.Marks.FindAsync(id);
            if (mark == null) return NotFound();

            mark.MarksObtained = MarksObtained;
            //mark.UpdatedAt = DateTime.Now;

            try
            {
                _context.Update(mark);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "✅ Marks updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Marks.Any(e => e.MarkId == id)) return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(MarkIndex));
        }

        // POST: Marks/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mark = await _context.Marks.FindAsync(id);
            if (mark != null)
            {
                _context.Marks.Remove(mark);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

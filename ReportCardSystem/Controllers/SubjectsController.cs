using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Models;

namespace ReportCardSystem.Controllers
{
    [Authorize]
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Subjects
        public async Task<IActionResult> SubjectIndex()
        {
            var subjects = await _context.Subjects.ToListAsync();
            return View(subjects);
        }

        // GET: Subjects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _context.Subjects
                .FirstOrDefaultAsync(m => m.SubjectId == id);
            if (subject == null) return NotFound();

            return View(subject);
        }

        // GET: Subjects/Create
        public IActionResult CreateSubject()
        {
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubject(Subject subject)
        {
            if (ModelState.IsValid)
            {
                bool isDuplicate = await _context.Subjects
                    .AnyAsync(s => s.Code == subject.Code || s.Name == subject.Name);

                if (isDuplicate)
                {
                    TempData["ErrorMessage"] = "❌ Subject already exists!";
                    return View(subject); // show same form with error
                }

                subject.CreatedAt = DateTime.Now; // auto-set date
                _context.Add(subject);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "🎉 Subject successfully added!";
                return RedirectToAction(nameof(SubjectIndex));
            }

            return View(subject);
        }


        // GET: Subjects/Edit/5
        public async Task<IActionResult> EditSubject(int? id)
        {
            if (id == null) return NotFound();

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();

            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSubject(int id, Subject subject)
        {
            if (id != subject.SubjectId) return NotFound();

            if (ModelState.IsValid)
            {
                // ✅ Duplicate check excluding current subject
                bool isDuplicate = await _context.Subjects
                    .AnyAsync(s => (s.Code == subject.Code || s.Name == subject.Name)
                                && s.SubjectId != subject.SubjectId);

                if (isDuplicate)
                {
                    TempData["ErrorMessage"] = "❌ Subject with same code or name already exists!";
                    return View(subject);
                }

                try
                {
                    _context.Update(subject);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "✅ Subject updated successfully!";
                    return RedirectToAction(nameof(SubjectIndex));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Subjects.Any(e => e.SubjectId == subject.SubjectId))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(subject);
        }


        // POST: Subjects/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(SubjectIndex));
        }
    }
}

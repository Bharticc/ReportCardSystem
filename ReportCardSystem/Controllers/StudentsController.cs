//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using ReportCardSystem.Data;
//using ReportCardSystem.Models;
//using ReportCardSystem.Models.ViewModels;
//using System.Security.Claims;
//using System.Text;

//namespace ReportCardSystem.Controllers
//{
//    public class StudentAuthController : Controller
//    {
//        private readonly AppDbContext _context;

//        public StudentAuthController(AppDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Login page
//        [HttpGet]
//        public IActionResult StudentLogin()
//        {
//            return View();
//        }

//        // POST: Handle login
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> StudentLogin(StudentLoginViewModel model)
//        {
//            if (!ModelState.IsValid) return View(model);

//            var student = await _context.Students
//                .FirstOrDefaultAsync(s => s.RollNo == model.RollNo &&
//                                          (s.FirstName + " " + s.LastName).Trim() == model.Name.Trim());

//            if (student == null)
//            {
//                TempData["ErrorMessage"] = "❌ Invalid Roll No or Name.";
//                return View(model);
//            }

//            // Default password: FirstName + yyyy
//            string defaultPassword = student.FirstName + (student.DOB?.Year.ToString() ?? "0000");

//            // Get user record
//            var user = await _context.Users.FirstOrDefaultAsync(u => u.StudentId == student.StudentId);

//            bool isPasswordValid = false;

//            if (user == null)
//            {
//                // No user record yet, check default password
//                isPasswordValid = model.Password == defaultPassword;
//            }
//            else
//            {
//                string storedPassword = Encoding.UTF8.GetString(user.PasswordHash);
//                isPasswordValid = model.Password == storedPassword;
//            }

//            if (!isPasswordValid)
//            {
//                TempData["ErrorMessage"] = "❌ Invalid Password.";
//                return View(model);
//            }

//            // ✅ Authentication Cookie
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.Name, student.FirstName + " " + student.LastName),
//                new Claim("RollNo", student.RollNo),
//                new Claim("StudentId", student.StudentId.ToString())
//            };

//            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
//            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

//            return RedirectToAction("Student_layout");
//        }

//        // Student Dashboard
//        //[HttpGet]
//        //public IActionResult Dashboard()
//        //{
//        //    return View();
//        //}

//        // Logout
//        public async Task<IActionResult> Logout()
//        {
//            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
//            return RedirectToAction("Login");
//        }

//        // GET: Forgot Password page
//        [HttpGet]
//        public IActionResult ForgotPassword()
//        {
//            return View();
//        }

//        // POST: Update password
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> ForgotPassword(string rollNo, string newPassword)
//        {
//            if (string.IsNullOrEmpty(rollNo) || string.IsNullOrEmpty(newPassword))
//            {
//                TempData["ErrorMessage"] = "❌ Roll No and New Password are required.";
//                return View();
//            }

//            var student = await _context.Students.FirstOrDefaultAsync(s => s.RollNo == rollNo);
//            if (student == null)
//            {
//                TempData["ErrorMessage"] = "❌ Student not found.";
//                return View();
//            }

//            var user = await _context.Users.FirstOrDefaultAsync(u => u.StudentId == student.StudentId);
//            byte[] newPasswordBytes = Encoding.UTF8.GetBytes(newPassword);

//            if (user == null)
//            {
//                user = new User
//                {
//                    StudentId = student.StudentId,
//                    PasswordHash = newPasswordBytes,
//                    Username = student.FirstName + student.LastName,
//                    Role = "Student",
//                    CreatedAt = DateTime.Now
//                };
//                _context.Users.Add(user);
//            }
//            else
//            {
//                user.PasswordHash = newPasswordBytes;
//                _context.Users.Update(user);
//            }

//            await _context.SaveChangesAsync();
//            TempData["SuccessMessage"] = "✅ Password updated successfully.";
//            return RedirectToAction("Login");
//        }
//    }
//} 

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Models;

namespace ReportCardSystem.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> StudentsIndex()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);
        }

        // GET: Students/Details/5
        // public async Task<IActionResult> Details(int? id)
        // {
        //     if (id == null)
        //         return NotFound();
        // 
        //     var student = await _context.Students
        //         .FirstOrDefaultAsync(m => m.StudentId == id);
        // 
        //     if (student == null)
        //         return NotFound();
        // 
        //     return View(student);
        // }

        // GET: Students/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Get last roll no from DB
            var lastStudent = _context.Students
                .OrderByDescending(s => s.StudentId)
                .FirstOrDefault();

            string nextRollNo = "R001"; // default if no student exists

            if (lastStudent != null && !string.IsNullOrEmpty(lastStudent.RollNo))
            {
                // Extract numeric part
                string numericPart = lastStudent.RollNo.Substring(1);
                int number = int.Parse(numericPart);

                if (number < 100) // limit up to R100
                {
                    nextRollNo = "R" + (number + 1).ToString("D3");
                }
                else
                {
                    // Optional: handle case if > 100
                    TempData["ErrorMessage"] = "❌ Roll No. limit reached (R100). Cannot add more students.";
                    return RedirectToAction(nameof(StudentsIndex));
                }
            }

            // Pre-fill Roll No. for the view
            var student = new Student { RollNo = nextRollNo };
            return View(student);
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();

                // store success message
                TempData["SuccessMessage"] = "🎉 Student successfully added!";
                return RedirectToAction(nameof(StudentsIndex)); // redirect to student list
            }

            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(e => e.StudentId == student.StudentId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(StudentsIndex));
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(StudentsIndex));
        }
    }
}





using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Models;
using ReportCardSystem.Models.ViewModels;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    //ADMIN LOGIN (GET)
    [HttpGet]
    public IActionResult Login()
    {
        return View(); // Login.cshtml
    }

    //ADMIN LOGIN (POST)
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username && u.Role == "Admin");

        if (user == null || !VerifyPassword(user, model.Password))
        {
            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }

        // Cookie authentication
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("DashboardIndex", "Dashboard"); // Admin dashboard
    }

    [HttpGet]
    public IActionResult StudentLogin()
    {
        return View(); 
    }

    // STUDENT LOGIN (POST)
    [HttpPost]
    public async Task<IActionResult> StudentLogin(StudentLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var student = await _context.Students.FirstOrDefaultAsync(s => s.RollNo == model.RollNo);

        if (student == null)
        {
            TempData["ErrorMessage"] = "❌ Invalid Roll No.";
            return View(model);
        }

        // Default password is always ContactNo
        if (model.Password != student.ContactNo)
        {
            TempData["ErrorMessage"] = "❌ Invalid Password.";
            return View(model);
        }

        // Authentication cookie
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, student.FirstName + " " + student.LastName),
            new Claim("RollNo", student.RollNo),
            new Claim("StudentId", student.StudentId.ToString()),
            new Claim(ClaimTypes.Role, "Student")
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Dashboard", "StudentDashboard"); // Student dashboard
    }

    // PASSWORD VERIFICATION FOR ADMIN 
    private bool VerifyPassword(User user, string password)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return hash.SequenceEqual(user.PasswordHash);
    }

    //LOGOUT
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login"); // redirect to Admin login by default
    }

    //ACCESS DENIED 
    public IActionResult AccessDenied()
    {
        return View();
    }
}







using ReportCardSystem.Data;
using ReportCardSystem.Models;

namespace ReportCardSystem.Services
{
    
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public User Authenticate(string username, byte[] passwordHash, string role)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash.SequenceEqual(passwordHash) && u.Role == role);
        }
    }
}

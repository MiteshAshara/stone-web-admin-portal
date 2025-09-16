using Microsoft.EntityFrameworkCore;
using Stone_web.Data;
using Stone_web.Models;
using System.Security.Cryptography;
using System.Text;

namespace Stone_web.Services
{
    public interface IAdminService
    {
        Task<AdminUser?> AuthenticateAsync(string username, string password);
        Task<AdminUser?> GetAdminByUsernameAsync(string username);
        Task<AdminUser?> GetAdminByIdAsync(int id);
        Task SeedDefaultAdminAsync();
        Task UpdateLastLoginAsync(int adminId);
    }

    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminUser?> AuthenticateAsync(string username, string password)
        {
            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (admin == null || !VerifyPassword(password, admin.PasswordHash))
            {
                return null;
            }

            await UpdateLastLoginAsync(admin.Id);
            return admin;
        }

        public async Task<AdminUser?> GetAdminByUsernameAsync(string username)
        {
            return await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
        }

        public async Task<AdminUser?> GetAdminByIdAsync(int id)
        {
            return await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
        }

        public async Task SeedDefaultAdminAsync()
        {
            if (!await _context.AdminUsers.AnyAsync())
            {
                var defaultAdmin = new AdminUser
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin@123"),
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AdminUsers.Add(defaultAdmin);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateLastLoginAsync(int adminId)
        {
            var admin = await _context.AdminUsers.FindAsync(adminId);
            if (admin != null)
            {
                admin.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "Stone-web-salt"));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashedInput = HashPassword(password);
            return hashedInput == hashedPassword;
        }
    }
}

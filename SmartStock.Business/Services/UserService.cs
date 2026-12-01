
using Microsoft.EntityFrameworkCore;
using SmartStock.Data.Context;
using SmartStock.Entities.Entities;

namespace SmartStock.Business.Services
{
    public class UserService
    {
        private readonly SmartStockDbContext _context;

        public UserService(SmartStockDbContext context)
        {
            _context = context;
        }

        // Yeni kullanıcı oluşturma
        public async Task<bool> CreateUserAsync(
            string fullName,
            string username,
            string password,
            string? email,
            int roleId)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            bool userExists = await _context.Users
                .AnyAsync(x => x.Username == username);

            if (userExists)
                return false;

            var user = new User
            {
                FullName = fullName.Trim(),
                Username = username.Trim(),
                PasswordHash = PasswordService.HashPassword(password),
                Email = email,
                RoleId = roleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return true;
        }

        // Kullanıcı girişi doğrulama
        public async Task<User?> LoginAsync(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x =>
                    x.Username == username.Trim() &&
                    x.IsActive);

            if (user == null)
                return null;

            bool passwordValid = PasswordService.VerifyPassword(
                password,
                user.PasswordHash);

            return passwordValid ? user : null;
        }
    }
}

using Application.DTOs;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public UserService(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<User?> RegisterUserAsync(UserRegisterDto userRegisterDto)
        {
            // Check if the email already exists
            if (_context.Users.Any(u => u.Email == userRegisterDto.Email))
                return null;

            // Hash the password
            var passwordHash = HashPassword(userRegisterDto.Password);

            var user = new User
            {
                Email = userRegisterDto.Email,
                PasswordHash = passwordHash,
                FirstName = userRegisterDto.FirstName,
                LastName = userRegisterDto.LastName,
                PhoneNumber = userRegisterDto.PhoneNumber,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            var providedPasswordHash = HashPassword(password);

            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            // Always perform hash comparison even if user doesn't exist to prevent timing attacks
            bool isValidLogin = false;

            if (user != null && user.IsActive)
            {
                isValidLogin = (user.PasswordHash == providedPasswordHash);
            }
            else
            {
                // Perform a dummy string comparison to maintain consistent timing
                var dummyHash = "dummy_hash";
                var _ = (dummyHash == providedPasswordHash);
            }

            if (!isValidLogin || user == null || !user.IsActive)
                return null;

            // Update last login time
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            string token = _jwtService.GenerateToken(user);

            return token;
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}

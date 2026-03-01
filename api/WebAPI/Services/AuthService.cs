using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Security;

namespace WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly FoodieFiDbContext _context;
        private readonly IConfiguration _configuration;
        public AuthService(FoodieFiDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<string> LoginUserAsync(LoginDto loginDto)
        {

            // Validate the user credentials
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash, user.PasswordSalt))
            {
                return string.Empty; // Invalid email or password
            }
            
            return GenerateJwtToken(user);
        }

        public async Task RegisterUserAsync(RegisterDto registerDto)
        {

            if (!registerDto.Email.EndsWith("@algebra.hr"))
            {
                throw new ArgumentException("Email must end with '@algebra.hr'.");
            }

            // Check if the user already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
            if (existingUser != null)
            {
                throw new ArgumentException("Email is already registered.");
            }
            // Create a new user
            var passwordSalt = PasswordHashProvider.GetSalt();
            var passwordHash = PasswordHashProvider.GetHash(registerDto.Password, passwordSalt);
            var newUser = new User
            {
                Email = registerDto.Email,
                Username = registerDto.Username,
                Name = registerDto.Name,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt
            };
            // Add the new user to the database
            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();

        }

        private string GenerateJwtToken(User user)
        {
            try
            {
                var secureKey = _configuration["JWT:SecureKey"]!;
                var expiration = int.Parse(_configuration["JWT:Expiration"]!);

                // Generiranje JWT tokena
                var token = JwtTokenProvider.CreateToken(
                    secureKey,
                    expiration,
                    user.Username,
                    user.Email,
                    user.Id
                );

                return token;
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating JWT token", ex);

            }
        }
        private bool VerifyPassword(string dtoPassword, string passwordHash, string passwordSalt)
        {
            var targetHash = PasswordHashProvider.GetHash(dtoPassword, passwordSalt);
            var isValid = targetHash == passwordHash;
            if (!isValid)
            {
                return false; // Password does not match
            }

            return true;
        }
    }
}

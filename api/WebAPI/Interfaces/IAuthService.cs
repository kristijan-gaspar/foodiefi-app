using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;

namespace WebAPI.Interfaces
{
    public interface IAuthService
    {
        public Task RegisterUserAsync(RegisterDto registerDto);
        public Task<string> LoginUserAsync(LoginDto loginDto);
    }
}

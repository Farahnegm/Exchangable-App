
using Exchangable_App.Application.DTOs;
using Exchangable_App.Application.Interfaces;
using Exchangable_App.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Exchangable_App.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IjwtService _jwtService;

        public AuthService(UserManager<User> userManager, IjwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }


        public async Task<string> UserRegister(RegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
               
                Location = dto.Location
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            
            return _jwtService.GenerateToken(user.Id, user.Email);
        }

        public async Task<string> UserLogin(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new Exception("Invalid credentials");

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
                throw new Exception("Invalid credentials");

            
            return _jwtService.GenerateToken(user.Id, user.Email);
        }

    }
}

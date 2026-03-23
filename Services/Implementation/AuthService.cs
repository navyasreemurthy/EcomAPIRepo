using EcommerceAPI.DTOS.Auth;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interface;
using EcommerceAPI.Services.Interfaces;

namespace EcommerceAPI.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly JwtHelper _jwt;

        public AuthService(IUserRepository repo, JwtHelper jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Mobile = dto.Mobile,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                ISActive = true
            };

            await _repo.AddAsync(user);

            return "User Registered Successfully";
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return _jwt.GenerateToken(user);
        }
    }
}

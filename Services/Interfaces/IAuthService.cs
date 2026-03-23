using EcommerceAPI.DTOS.Auth;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IAuthService
    {
      Task<string> RegisterAsync(RegisterDto dto);
       Task<string> LoginAsync(LoginDto dto);
      
    }
}

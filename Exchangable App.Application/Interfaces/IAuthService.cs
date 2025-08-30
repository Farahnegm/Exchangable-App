
using Exchangable_App.Application.DTOs;

namespace Exchangable_App.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> UserRegister(RegisterDto dto);
        Task<string> UserLogin(LoginDto dto);
    }
}

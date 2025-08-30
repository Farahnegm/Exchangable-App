
namespace Exchangable_App.Application.Interfaces
{
    public interface IjwtService
    {
        string GenerateToken(string userId , string Email);
    }
}

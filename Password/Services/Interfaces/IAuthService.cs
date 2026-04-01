using Password.DTOs;
using Password.Models;

namespace Password.Services.Interfaces
{
    public interface IAuthService
    {
        void Register(RegisterDto obj);
        List<User> GetAllUsers();
        User Login(LoginDto obj);
    }
}

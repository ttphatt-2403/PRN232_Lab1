using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultModel?> LoginAsync(string username, string password);

        Task<AuthResultModel?> RefreshTokenAsync(string refreshToken);
    }
}

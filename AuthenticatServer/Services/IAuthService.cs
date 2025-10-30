using AuthenticatServer.Models;

namespace AuthenticatServer.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsyncForInstitution(RegisterModelInstitution register);
        Task<AuthModel> RegisterAsyncForUser(RegisterModelNormalUser register);
        Task<AuthModel> LoginAsync(LoginModel login);
        Task<bool> ActivationAccount(string id);
        Task<bool> LogoutAsync(string userId);

    }

}

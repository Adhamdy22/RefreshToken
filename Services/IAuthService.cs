using RefreshToken.DTOS;

namespace RefreshToken.Services
{
    public interface IAuthService
    {
        Task<AuthDTO> RegisterAsync(RegisterModel model);
        Task<AuthDTO> GetTokenAsync(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);

        Task<AuthDTO> RefreshTokenAsync(string token);


        Task<bool> RevokeTokenAsync(string token);
    }
}

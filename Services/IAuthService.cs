using cook_back.DTOs.UserDtos;
using cook_back.Models;

namespace cook_back.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);

        Task<TokenResponseDTO?> LoginAsync(LoginDTO request);

        Task<TokenResponseDTO?> RefreshTokensAsync(RefreshTokenRequestDTO request);
    }
}

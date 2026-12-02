using PrimeMarketplace.Api.DTO;

namespace PrimeMarketplace.Api.Services;

public interface IAuthService
{
    Task<(bool Success, string Message, int? UserId)> RegisterAsync(RegisterRequestDto dto);
    Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginRequestDto dto);
}

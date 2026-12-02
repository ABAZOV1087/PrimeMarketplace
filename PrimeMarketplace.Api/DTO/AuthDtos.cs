namespace PrimeMarketplace.Api.DTO;

public record RegisterRequestDto(
    string Login,
    string Password,
    string ConfirmPassword
);

public record LoginRequestDto(
    string Login,
    string Password
);

public record AuthResponseDto(
    string Token,
    int UserId,
    string Login,
    string Role
);

namespace OnlineShop.Application.Features.Identity.Commands.Login;

public record AuthResponseDto(
    Guid Id,
    string Email,
    string UserName,
    string Token
);

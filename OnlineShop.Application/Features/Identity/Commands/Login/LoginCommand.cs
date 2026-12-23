using MediatR;

namespace OnlineShop.Application.Features.Identity.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthResponseDto>;

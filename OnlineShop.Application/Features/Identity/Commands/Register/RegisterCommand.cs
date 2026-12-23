using MediatR;
using OnlineShop.Application.Features.Identity.Commands.Login;

namespace OnlineShop.Application.Features.Identity.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string UserName,
    string Password
) : IRequest<AuthResponseDto>;

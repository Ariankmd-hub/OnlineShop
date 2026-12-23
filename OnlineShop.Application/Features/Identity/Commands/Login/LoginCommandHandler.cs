using MediatR;
using Microsoft.AspNetCore.Identity;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Identity;

namespace OnlineShop.Application.Features.Identity.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Email or password is wrong !");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException("Email or password is wrong !");
        }

        var token = await _jwtTokenGenerator.GenerateTokenAsync(user);

        return new AuthResponseDto(
            user.Id,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty,
            token
        );
    }
}

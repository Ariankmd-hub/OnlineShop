using MediatR;
using Microsoft.AspNetCore.Identity;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Identity.Commands.Login;
using OnlineShop.Domain.Identity;

namespace OnlineShop.Application.Features.Identity.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
       
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException("User with this UserName has already signed in .");
        }

     
        var user = new ApplicationUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.UserName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"error in signing : {errors}");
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

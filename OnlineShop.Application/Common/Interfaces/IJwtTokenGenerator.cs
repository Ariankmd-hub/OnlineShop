using OnlineShop.Domain.Identity;

namespace OnlineShop.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    Task<string> GenerateTokenAsync(ApplicationUser user);
}

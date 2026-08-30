using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using University.Application.DTOs.Authentication;
using University.Core.Common;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenGenerator jwtTokenGenerator,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<Result<AuthResponseDto>> Handle(
        LoginCommand request, CancellationToken cancellationToken)
    {
        // Business Rule => User must exist.
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Result.Failure<AuthResponseDto>(
                "Invalid email or password.");

        // Business Rule => User must be active.
        if (!user.IsActive)
            return Result.Failure<AuthResponseDto>(
                "Your account has been deactivated. " +
                "Please contact the administration.");

        // Business Rule => Check if account is locked out.
        if (await _userManager.IsLockedOutAsync(user))
            return Result.Failure<AuthResponseDto>(
                "Your account has been temporarily locked due to multiple " +
                "failed login attempts. Please try again later.");

        // Business Rule => Verify password.
        var result = await _signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
                return Result.Failure<AuthResponseDto>(
                    "Your account has been locked. Please try again in 15 minutes.");

            return Result.Failure<AuthResponseDto>(
                "Invalid email or password.");
        }

        // Generate Token.
        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtTokenGenerator.GenerateToken(user, roles);

        return Result.Success(new AuthResponseDto
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays),
            UserId = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email!,
            Roles = roles
        });
    }
}

using JwtMvcDemo.Models;
using JwtMvcDemo.Repositories;
using Microsoft.AspNetCore.Identity;

namespace JwtMvcDemo.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;
    private readonly JwtTokenService _jwtService;
    private readonly IPasswordHasher<AppUser> _passwordHasher;

    public AuthService(
        IUserRepository repository,
        JwtTokenService jwtService,
        IPasswordHasher<AppUser> passwordHasher)
    {
        _repository = repository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> RegisterAsync(
        string fullName,
        string email,
        string password)
    {
        email = email.Trim().ToLowerInvariant();

        if (await _repository.ExistsByEmailAsync(email))
        {
            return false;
        }

        var user = new AppUser
        {
            FullName = fullName.Trim(),
            Email = email,
            Role = "User"
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, password);

        await _repository.AddAsync(user);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<string?> LoginAsync(
        string email,
        string password)
    {
        email = email.Trim().ToLowerInvariant();

        var user = await _repository
            .GetByEmailAsync(email);

        if (user == null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash =
                _passwordHasher.HashPassword(user, password);

            await _repository.SaveChangesAsync();
        }

        return _jwtService.CreateToken(user);
    }
}
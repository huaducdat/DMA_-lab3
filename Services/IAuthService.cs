namespace JwtMvcDemo.Services;

public interface IAuthService
{
    Task<bool> RegisterAsync(
        string fullName,
        string email,
        string password);

    Task<string?> LoginAsync(
        string email,
        string password);
}
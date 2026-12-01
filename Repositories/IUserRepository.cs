using JwtMvcDemo.Models;

namespace JwtMvcDemo.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email);

    Task<bool> ExistsByEmailAsync(string email);

    Task AddAsync(AppUser user);

    Task SaveChangesAsync();
}
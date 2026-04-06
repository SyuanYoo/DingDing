using DingDing.Domain.Entities;

namespace DingDing.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByAccountAsync(string account);
    Task<IEnumerable<User>> GetAllAsync(int page, int pageSize);
    Task<int> CountAsync();
    Task<Guid> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task UpdateStatusAsync(Guid id, short status);
    Task<bool> AccountExistsAsync(string account);
}

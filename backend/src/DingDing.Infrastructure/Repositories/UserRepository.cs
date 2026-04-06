using Dapper;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Infrastructure.Data;

namespace DingDing.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _db;

    public UserRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        using var conn = _db.Create();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM users WHERE id = @id", new { id });
    }

    public async Task<User?> GetByAccountAsync(string account)
    {
        using var conn = _db.Create();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM users WHERE account = @account", new { account });
    }

    public async Task<IEnumerable<User>> GetAllAsync(int page, int pageSize)
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<User>(
            "SELECT * FROM users ORDER BY created_at DESC LIMIT @pageSize OFFSET @offset",
            new { pageSize, offset = (page - 1) * pageSize });
    }

    public async Task<int> CountAsync()
    {
        using var conn = _db.Create();
        return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM users");
    }

    public async Task<Guid> CreateAsync(User user)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            @"INSERT INTO users (id, account, password_hash, name, email, phone, role, status, created_at)
              VALUES (@Id, @Account, @PasswordHash, @Name, @Email, @Phone, @Role, @Status, @CreatedAt)",
            user);
        return user.Id;
    }

    public async Task UpdateAsync(User user)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            @"UPDATE users SET name = @Name, email = @Email, phone = @Phone, password_hash = @PasswordHash
              WHERE id = @Id",
            user);
    }

    public async Task UpdateStatusAsync(Guid id, short status)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            "UPDATE users SET status = @status WHERE id = @id",
            new { id, status });
    }

    public async Task<bool> AccountExistsAsync(string account)
    {
        using var conn = _db.Create();
        var count = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM users WHERE account = @account", new { account });
        return count > 0;
    }
}

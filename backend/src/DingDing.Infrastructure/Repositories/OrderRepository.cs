using Dapper;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Infrastructure.Data;

namespace DingDing.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DbConnectionFactory _db;

    public OrderRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        using var conn = _db.Create();
        return await conn.QueryFirstOrDefaultAsync<Order>(
            @"SELECT o.*, gb.title AS groupbuy_title, u.name AS user_name
              FROM orders o
              LEFT JOIN group_buys gb ON o.groupbuy_id = gb.id
              LEFT JOIN users u ON o.user_id = u.id
              WHERE o.id = @id",
            new { id });
    }

    public async Task<IEnumerable<Order>> GetByGroupBuyAsync(Guid groupBuyId)
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<Order>(
            @"SELECT o.*, u.name AS user_name
              FROM orders o
              LEFT JOIN users u ON o.user_id = u.id
              WHERE o.groupbuy_id = @groupBuyId
              ORDER BY o.created_at DESC",
            new { groupBuyId });
    }

    public async Task<IEnumerable<Order>> GetByUserAsync(Guid userId)
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<Order>(
            @"SELECT o.*, gb.title AS groupbuy_title
              FROM orders o
              LEFT JOIN group_buys gb ON o.groupbuy_id = gb.id
              WHERE o.user_id = @userId
              ORDER BY o.created_at DESC",
            new { userId });
    }

    public async Task<int> GetActiveQtyByGroupBuyAsync(Guid groupBuyId)
    {
        using var conn = _db.Create();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COALESCE(SUM(qty), 0) FROM orders WHERE groupbuy_id = @groupBuyId AND status = 0",
            new { groupBuyId });
    }

    public async Task<Order?> GetByGroupBuyAndUserAsync(Guid groupBuyId, Guid userId)
    {
        using var conn = _db.Create();
        return await conn.QueryFirstOrDefaultAsync<Order>(
            "SELECT * FROM orders WHERE groupbuy_id = @groupBuyId AND user_id = @userId",
            new { groupBuyId, userId });
    }

    public async Task<Guid> CreateAsync(Order order)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            @"INSERT INTO orders (id, groupbuy_id, user_id, qty, price_snapshot, product_snapshot, note, status, created_at)
              VALUES (@Id, @GroupBuyId, @UserId, @Qty, @PriceSnapshot, @ProductSnapshot, @Note, @Status, @CreatedAt)",
            order);
        return order.Id;
    }

    public async Task UpdateAsync(Order order)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            "UPDATE orders SET qty = @Qty, note = @Note WHERE id = @Id",
            order);
    }

    public async Task CancelAsync(Guid id)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            "UPDATE orders SET status = 1 WHERE id = @id",
            new { id });
    }
}

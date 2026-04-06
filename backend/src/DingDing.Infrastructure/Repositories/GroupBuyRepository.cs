using Dapper;
using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Infrastructure.Data;

namespace DingDing.Infrastructure.Repositories;

public class GroupBuyRepository : IGroupBuyRepository
{
    private readonly DbConnectionFactory _db;

    public GroupBuyRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<GroupBuy?> GetByIdAsync(Guid id)
    {
        using var conn = _db.Create();
        return await conn.QueryFirstOrDefaultAsync<GroupBuy>(
            @"SELECT gb.*, u.name AS creator_name,
                     COALESCE(SUM(CASE WHEN o.status = 0 THEN o.qty ELSE 0 END), 0) AS current_qty
              FROM group_buys gb
              LEFT JOIN users u ON gb.creator_id = u.id
              LEFT JOIN orders o ON gb.id = o.groupbuy_id
              WHERE gb.id = @id
              GROUP BY gb.id, u.name",
            new { id });
    }

    public async Task<PagedResult<GroupBuy>> GetPagedAsync(GroupBuyQueryParams query)
    {
        using var conn = _db.Create();
        var where = "WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            where += " AND (gb.title ILIKE @keyword OR gb.product_name ILIKE @keyword)";
            parameters.Add("keyword", $"%{query.Keyword}%");
        }
        if (query.Status.HasValue)
        {
            where += " AND gb.status = @status";
            parameters.Add("status", query.Status.Value);
        }

        parameters.Add("pageSize", query.PageSize);
        parameters.Add("offset", (query.Page - 1) * query.PageSize);

        var sql = $@"SELECT gb.*, u.name AS creator_name,
                            COALESCE(SUM(CASE WHEN o.status = 0 THEN o.qty ELSE 0 END), 0) AS current_qty
                     FROM group_buys gb
                     LEFT JOIN users u ON gb.creator_id = u.id
                     LEFT JOIN orders o ON gb.id = o.groupbuy_id
                     {where}
                     GROUP BY gb.id, u.name
                     ORDER BY gb.created_at DESC
                     LIMIT @pageSize OFFSET @offset";

        var countSql = $"SELECT COUNT(*) FROM group_buys gb {where}";

        var items = await conn.QueryAsync<GroupBuy>(sql, parameters);
        var total = await conn.ExecuteScalarAsync<int>(countSql, parameters);

        return new PagedResult<GroupBuy>
        {
            Items = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<IEnumerable<GroupBuy>> GetByCreatorAsync(Guid creatorId)
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<GroupBuy>(
            @"SELECT gb.*, COALESCE(SUM(CASE WHEN o.status = 0 THEN o.qty ELSE 0 END), 0) AS current_qty
              FROM group_buys gb
              LEFT JOIN orders o ON gb.id = o.groupbuy_id
              WHERE gb.creator_id = @creatorId
              GROUP BY gb.id
              ORDER BY gb.created_at DESC",
            new { creatorId });
    }

    public async Task<IEnumerable<GroupBuy>> GetActiveAsync()
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<GroupBuy>(
            @"SELECT gb.*, u.name AS creator_name,
                     COALESCE(SUM(CASE WHEN o.status = 0 THEN o.qty ELSE 0 END), 0) AS current_qty
              FROM group_buys gb
              LEFT JOIN users u ON gb.creator_id = u.id
              LEFT JOIN orders o ON gb.id = o.groupbuy_id
              WHERE gb.status = 1
                AND (gb.start_at IS NULL OR gb.start_at <= NOW())
                AND (gb.end_at IS NULL OR gb.end_at > NOW())
              GROUP BY gb.id, u.name
              ORDER BY gb.end_at ASC");
    }

    public async Task<IEnumerable<GroupBuy>> GetClosingSoonAsync(int hours = 24)
    {
        using var conn = _db.Create();
        return await conn.QueryAsync<GroupBuy>(
            @"SELECT gb.*, u.name AS creator_name,
                     COALESCE(SUM(CASE WHEN o.status = 0 THEN o.qty ELSE 0 END), 0) AS current_qty
              FROM group_buys gb
              LEFT JOIN users u ON gb.creator_id = u.id
              LEFT JOIN orders o ON gb.id = o.groupbuy_id
              WHERE gb.status = 1
                AND gb.end_at IS NOT NULL
                AND gb.end_at > NOW()
                AND gb.end_at <= NOW() + INTERVAL '1 hour' * @hours
              GROUP BY gb.id, u.name
              ORDER BY gb.end_at ASC",
            new { hours });
    }

    public async Task<Guid> CreateAsync(GroupBuy groupBuy)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            @"INSERT INTO group_buys (id, creator_id, title, product_name, description, price, max_qty, start_at, end_at, status, created_at)
              VALUES (@Id, @CreatorId, @Title, @ProductName, @Description, @Price, @MaxQty, @StartAt, @EndAt, @Status, @CreatedAt)",
            groupBuy);
        return groupBuy.Id;
    }

    public async Task UpdateAsync(GroupBuy groupBuy)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            @"UPDATE group_buys
              SET title = @Title, description = @Description, max_qty = @MaxQty,
                  start_at = @StartAt, end_at = @EndAt
              WHERE id = @Id",
            groupBuy);
    }

    public async Task UpdateStatusAsync(Guid id, short status)
    {
        using var conn = _db.Create();
        await conn.ExecuteAsync(
            "UPDATE group_buys SET status = @status WHERE id = @id",
            new { id, status });
    }
}

using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.Interfaces;
using DingDing.Domain.Entities;
using DingDing.Domain.Enums;

namespace DingDing.Application.Services;

public class GroupBuyService
{
    private readonly IGroupBuyRepository _groupBuyRepository;

    public GroupBuyService(IGroupBuyRepository groupBuyRepository)
    {
        _groupBuyRepository = groupBuyRepository;
    }

    public async Task<PagedResult<GroupBuyDto>> GetPagedAsync(GroupBuyQueryParams query)
    {
        var result = await _groupBuyRepository.GetPagedAsync(query);
        return new PagedResult<GroupBuyDto>
        {
            Items = result.Items.Select(ToDto),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<GroupBuyDto?> GetByIdAsync(Guid id)
    {
        var gb = await _groupBuyRepository.GetByIdAsync(id);
        return gb == null ? null : ToDto(gb);
    }

    public async Task<(bool Success, string Message, Guid? Id)> CreateAsync(Guid creatorId, CreateGroupBuyRequest request)
    {
        var groupBuy = new GroupBuy
        {
            Id = Guid.NewGuid(),
            CreatorId = creatorId,
            Title = request.Title,
            ProductName = request.ProductName,
            Description = request.Description,
            Price = request.Price,
            MaxQty = request.MaxQty,
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            Status = GroupBuyStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _groupBuyRepository.CreateAsync(groupBuy);
        return (true, "建立成功", id);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Guid id, Guid userId, UpdateGroupBuyRequest request)
    {
        var gb = await _groupBuyRepository.GetByIdAsync(id);
        if (gb == null) return (false, "團購不存在");
        if (gb.CreatorId != userId) return (false, "無權限修改");
        if (gb.Status != GroupBuyStatus.Draft) return (false, "只有草稿狀態可以編輯");

        if (request.Title != null) gb.Title = request.Title;
        if (request.Description != null) gb.Description = request.Description;
        if (request.MaxQty.HasValue) gb.MaxQty = request.MaxQty.Value;
        if (request.StartAt.HasValue) gb.StartAt = request.StartAt;
        if (request.EndAt.HasValue) gb.EndAt = request.EndAt;

        await _groupBuyRepository.UpdateAsync(gb);
        return (true, "更新成功");
    }

    public async Task<(bool Success, string Message)> UpdateStatusAsync(Guid id, Guid userId, bool isAdmin, short status)
    {
        var gb = await _groupBuyRepository.GetByIdAsync(id);
        if (gb == null) return (false, "團購不存在");
        if (!isAdmin && gb.CreatorId != userId) return (false, "無權限修改");

        await _groupBuyRepository.UpdateStatusAsync(id, status);
        return (true, "狀態更新成功");
    }

    private static GroupBuyDto ToDto(GroupBuy gb) => new()
    {
        Id = gb.Id,
        CreatorId = gb.CreatorId,
        CreatorName = gb.CreatorName,
        Title = gb.Title,
        ProductName = gb.ProductName,
        Description = gb.Description,
        Price = gb.Price,
        MaxQty = gb.MaxQty,
        CurrentQty = gb.CurrentQty,
        StartAt = gb.StartAt,
        EndAt = gb.EndAt,
        Status = ((GroupBuyStatus)gb.Status).ToString(),
        CreatedAt = gb.CreatedAt
    };
}

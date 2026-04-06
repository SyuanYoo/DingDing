using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Application.DTOs.User;
using DingDing.Application.Interfaces;

namespace DingDing.Application.Services;

public class AdminService
{
    private readonly IUserRepository _userRepository;
    private readonly IGroupBuyRepository _groupBuyRepository;

    public AdminService(IUserRepository userRepository, IGroupBuyRepository groupBuyRepository)
    {
        _userRepository = userRepository;
        _groupBuyRepository = groupBuyRepository;
    }

    public async Task<PagedResult<UserProfileDto>> GetUsersAsync(int page, int pageSize)
    {
        var users = await _userRepository.GetAllAsync(page, pageSize);
        var total = await _userRepository.CountAsync();
        return new PagedResult<UserProfileDto>
        {
            Items = users.Select(u => new UserProfileDto
            {
                Id = u.Id,
                Account = u.Account,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role.ToString(),
                CreatedAt = u.CreatedAt
            }),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<(bool Success, string Message)> UpdateUserStatusAsync(Guid userId, short status)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return (false, "使用者不存在");
        await _userRepository.UpdateStatusAsync(userId, status);
        return (true, "狀態更新成功");
    }

    public async Task<PagedResult<GroupBuyDto>> GetGroupBuysAsync(GroupBuyQueryParams query)
    {
        var result = await _groupBuyRepository.GetPagedAsync(query);
        return new PagedResult<GroupBuyDto>
        {
            Items = result.Items.Select(gb => new GroupBuyDto
            {
                Id = gb.Id,
                CreatorId = gb.CreatorId,
                CreatorName = gb.CreatorName,
                Title = gb.Title,
                ProductName = gb.ProductName,
                Price = gb.Price,
                MaxQty = gb.MaxQty,
                CurrentQty = gb.CurrentQty,
                StartAt = gb.StartAt,
                EndAt = gb.EndAt,
                Status = gb.Status.ToString(),
                CreatedAt = gb.CreatedAt
            }),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<(bool Success, string Message)> UpdateGroupBuyStatusAsync(Guid groupBuyId, short status)
    {
        var gb = await _groupBuyRepository.GetByIdAsync(groupBuyId);
        if (gb == null) return (false, "團購不存在");
        await _groupBuyRepository.UpdateStatusAsync(groupBuyId, status);
        return (true, "狀態更新成功");
    }
}

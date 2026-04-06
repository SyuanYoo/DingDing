using DingDing.Application.Common;
using DingDing.Application.DTOs.GroupBuy;
using DingDing.Domain.Entities;

namespace DingDing.Application.Interfaces;

public interface IGroupBuyRepository
{
    Task<GroupBuy?> GetByIdAsync(Guid id);
    Task<PagedResult<GroupBuy>> GetPagedAsync(GroupBuyQueryParams query);
    Task<IEnumerable<GroupBuy>> GetByCreatorAsync(Guid creatorId);
    Task<IEnumerable<GroupBuy>> GetActiveAsync();
    Task<IEnumerable<GroupBuy>> GetClosingSoonAsync(int hours = 24);
    Task<Guid> CreateAsync(GroupBuy groupBuy);
    Task UpdateAsync(GroupBuy groupBuy);
    Task UpdateStatusAsync(Guid id, short status);
}

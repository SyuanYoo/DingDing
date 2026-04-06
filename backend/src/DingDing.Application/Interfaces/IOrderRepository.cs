using DingDing.Domain.Entities;

namespace DingDing.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetByGroupBuyAsync(Guid groupBuyId);
    Task<IEnumerable<Order>> GetByUserAsync(Guid userId);
    Task<int> GetActiveQtyByGroupBuyAsync(Guid groupBuyId);
    Task<Order?> GetByGroupBuyAndUserAsync(Guid groupBuyId, Guid userId);
    Task<Guid> CreateAsync(Order order);
    Task UpdateAsync(Order order);
    Task CancelAsync(Guid id);
}

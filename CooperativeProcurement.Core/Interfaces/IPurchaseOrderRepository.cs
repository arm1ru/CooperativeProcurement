using CooperativeProcurement.Core.Models;
namespace CooperativeProcurement.Core.Interfaces;
/// <summary>Контракт хранилища заказов.</summary>
public interface IPurchaseOrderRepository
{
    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PurchaseOrder> CreateAsync(PurchaseOrder order, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

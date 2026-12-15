using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
namespace CooperativeProcurement.Core.Services;
/// <summary>Бизнес-операции над заказами.</summary>
public sealed class PurchaseOrderService(IPurchaseOrderRepository repository)
{
    private readonly IPurchaseOrderRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    /// <summary>Возвращает все заказы.</summary>
    public Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default) => _repository.GetAllAsync(ct);
    /// <summary>Находит заказ по идентификатору.</summary>
    public Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default) => _repository.GetByIdAsync(id, ct);
    /// <summary>Создает заказ после проверки входных данных.</summary>
    public async Task<PurchaseOrder> CreateOrderAsync(string supplierName, List<OrderItem> items, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(supplierName)) throw new ArgumentException("Не указано имя поставщика.", nameof(supplierName));
        if (items is null || items.Count == 0 || items.Any(item => item is null || !item.IsValid())) throw new ArgumentException("Список товаров пуст или содержит некорректные позиции.", nameof(items));
        var order = new PurchaseOrder { SupplierName = supplierName.Trim(), Items = items, Status = OrderStatus.Draft };
        return await _repository.CreateAsync(order, ct);
    }
    /// <summary>Изменяет статус существующего заказа.</summary>
    public async Task<bool> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status));
        var order = await _repository.GetByIdAsync(id, ct);
        if (order is null) return false;
        order.Status = status;
        return await _repository.UpdateAsync(order, ct);
    }
    /// <summary>Удаляет заказ.</summary>
    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default) => _repository.DeleteAsync(id, ct);
    /// <summary>Считает сумму всех заказов.</summary>
    public async Task<decimal> GetTotalAsync(CancellationToken ct = default) => (await _repository.GetAllAsync(ct)).Sum(order => order.TotalAmount);
}

namespace CooperativeProcurement.Core.Models;
/// <summary>Заказ на закупку у поставщика.</summary>
public sealed class PurchaseOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string SupplierName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();
    public OrderStatus Status { get; set; } = OrderStatus.Draft;
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
    /// <summary>Проверяет корректность заказа и всех его позиций.</summary>
    public bool IsValid() => !string.IsNullOrWhiteSpace(SupplierName) && Items.Count > 0 && Items.All(item => item.IsValid());
}

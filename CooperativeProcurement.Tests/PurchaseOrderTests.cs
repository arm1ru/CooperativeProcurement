using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Services;
using FluentAssertions;
using Moq;
using Xunit;
namespace CooperativeProcurement.Tests;

public class PurchaseOrderTests
{
    [Fact] public void TotalAmount_SumsAllItems() { var order = new PurchaseOrder { Items = new() { new() { Name = "Milk", Quantity = 10, UnitPrice = 85.5m }, new() { Name = "Bread", Quantity = 20, UnitPrice = 45m } } }; order.TotalAmount.Should().Be(1755m); }
    [Fact] public void IsValid_ValidOrder_ReturnsTrue() { new PurchaseOrder { SupplierName = "Supplier", Items = new() { new() { Name = "Milk", Quantity = 1, UnitPrice = 10m } } }.IsValid().Should().BeTrue(); }
    [Fact] public void IsValid_EmptyItems_ReturnsFalse() { new PurchaseOrder { SupplierName = "Supplier" }.IsValid().Should().BeFalse(); }
    [Fact] public void OrderItem_NegativeQuantity_IsInvalid() { new OrderItem { Name = "Milk", Quantity = -1, UnitPrice = 5m }.IsValid().Should().BeFalse(); }
}
public class PurchaseOrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_ValidData_CallsRepository()
    {
        var mock = new Mock<IPurchaseOrderRepository>();
        mock.Setup(x => x.CreateAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>())).ReturnsAsync((PurchaseOrder p, CancellationToken _) => p);
        var service = new PurchaseOrderService(mock.Object);
        var result = await service.CreateOrderAsync("ООО Ромашка", new() { new() { Name = "Молоко", Quantity = 2, UnitPrice = 50m } });
        result.SupplierName.Should().Be("ООО Ромашка");
        mock.Verify(x => x.CreateAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Once);
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateOrderAsync_EmptySupplier_Throws(string name)
    {
        var mock = new Mock<IPurchaseOrderRepository>(); var service = new PurchaseOrderService(mock.Object);
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(name, new() { new() { Name = "Milk", Quantity = 1, UnitPrice = 1m } }));
        mock.Verify(x => x.CreateAsync(It.IsAny<PurchaseOrder>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact]
    public async Task UpdateStatusAsync_MissingOrder_ReturnsFalse()
    {
        var mock = new Mock<IPurchaseOrderRepository>(); mock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((PurchaseOrder?)null);
        (await new PurchaseOrderService(mock.Object).UpdateStatusAsync(Guid.NewGuid(), OrderStatus.Received)).Should().BeFalse();
    }
}

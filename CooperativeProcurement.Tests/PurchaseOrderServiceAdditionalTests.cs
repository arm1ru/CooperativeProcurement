
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using Xunit;

namespace CooperativeProcurement.Tests;

public class PurchaseOrderServiceAdditionalTests
{
    private sealed class FakeRepository : IPurchaseOrderRepository
    {
        public List<PurchaseOrder> Orders { get; } = new();

        public Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(
            CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<PurchaseOrder>>(Orders.ToList());

        public Task<PurchaseOrder?> GetByIdAsync(
            Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(Orders.FirstOrDefault(x => x.Id == id));

        public Task<PurchaseOrder> CreateAsync(
            PurchaseOrder order, CancellationToken cancellationToken = default)
        {
            Orders.Add(order);
            return Task.FromResult(order);
        }

        public Task<bool> UpdateAsync(
            PurchaseOrder order, CancellationToken cancellationToken = default)
        {
            var index = Orders.FindIndex(x => x.Id == order.Id);
            if (index < 0) return Task.FromResult(false);
            Orders[index] = order;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(
            Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(Orders.RemoveAll(x => x.Id == id) > 0);
    }

    [Fact]
    public async Task CreateOrderAsync_ValidData_TrimsSupplierName()
    {
        var repository = new FakeRepository();
        var service = new PurchaseOrderService(repository);

        var order = await service.CreateOrderAsync(
            "  Ромашка  ",
            new List<OrderItem>
            {
                new() { Name = "Молоко", Quantity = 2, UnitPrice = 50 }
            });

        Assert.Equal("Ромашка", order.SupplierName);
        Assert.Single(repository.Orders);
    }

    [Fact]
    public async Task CreateOrderAsync_EmptySupplierName_ThrowsException()
    {
        var service = new PurchaseOrderService(new FakeRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateOrderAsync(" ", new List<OrderItem>
            {
                new() { Name = "Молоко", Quantity = 1, UnitPrice = 50 }
            }));
    }

    [Fact]
    public async Task CreateOrderAsync_NullItems_ThrowsException()
    {
        var service = new PurchaseOrderService(new FakeRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateOrderAsync("Ромашка", null!));
    }

    [Fact]
    public async Task CreateOrderAsync_InvalidItem_ThrowsException()
    {
        var service = new PurchaseOrderService(new FakeRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateOrderAsync("Ромашка", new List<OrderItem>
            {
                new() { Name = "", Quantity = 1, UnitPrice = 50 }
            }));
    }

    [Fact]
    public async Task UpdateStatusAsync_InvalidStatus_ThrowsException()
    {
        var service = new PurchaseOrderService(new FakeRepository());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.UpdateStatusAsync(Guid.NewGuid(), (OrderStatus)999));
    }

    [Fact]
    public async Task UpdateStatusAsync_MissingOrder_ReturnsFalse()
    {
        var service = new PurchaseOrderService(new FakeRepository());

        var result = await service.UpdateStatusAsync(
            Guid.NewGuid(), OrderStatus.Submitted);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingOrder_ReturnsTrue()
    {
        var repository = new FakeRepository();
        var order = new PurchaseOrder();
        repository.Orders.Add(order);

        var service = new PurchaseOrderService(repository);

        var result = await service.DeleteAsync(order.Id);

        Assert.True(result);
    }

    [Fact]
    public async Task GetTotalAsync_ReturnsSumOfOrders()
    {
        var repository = new FakeRepository();
        repository.Orders.Add(new PurchaseOrder
        {
            Items = new List<OrderItem>
            {
                new() { Name = "Молоко", Quantity = 2, UnitPrice = 50 }
            }
        });

        var service = new PurchaseOrderService(repository);

        var result = await service.GetTotalAsync();

        Assert.Equal(100m, result);
    }
}


using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Infrastructure.Repositories;
using Xunit;

namespace CooperativeProcurement.Tests;

public class JsonPurchaseOrderRepositoryTests
{
    private static string CreateTempPath()
    {
        return Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());
    }

    [Fact]
    public async Task GetAllAsync_EmptyStorage_ReturnsEmptyList()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());

        var result = await repository.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAsync_SavesOrder()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());
        var order = new PurchaseOrder { SupplierName = "ООО Ромашка" };

        var result = await repository.CreateAsync(order);

        Assert.Equal(order.Id, result.Id);
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ExistingOrder_ReturnsOrder()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());
        var order = new PurchaseOrder { SupplierName = "ООО Ромашка" };
        await repository.CreateAsync(order);

        var result = await repository.GetByIdAsync(order.Id);

        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_MissingOrder_ReturnsNull()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingOrder_ReturnsTrue()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());
        var order = new PurchaseOrder { SupplierName = "Старое название" };
        await repository.CreateAsync(order);

        order.SupplierName = "Новое название";
        var result = await repository.UpdateAsync(order);

        Assert.True(result);
        Assert.Equal("Новое название",
            (await repository.GetByIdAsync(order.Id))!.SupplierName);
    }

    [Fact]
    public async Task UpdateAsync_MissingOrder_ReturnsFalse()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());
        var order = new PurchaseOrder();

        var result = await repository.UpdateAsync(order);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingOrder_ReturnsTrue()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());
        var order = new PurchaseOrder();
        await repository.CreateAsync(order);

        var result = await repository.DeleteAsync(order.Id);

        Assert.True(result);
        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingOrder_ReturnsFalse()
    {
        var repository = new JsonPurchaseOrderRepository(CreateTempPath());

        var result = await repository.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
    }
}


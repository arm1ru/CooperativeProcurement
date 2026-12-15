
using System.Text.Json;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Infrastructure.Repositories;

/// <summary>Хранилище заказов в JSON-файле.</summary>
public sealed class JsonPurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>Создаёт репозиторий заказов.</summary>
    /// <param name="basePath">Базовый путь хранения данных.</param>
    public JsonPurchaseOrderRepository(string basePath)
    {
        this._filePath = Path.Combine(basePath, "Data", "orders.json");
    }

    private async Task<List<PurchaseOrder>> ReadAsync(CancellationToken ct)
    {
        if (!File.Exists(this._filePath))
        {
            return new List<PurchaseOrder>();
        }

        await using var stream = File.OpenRead(this._filePath);
        return await JsonSerializer.DeserializeAsync<List<PurchaseOrder>>(stream, Options, ct)
            ?? new List<PurchaseOrder>();
    }

    private async Task SaveAsync(List<PurchaseOrder> orders, CancellationToken ct)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(this._filePath)!);
        await using var stream = File.Create(this._filePath);
        await JsonSerializer.SerializeAsync(stream, orders, Options, ct);
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await this._gate.WaitAsync(cancellationToken);
        try
        {
            return await this.ReadAsync(cancellationToken);
        }
        finally
        {
            this._gate.Release();
        }
    }

    public async Task<PurchaseOrder?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var all = await this.GetAllAsync(cancellationToken);
        return all.FirstOrDefault(x => x.Id == id);
    }

    public async Task<PurchaseOrder> CreateAsync(
        PurchaseOrder order,
        CancellationToken cancellationToken = default)
    {
        await this._gate.WaitAsync(cancellationToken);
        try
        {
            var all = await this.ReadAsync(cancellationToken);
            all.Add(order);
            await this.SaveAsync(all, cancellationToken);
            return order;
        }
        finally
        {
            this._gate.Release();
        }
    }

    public async Task<bool> UpdateAsync(
        PurchaseOrder order,
        CancellationToken cancellationToken = default)
    {
        await this._gate.WaitAsync(cancellationToken);
        try
        {
            var all = await this.ReadAsync(cancellationToken);
            var index = all.FindIndex(x => x.Id == order.Id);

            if (index < 0)
            {
                return false;
            }

            all[index] = order;
            await this.SaveAsync(all, cancellationToken);
            return true;
        }
        finally
        {
            this._gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await this._gate.WaitAsync(cancellationToken);
        try
        {
            var all = await this.ReadAsync(cancellationToken);
            var removed = all.RemoveAll(x => x.Id == id) > 0;

            if (removed)
            {
                await this.SaveAsync(all, cancellationToken);
            }

            return removed;
        }
        finally
        {
            this._gate.Release();
        }
    }
}

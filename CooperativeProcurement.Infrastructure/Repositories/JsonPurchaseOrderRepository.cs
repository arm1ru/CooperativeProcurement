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
    public JsonPurchaseOrderRepository(string basePath)
    {
        _filePath = Path.Combine(basePath, "Data", "orders.json");
    }
    private async Task<List<PurchaseOrder>> ReadAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath)) return new List<PurchaseOrder>();
        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<PurchaseOrder>>(stream, Options, ct) ?? new List<PurchaseOrder>();
    }
    private async Task SaveAsync(List<PurchaseOrder> orders, CancellationToken ct)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, orders, Options, ct);
    }
    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken cancellationToken = default)
    { await _gate.WaitAsync(cancellationToken); try { return await ReadAsync(cancellationToken); } finally { _gate.Release(); } }
    public async Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    { var all = await GetAllAsync(cancellationToken); return all.FirstOrDefault(x => x.Id == id); }
    public async Task<PurchaseOrder> CreateAsync(PurchaseOrder order, CancellationToken cancellationToken = default)
    { await _gate.WaitAsync(cancellationToken); try { var all = await ReadAsync(cancellationToken); all.Add(order); await SaveAsync(all, cancellationToken); return order; } finally { _gate.Release(); } }
    public async Task<bool> UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default)
    { await _gate.WaitAsync(cancellationToken); try { var all = await ReadAsync(cancellationToken); var i = all.FindIndex(x => x.Id == order.Id); if (i < 0) return false; all[i] = order; await SaveAsync(all, cancellationToken); return true; } finally { _gate.Release(); } }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    { await _gate.WaitAsync(cancellationToken); try { var all = await ReadAsync(cancellationToken); var removed = all.RemoveAll(x => x.Id == id) > 0; if (removed) await SaveAsync(all, cancellationToken); return removed; } finally { _gate.Release(); } }
}

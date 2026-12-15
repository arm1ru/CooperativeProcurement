using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace CooperativeProcurement.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PurchaseOrdersController(PurchaseOrderService service) : ControllerBase
{
    /// <summary>Получает все заказы.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => this.Ok(await service.GetAllAsync(ct));

    /// <summary>Получает заказ по ID.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await service.GetByIdAsync(id, ct);
        return order is null ? this.NotFound() : this.Ok(order);
    }

    /// <summary>Создает заказ.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        try
        {
            var order = await service.CreateOrderAsync(request.supplierName, request.items, ct);
            return this.CreatedAtAction(nameof(this.GetById), new { id = order.Id }, order);
        }
        catch (ArgumentException ex)
        {
            return this.BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>Изменяет статус заказа.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        try
        {
            return await service.UpdateStatusAsync(id, request.status, ct) ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return this.BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>Удаляет заказ.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => await service.DeleteAsync(id, ct) ? this.NoContent() : this.NotFound();

    /// <summary>Возвращает сумму всех заказов.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpGet("total")]
    public async Task<IActionResult> GetTotal(CancellationToken ct) => this.Ok(new { total = await service.GetTotalAsync(ct) });
}

public sealed record CreateOrderRequest(string supplierName, List<OrderItem> items);
public sealed record UpdateStatusRequest(OrderStatus status);

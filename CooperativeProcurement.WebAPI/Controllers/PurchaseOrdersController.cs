using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using Microsoft.AspNetCore.Mvc;
namespace CooperativeProcurement.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public sealed class PurchaseOrdersController(PurchaseOrderService service) : ControllerBase
{
    /// <summary>Получает все заказы.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(ct));
    /// <summary>Получает заказ по ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    { var order = await service.GetByIdAsync(id, ct); return order is null ? NotFound() : Ok(order); }
    /// <summary>Создает заказ.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    { try { var order = await service.CreateOrderAsync(request.SupplierName, request.Items, ct); return CreatedAtAction(nameof(GetById), new { id = order.Id }, order); } catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); } }
    /// <summary>Изменяет статус заказа.</summary>
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    { try { return await service.UpdateStatusAsync(id, request.Status, ct) ? NoContent() : NotFound(); } catch (ArgumentOutOfRangeException ex) { return BadRequest(new { error = ex.Message }); } }
    /// <summary>Удаляет заказ.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    /// <summary>Возвращает сумму всех заказов.</summary>
    [HttpGet("total")]
    public async Task<IActionResult> GetTotal(CancellationToken ct) => Ok(new { total = await service.GetTotalAsync(ct) });
}
public sealed record CreateOrderRequest(string SupplierName, List<OrderItem> Items);
public sealed record UpdateStatusRequest(OrderStatus Status);

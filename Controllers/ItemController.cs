using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MRP.Storage;
using MRP.Domain.Entities;
using MRP.Domain.Valueobject;

namespace MRP.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ItemController : ControllerBase
{
    private readonly AppDbContext _context;

    public ItemController(AppDbContext context) => _context = context;

    /// <summary>
    /// Получить все элементы.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemResponseDto>>> GetItems()
    {
        var items = await _context.Item.ToListAsync();
        var result = new List<ItemResponseDto>();

        foreach (var item in items)
        {
            var calculatedCost = await CalculateItemCost(item.ItemId);
            result.Add(new ItemResponseDto
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                CurrentQuantity = item.CurrentQuantity,
                PurchasePrice = item.PurchasePrice,
                CalculatedCost = calculatedCost
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Получить элемент по идентификатору.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ItemResponseDto>> GetItem(int id)
    {
        var item = await _context.Item.FindAsync(id);
        if (item == null)
            return NotFound();

        var calculatedCost = await CalculateItemCost(id);

        return Ok(new ItemResponseDto
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            CurrentQuantity = item.CurrentQuantity,
            PurchasePrice = item.PurchasePrice,
            CalculatedCost = calculatedCost
        });
    }

    /// <summary>
    /// Создать новый элемент.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ItemResponseDto>> PostItem([FromBody] ItemCreateDto dto)
    {
        var item = new Item
        {
            ItemName = dto.ItemName,
            PurchasePrice = dto.PurchasePrice,
            CurrentQuantity = 0
        };

        _context.Item.Add(item);
        await _context.SaveChangesAsync();

        return Ok(new ItemResponseDto
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName,
            CurrentQuantity = item.CurrentQuantity,
            PurchasePrice = item.PurchasePrice,
            CalculatedCost = 0
        });
    }

    /// <summary>
    /// Обновить существующий элемент.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutItem(int id, [FromBody] ItemCreateDto dto)
    {
        var item = await _context.Item.FindAsync(id);
        if (item == null)
            return NotFound();

        item.ItemName = dto.ItemName;
        item.PurchasePrice = dto.PurchasePrice;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удалить элемент (каскадно удаляются все связи BOM).
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.Item.FindAsync(id);
        if (item == null)
            return NotFound();

        _context.Item.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Рассчитать себестоимость элемента на основе цен компонентов.
    /// </summary>
    private async Task<decimal> CalculateItemCost(int itemId)
    {
        var components = await _context.Bom
            .Where(b => b.ParentId == itemId)
            .Include(b => b.Component)
            .ToListAsync();

        if (!components.Any())
            return 0;

        decimal totalCost = 0;
        foreach (var bom in components)
        {
            var componentCost = await CalculateItemCost(bom.ComponentId);
            var componentPrice = bom.Component.PurchasePrice > 0 ? bom.Component.PurchasePrice : componentCost;
            totalCost += componentPrice * bom.Quantity;
        }

        return totalCost;
    }
}

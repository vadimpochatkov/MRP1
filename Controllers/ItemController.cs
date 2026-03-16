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
    /// <returns>Список всех элементов.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemResponseDto>>> GetItems()
    {
        var items = await _context.Item
            .Select(i => new ItemResponseDto
            {
                ItemId = i.ItemId,
                ItemName = i.ItemName
            })
            .ToListAsync();

        return Ok(items);
    }

    /// <summary>
    /// Получить элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор элемента (ItemId).</param>
    /// <returns>Элемент или 404.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ItemResponseDto>> GetItem(int id)
    {
        var item = await _context.Item
            .Where(i => i.ItemId == id)
            .Select(i => new ItemResponseDto
            {
                ItemId = i.ItemId,
                ItemName = i.ItemName
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    /// <summary>
    /// Создать новый элемент.
    /// </summary>
    /// <param name="dto">Данные для создания (JSON в теле запроса).</param>
    /// <returns>Созданный элемент.</returns>
    [HttpPost]
    public async Task<ActionResult<ItemResponseDto>> PostItem([FromQuery] ItemCreateDto dto)
    {
        var item = new Item { ItemName = dto.ItemName };
        _context.Item.Add(item);
        await _context.SaveChangesAsync();

        var response = new ItemResponseDto
        {
            ItemId = item.ItemId,
            ItemName = item.ItemName
        };

        return CreatedAtAction(nameof(GetItem), new { id = response.ItemId }, response);
    }

    /// <summary>
    /// Обновить существующий элемент.
    /// </summary>
    /// <param name="id">Идентификатор элемента.</param>
    /// <param name="dto">Новые данные (JSON в теле запроса).</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutItem(int id, [FromQuery] ItemCreateDto dto)
    {
        var item = await _context.Item.FindAsync(id);
        if (item == null)
            return NotFound();

        item.ItemName = dto.ItemName;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удалить элемент, если он не используется в структуре сборки.
    /// </summary>
    /// <param name="id">Идентификатор элемента.</param>
    /// <returns>204 No Content или 400/404.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.Item.FindAsync(id);
        if (item == null)
            return NotFound();

        bool isUsed = await _context.Bom.AnyAsync(b => b.ParentId == id || b.ComponentId == id);
        if (isUsed)
            return BadRequest("Элемент используется в структуре сборки и не может быть удалён.");

        _context.Item.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
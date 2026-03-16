using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MRP.Storage;
using MRP.Domain.Entities;
using MRP.Domain.Valueobject;

namespace MRP.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BomController : ControllerBase
{
    private readonly AppDbContext _context;

    public BomController(AppDbContext context) => _context = context;

    /// <summary>
    /// Получить все связи BOM.
    /// </summary>
    /// <returns>Список всех связей.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BomResponseDto>>> GetBoms()
    {
        var boms = await _context.Bom
            .Include(b => b.Parent)
            .Include(b => b.Component)
            .Select(b => new BomResponseDto
            {
                BomId = b.BomId,
                ParentId = b.ParentId,
                ParentName = b.Parent != null ? b.Parent.ItemName : null,
                ComponentId = b.ComponentId,
                ComponentName = b.Component.ItemName,
                Quantity = b.Quantity
            })
            .ToListAsync();

        return Ok(boms);
    }

    /// <summary>
    /// Получить конкретную связь BOM по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор связи (BomId).</param>
    /// <returns>Связь BOM или 404.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<BomResponseDto>> GetBom(int id)
    {
        var bom = await _context.Bom
            .Include(b => b.Parent)
            .Include(b => b.Component)
            .Where(b => b.BomId == id)
            .Select(b => new BomResponseDto
            {
                BomId = b.BomId,
                ParentId = b.ParentId,
                ParentName = b.Parent != null ? b.Parent.ItemName : null,
                ComponentId = b.ComponentId,
                ComponentName = b.Component.ItemName,
                Quantity = b.Quantity
            })
            .FirstOrDefaultAsync();

        if (bom == null)
            return NotFound();

        return Ok(bom);
    }

    /// <summary>
    /// Создать новую связь в структуре сборки.
    /// </summary>
    /// <param name="dto">Данные для создания (JSON в теле запроса).</param>
    /// <returns>Созданная связь.</returns>
    [HttpPost]
    public async Task<ActionResult<BomResponseDto>> PostBom([FromQuery] BomCreateDto dto)
    {
        // Проверка существования компонента
        var component = await _context.Item.FindAsync(dto.ComponentId);
        if (component == null)
            return BadRequest("Компонент с указанным ID не существует.");

        // Если указан родитель, проверяем его существование
        if (dto.ParentId.HasValue)
        {
            var parent = await _context.Item.FindAsync(dto.ParentId.Value);
            if (parent == null)
                return BadRequest("Родительский элемент с указанным ID не существует.");
        }

        var bom = new Bom
        {
            ParentId = dto.ParentId,
            ComponentId = dto.ComponentId,
            Quantity = dto.Quantity
        };

        _context.Bom.Add(bom);
        await _context.SaveChangesAsync();

        // Загружаем навигационные свойства для ответа
        await _context.Entry(bom).Reference(b => b.Parent).LoadAsync();
        await _context.Entry(bom).Reference(b => b.Component).LoadAsync();

        var response = new BomResponseDto
        {
            BomId = bom.BomId,
            ParentId = bom.ParentId,
            ParentName = bom.Parent?.ItemName,
            ComponentId = bom.ComponentId,
            ComponentName = bom.Component.ItemName,
            Quantity = bom.Quantity
        };

        return CreatedAtAction(nameof(GetBom), new { id = response.BomId }, response);
    }

    /// <summary>
    /// Обновить существующую связь BOM.
    /// </summary>
    /// <param name="id">Идентификатор связи.</param>
    /// <param name="dto">Новые данные (JSON в теле запроса).</param>
    /// <returns>204 No Content или 400/404.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBom(int id, [FromQuery] BomCreateDto dto)
    {
        var bom = await _context.Bom.FindAsync(id);
        if (bom == null)
            return NotFound();

        // Проверка существования компонента
        if (!await _context.Item.AnyAsync(i => i.ItemId == dto.ComponentId))
            return BadRequest("Компонент с указанным ID не существует.");

        if (dto.ParentId.HasValue && !await _context.Item.AnyAsync(i => i.ItemId == dto.ParentId))
            return BadRequest("Родительский элемент с указанным ID не существует.");

        bom.ParentId = dto.ParentId;
        bom.ComponentId = dto.ComponentId;
        bom.Quantity = dto.Quantity;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удалить связь BOM.
    /// </summary>
    /// <param name="id">Идентификатор связи.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBom(int id)
    {
        var bom = await _context.Bom.FindAsync(id);
        if (bom == null)
            return NotFound();

        _context.Bom.Remove(bom);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
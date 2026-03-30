namespace MRP.Domain.Entities;

/// <summary>
/// Складская операция (приход, расход, корректировка).
/// </summary>
public class WarehouseOperation
{
    public int OperationId { get; set; }
    public int ItemId { get; set; }
    public string OperationType { get; set; } = "Income"; // храним как строку в БД
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public Item Item { get; set; } = null!;
}

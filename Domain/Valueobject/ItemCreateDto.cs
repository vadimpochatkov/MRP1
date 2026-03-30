namespace MRP.Domain.Valueobject;

public class ItemCreateDto
{
    public string ItemName { get; set; } = null!;
    public decimal PurchasePrice { get; set; } // учётная цена (опционально при создании)
}
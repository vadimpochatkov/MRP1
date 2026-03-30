namespace MRP.Domain.Valueobject;

public class ItemResponseDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;
    public decimal CurrentQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal CalculatedCost { get; set; } // расчётная себестоимость (сумма цен компонентов)
}
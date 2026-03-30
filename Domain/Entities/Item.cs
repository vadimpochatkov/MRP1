namespace MRP.Domain.Entities;

public class Item
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;
    public int CurrentQuantity { get; set; } // текущий остаток на складе (целое число)
    public decimal PurchasePrice { get; set; }   // учётная цена (средняя/последняя закупка)

    // Навигационные свойства
    public ICollection<Bom> ParentBoms { get; set; } = new List<Bom>();   // где этот элемент является родителем
    public ICollection<Bom> ComponentBoms { get; set; } = new List<Bom>(); // где этот элемент является компонентом
    public ICollection<StockBatch> StockBatches { get; set; } = new List<StockBatch>(); // партии на складе
    public ICollection<WarehouseOperation> Operations { get; set; } = new List<WarehouseOperation>();
}
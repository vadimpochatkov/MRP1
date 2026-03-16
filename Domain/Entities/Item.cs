namespace MRP.Domain.Entities;

public class Item
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = null!;

    // Навигационные свойства
    public ICollection<Bom> ParentBoms { get; set; } = new List<Bom>();   // где этот элемент является родителем
    public ICollection<Bom> ComponentBoms { get; set; } = new List<Bom>(); // где этот элемент является компонентом
}
using Microsoft.EntityFrameworkCore;
using MRP.Domain.Entities;

namespace MRP.Storage;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Item> Item { get; set; }
    public DbSet<Bom> Bom { get; set; }
    public DbSet<StockBatch> StockBatches { get; set; }
    public DbSet<WarehouseOperation> WarehouseOperations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Связь Bom -> Parent (многие к одному)
        modelBuilder.Entity<Bom>()
            .HasOne(b => b.Parent)
            .WithMany(i => i.ParentBoms)
            .HasForeignKey(b => b.ParentId)
            .OnDelete(DeleteBehavior.Cascade); // каскадное удаление

        // Связь Bom -> Component (многие к одному)
        modelBuilder.Entity<Bom>()
            .HasOne(b => b.Component)
            .WithMany(i => i.ComponentBoms)
            .HasForeignKey(b => b.ComponentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Конфигурация StockBatch
        modelBuilder.Entity<StockBatch>()
            .HasKey(sb => sb.StockBatchId);

        modelBuilder.Entity<StockBatch>()
            .HasOne(sb => sb.Item)
            .WithMany(i => i.StockBatches)
            .HasForeignKey(sb => sb.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // Конфигурация WarehouseOperation
        modelBuilder.Entity<WarehouseOperation>()
            .HasKey(wo => wo.OperationId);

        modelBuilder.Entity<WarehouseOperation>()
            .HasOne(wo => wo.Item)
            .WithMany(i => i.Operations)
            .HasForeignKey(wo => wo.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
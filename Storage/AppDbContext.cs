using Microsoft.EntityFrameworkCore;
using MRP.Domain.Entities;

namespace MRP.Storage;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Item> Item{ get; set; }
    public DbSet<Bom> Bom { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Связь Bom -> Parent (многие к одному)
        modelBuilder.Entity<Bom>()
            .HasOne(b => b.Parent)
            .WithMany(i => i.ParentBoms)
            .HasForeignKey(b => b.ParentId)
            .OnDelete(DeleteBehavior.Restrict); // запрещаем каскадное удаление

        // Связь Bom -> Component (многие к одному)
        modelBuilder.Entity<Bom>()
            .HasOne(b => b.Component)
            .WithMany(i => i.ComponentBoms)
            .HasForeignKey(b => b.ComponentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
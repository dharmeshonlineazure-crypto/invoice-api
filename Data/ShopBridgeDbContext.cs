using InvoiceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApi.Data;

public class ShopBridgeDbContext : DbContext
{
    public ShopBridgeDbContext(DbContextOptions<ShopBridgeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoices");
            entity.HasKey(e => e.InvoiceID);
            entity.Property(e => e.InvoiceID).HasColumnName("InvoiceID");
            entity.Property(e => e.CustomerName).HasColumnName("CustomerName").HasMaxLength(100).IsUnicode(false);
            entity.HasMany(e => e.Items)
                .WithOne(e => e.Invoice)
                .HasForeignKey(e => e.InvoiceID);
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.ToTable("InvoiceItems");
            entity.HasKey(e => e.ItemID);
            entity.Property(e => e.ItemID).HasColumnName("ItemID");
            entity.Property(e => e.InvoiceID).HasColumnName("InvoiceID");
            entity.Property(e => e.Name).HasColumnName("Name").HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Price).HasColumnName("Price").HasPrecision(10, 2);
        });
    }
}

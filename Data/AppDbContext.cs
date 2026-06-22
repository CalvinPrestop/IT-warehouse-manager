using IT_Warehouse_stock.Models.Assets;
using IT_Warehouse_stock.Models.Categories;
using IT_Warehouse_stock.Models.Locations;
using IT_Warehouse_stock.Models.PurchaseOrders;
using IT_Warehouse_stock.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace IT_Warehouse_stock.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // =======================================
    // ✅ Database Tables
    // =======================================
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetHistory> AssetHistories => Set<AssetHistory>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =======================================
        // ✅ Assets Table
        // Stores PCs, scanners, printers, kiosks, spare parts, etc.
        // =======================================
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.ToTable("Assets");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.AssetTag).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SerialNumber).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.AssignedTo).HasMaxLength(200);

            // ✅ Job/order number this asset is reserved for
            entity.Property(e => e.JobNumber).HasMaxLength(100);

            // ✅ Notes about the asset
            entity.Property(e => e.Notes).HasMaxLength(1000);
        });

        // =======================================
        // ✅ Asset History Table
        // Stores every movement/change made to an asset
        // =======================================
        modelBuilder.Entity<AssetHistory>(entity =>
        {
            entity.ToTable("AssetHistories");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.OldValue).HasMaxLength(500);
            entity.Property(e => e.NewValue).HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1000);
        });

        // =======================================
        // ✅ Categories Table
        // Example: PC, Scanner, Printer, Kiosk, Monitor
        // =======================================
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // =======================================
        // ✅ Locations Table
        // Example: Warehouse, Workshop, Office, Repair Room
        // =======================================
        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("Locations");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // =======================================
        // ✅ Users Table
        // Later used for login/admin users
        // =======================================
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        // =======================================
        // ✅ Purchase Orders Table
        // Stores incoming ordered stock
        // Example: Order 26001 - 50 Dell PCs
        // =======================================
        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.ToTable("PurchaseOrders");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.OrderedBy).HasMaxLength(200);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(1000);

            // ✅ One purchase order can contain multiple items
            entity.HasMany(e => e.Items)
                .WithOne(e => e.PurchaseOrder)
                .HasForeignKey(e => e.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // =======================================
        // ✅ Purchase Order Items Table
        // Stores the products inside an incoming order
        // =======================================
        modelBuilder.Entity<PurchaseOrderItem>(entity =>
        {
            entity.ToTable("PurchaseOrderItems");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(150);
            entity.Property(e => e.Notes).HasMaxLength(1000);
        });
    }
}
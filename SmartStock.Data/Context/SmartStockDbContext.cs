
using Microsoft.EntityFrameworkCore;
using SmartStock.Entities.Entities;

namespace SmartStock.Data.Context
{
    public class SmartStockDbContext : DbContext
    {
        public SmartStockDbContext(
            DbContextOptions<SmartStockDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetails => Set<PurchaseOrderDetail>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tablo ve Primary Key tanımlamaları
            modelBuilder.Entity<Role>().ToTable("Roles").HasKey(x => x.RoleId);
            modelBuilder.Entity<User>().ToTable("Users").HasKey(x => x.UserId);
            modelBuilder.Entity<Category>().ToTable("Categories").HasKey(x => x.CategoryId);
            modelBuilder.Entity<Product>().ToTable("Products").HasKey(x => x.ProductId);
            modelBuilder.Entity<Warehouse>().ToTable("Warehouses").HasKey(x => x.WarehouseId);
            modelBuilder.Entity<Supplier>().ToTable("Suppliers").HasKey(x => x.SupplierId);
            modelBuilder.Entity<PurchaseOrder>().ToTable("PurchaseOrders").HasKey(x => x.PurchaseOrderId);
            modelBuilder.Entity<PurchaseOrderDetail>().ToTable("PurchaseOrderDetails").HasKey(x => x.DetailId);
            modelBuilder.Entity<StockMovement>().ToTable("StockMovements").HasKey(x => x.MovementId);

            // Unique alanlar
            modelBuilder.Entity<Role>()
                .HasIndex(x => x.RoleName).IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(x => x.CategoryName).IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(x => x.ProductCode).IsUnique();

            modelBuilder.Entity<PurchaseOrder>()
                .HasIndex(x => x.OrderNumber).IsUnique();

            // User - Role ilişkisi
            modelBuilder.Entity<User>()
                .HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category - Product ilişkisi
            modelBuilder.Entity<Product>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supplier - PurchaseOrder ilişkisi
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(x => x.Supplier)
                .WithMany(x => x.PurchaseOrders)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Warehouse - PurchaseOrder ilişkisi
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - PurchaseOrder ilişkisi
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(x => x.Creator)
                .WithMany()
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseOrder - PurchaseOrderDetail ilişkisi
            modelBuilder.Entity<PurchaseOrderDetail>()
                .HasOne(x => x.PurchaseOrder)
                .WithMany(x => x.Details)
                .HasForeignKey(x => x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - PurchaseOrderDetail ilişkisi
            modelBuilder.Entity<PurchaseOrderDetail>()
                .HasOne(x => x.Product)
                .WithMany(x => x.PurchaseOrderDetails)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - StockMovement ilişkisi
            modelBuilder.Entity<StockMovement>()
                .HasOne(x => x.Product)
                .WithMany(x => x.StockMovements)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Warehouse - StockMovement ilişkisi
            modelBuilder.Entity<StockMovement>()
                .HasOne(x => x.Warehouse)
                .WithMany(x => x.StockMovements)
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - StockMovement ilişkisi
            modelBuilder.Entity<StockMovement>()
                .HasOne(x => x.Creator)
                .WithMany()
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Role yapılandırması
            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(x => x.RoleName).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(250);
            });

            // User yapılandırması
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Username).HasMaxLength(50).IsRequired();
                entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(100);
                entity.Property(x => x.IsActive).HasDefaultValue(true);
                entity.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
            });

            // Category yapılandırması
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(x => x.CategoryName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(250);
                entity.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // Product yapılandırması
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(x => x.ProductCode).HasMaxLength(50).IsRequired();
                entity.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();

                entity.Property(x => x.PurchasePrice)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0);

                entity.Property(x => x.SalePrice)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0);

                entity.Property(x => x.MinimumStock)
                    .HasDefaultValue(0);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSDATETIME()");
            });

            // Warehouse yapılandırması
            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.Property(x => x.WarehouseName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Address).HasMaxLength(250);
                entity.Property(x => x.Description).HasMaxLength(250);
                entity.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // Supplier yapılandırması
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.Property(x => x.SupplierName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.ContactPerson).HasMaxLength(100);
                entity.Property(x => x.Phone).HasMaxLength(20);
                entity.Property(x => x.Email).HasMaxLength(100);
                entity.Property(x => x.Address).HasMaxLength(250);
                entity.Property(x => x.TaxNumber).HasMaxLength(30);
                entity.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
                entity.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // PurchaseOrder yapılandırması
            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Status)
                    .HasMaxLength(30)
                    .IsRequired()
                    .HasDefaultValue("Pending");

                entity.Property(x => x.TotalAmount)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0);

                entity.Property(x => x.Description).HasMaxLength(500);
                entity.Property(x => x.OrderDate).HasDefaultValueSql("SYSDATETIME()");
            });

            // PurchaseOrderDetail yapılandırması
            modelBuilder.Entity<PurchaseOrderDetail>(entity =>
            {
                entity.Property(x => x.ReceivedQuantity)
                    .HasDefaultValue(0);

                entity.Property(x => x.UnitPrice)
                    .HasPrecision(18, 2);
            });

            // StockMovement yapılandırması
            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.Property(x => x.MovementType).HasMaxLength(30).IsRequired();
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
                entity.Property(x => x.ReferenceNumber).HasMaxLength(50);
                entity.Property(x => x.Description).HasMaxLength(500);
                entity.Property(x => x.MovementDate).HasDefaultValueSql("SYSDATETIME()");
            });
        }
    }
}

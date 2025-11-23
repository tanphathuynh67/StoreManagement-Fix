using Microsoft.EntityFrameworkCore;

namespace StoreManagement.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Inventory> Inventories { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Promotion> Promotions { get; set; }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<User> Users { get; set; }

        // NOTE:
        //  - Connection string and provider MUST be configured in Program.cs (or via DI).
        //  - We intentionally do NOT override OnConfiguring here to avoid
        //    embedding secrets or conflicting configuration sources.

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Keep DB mappings and precision configuration here.
            // (Copy any custom configuration you already had.)
            modelBuilder.UseCollation("utf8mb4_0900_ai_ci").HasCharSet("utf8mb4");

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryId);
                entity.ToTable("categories");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.CategoryName).HasMaxLength(100).HasColumnName("category_name");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);
                entity.ToTable("customers");
                entity.Property(e => e.CustomerId).HasColumnName("customer_id");
                entity.Property(e => e.Name).HasMaxLength(100).HasColumnName("name");
                entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
                entity.Property(e => e.Email).HasMaxLength(100).HasColumnName("email");
                entity.Property(e => e.Address).HasColumnType("text").HasColumnName("address");
                entity.Property(e => e.CreatedAt).HasColumnType("timestamp").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
            });

            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasKey(e => e.InventoryId);
                entity.ToTable("inventory");
                entity.Property(e => e.InventoryId).HasColumnName("inventory_id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.Quantity).HasDefaultValue(0).HasColumnName("quantity");
                entity.Property(e => e.UpdatedAt).HasColumnType("timestamp").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("updated_at");

                entity.HasOne(d => d.Product)
                      .WithOne(p => p.Inventory)
                      .HasForeignKey<Inventory>(d => d.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.ToTable("products");
                // if your DB has a unique index on barcode, keep it:
                entity.HasIndex(e => e.Barcode).IsUnique();
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.ProductName).HasMaxLength(100).HasColumnName("product_name");
                entity.Property(e => e.Barcode).HasMaxLength(50).HasColumnName("barcode");
                entity.Property(e => e.Price).HasPrecision(10, 2).HasColumnName("price");
                entity.Property(e => e.Unit).HasMaxLength(20).HasColumnName("unit").HasDefaultValue("pcs");
                entity.Property(e => e.CreatedAt).HasColumnType("timestamp").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.SupplierId).HasColumnName("supplier_id");

                entity.HasOne(d => d.Category).WithMany(c => c.Products).HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.Supplier).WithMany(s => s.Products).HasForeignKey(d => d.SupplierId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.OrderId);
                entity.ToTable("orders");
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.CustomerId).HasColumnName("customer_id");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PromoId).HasColumnName("promo_id");
                entity.Property(e => e.OrderDate).HasColumnType("timestamp").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("order_date");
                entity.Property(e => e.Status).HasColumnType("varchar(50)").HasDefaultValue("pending").HasColumnName("status");
                entity.Property(e => e.TotalAmount).HasPrecision(10, 2).HasColumnName("total_amount");
                entity.Property(e => e.DiscountAmount).HasPrecision(10, 2).HasColumnName("discount_amount");

                entity.HasOne(d => d.Customer).WithMany(c => c.Orders).HasForeignKey(d => d.CustomerId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.User).WithMany(u => u.Orders).HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.OrderItemId);
                entity.ToTable("order_items");
                entity.Property(e => e.OrderItemId).HasColumnName("order_item_id");
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.Price).HasPrecision(10, 2).HasColumnName("price");
                entity.Property(e => e.Subtotal).HasPrecision(10, 2).HasColumnName("subtotal");

                entity.HasOne(d => d.Order).WithMany(o => o.Items).HasForeignKey(d => d.OrderId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(d => d.Product).WithMany(p => p.OrderItems).HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.ToTable("payments");
                entity.Property(e => e.PaymentId).HasColumnName("payment_id");
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.Amount).HasPrecision(10, 2).HasColumnName("amount");
                entity.Property(e => e.PaymentMethod).HasColumnType("varchar(50)").HasDefaultValue("cash").HasColumnName("payment_method");
                entity.Property(e => e.PaymentDate).HasColumnType("timestamp").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("payment_date");

                entity.HasOne(d => d.Order).WithOne(o => o.Payment).HasForeignKey<Payment>(d => d.OrderId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Promotion>(entity =>
            {
                entity.HasKey(e => e.PromoId);
                entity.ToTable("promotions");
                entity.HasIndex(e => e.PromoCode).IsUnique();
                entity.Property(e => e.PromoId).HasColumnName("promo_id");
                entity.Property(e => e.PromoCode).HasMaxLength(50).HasColumnName("promo_code");
                entity.Property(e => e.Description).HasMaxLength(255).HasColumnName("description");
                entity.Property(e => e.DiscountType).HasColumnName("discount_type");
                entity.Property(e => e.DiscountValue).HasPrecision(10, 2).HasColumnName("discount_value");
                entity.Property(e => e.MinOrderAmount).HasPrecision(10, 2).HasColumnName("min_order_amount").HasDefaultValue(0m);
                entity.Property(e => e.StartDate).HasColumnName("start_date");
                entity.Property(e => e.EndDate).HasColumnName("end_date");
                entity.Property(e => e.Status).HasColumnName("status").HasDefaultValue("active");
                entity.Property(e => e.UsageLimit).HasColumnName("usage_limit").HasDefaultValue(0);
                entity.Property(e => e.UsedCount).HasColumnName("used_count").HasDefaultValue(0);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.SupplierId);
                entity.ToTable("suppliers");
                entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
                entity.Property(e => e.Name).HasMaxLength(100).HasColumnName("name");
                entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
                entity.Property(e => e.Email).HasMaxLength(100).HasColumnName("email");
                entity.Property(e => e.Address).HasColumnType("text").HasColumnName("address");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.ToTable("users");
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Username).HasMaxLength(50).HasColumnName("username");
                entity.Property(e => e.PasswordHash).HasMaxLength(255).HasColumnName("password");
                entity.Property(e => e.FullName).HasMaxLength(100).HasColumnName("full_name");
                entity.Property(e => e.Role).HasColumnType("varchar(50)").HasDefaultValue("staff").HasColumnName("role");
                entity.Property(e => e.CreatedAt).HasColumnType("timestamp").HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

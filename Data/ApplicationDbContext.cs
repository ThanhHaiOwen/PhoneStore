using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Models;

namespace PhoneStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Subcategory> Subcategories { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; } = null!;
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; } = null!;
        public DbSet<InventoryReceipt> InventoryReceipts { get; set; } = null!;
        public DbSet<InventoryReceiptItem> InventoryReceiptItems { get; set; } = null!;
        public DbSet<InventoryAttachment> InventoryAttachments { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<PhoneStore.Models.Voucher> Vouchers { get; set; } = null!;
        public DbSet<PhoneStore.Models.UserVoucher> UserVouchers { get; set; } = null!;
        public DbSet<PhoneStore.Models.VoucherRedemption> VoucherRedemptions { get; set; } = null!;
        public DbSet<PageViewLog> PageViewLogs { get; set; } = null!;
        public DbSet<PhoneStore.Models.ActivityLog> ActivityLogs { get; set; }
        public DbSet<LuckyWheelSpin> LuckyWheelSpins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for SQL Server
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountApplied)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InventoryReceipt>()
                .Property(ir => ir.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseOrder>()
                .Property(po => po.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PhoneStore.Models.VoucherRedemption>()
                .Property(vr => vr.DiscountApplied)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PhoneStore.Models.Voucher>()
                .Property(v => v.DiscountValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PhoneStore.Models.Voucher>()
                .Property(v => v.MinOrderTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InventoryReceiptItem>()
                .Property(iri => iri.UnitCost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseOrderItem>()
                .Property(poi => poi.UnitCost)
                .HasPrecision(18, 2);

            // Configure relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Subcategory)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SubcategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subcategory>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Subcategories)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhoneStore.Models.Voucher>()
                .HasIndex(v => v.Code)
                .IsUnique();

            modelBuilder.Entity<PhoneStore.Models.UserVoucher>()
                .HasOne(uv => uv.Voucher)
                .WithMany(v => v.UserVouchers)
                .HasForeignKey(uv => uv.VoucherId);

            modelBuilder.Entity<PhoneStore.Models.VoucherRedemption>()
                .HasOne(vr => vr.UserVoucher)
                .WithMany(uv => uv.Redemptions)
                .HasForeignKey(vr => vr.UserVoucherId);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Categories (Main categories)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Điện thoại", Description = "Điện thoại di động", ImageUrl = "/images/categories/phones.jpg" },
                new Category { Id = 2, Name = "Máy tính bảng", Description = "Máy tính bảng", ImageUrl = "/images/categories/tablets.jpg" },
                new Category { Id = 3, Name = "Phụ kiện", Description = "Phụ kiện điện thoại và máy tính bảng", ImageUrl = "/images/categories/accessories.jpg" }
            );

            // Seed Subcategories
            modelBuilder.Entity<Subcategory>().HasData(
                // Điện thoại subcategories
                new Subcategory { Id = 1, Name = "iPhone", Description = "Điện thoại iPhone", CategoryId = 1, ImageUrl = "/images/subcategories/iphone.jpg" },
                new Subcategory { Id = 2, Name = "Samsung", Description = "Điện thoại Samsung", CategoryId = 1, ImageUrl = "/images/subcategories/samsung.jpg" },
                new Subcategory { Id = 3, Name = "Xiaomi", Description = "Điện thoại Xiaomi", CategoryId = 1, ImageUrl = "/images/subcategories/xiaomi.jpg" },
                new Subcategory { Id = 4, Name = "OPPO", Description = "Điện thoại OPPO", CategoryId = 1, ImageUrl = "/images/subcategories/oppo.jpg" },
                
                // Máy tính bảng subcategories
                new Subcategory { Id = 5, Name = "iPad", Description = "Máy tính bảng Apple iPad", CategoryId = 2, ImageUrl = "/images/subcategories/ipad.jpg" },
                new Subcategory { Id = 6, Name = "Samsung Tablet", Description = "Máy tính bảng Samsung", CategoryId = 2, ImageUrl = "/images/subcategories/samsung-tablet.jpg" },
                new Subcategory { Id = 7, Name = "Xiaomi Tablet", Description = "Máy tính bảng Xiaomi", CategoryId = 2, ImageUrl = "/images/subcategories/xiaomi-tablet.jpg" },
                
                // Phụ kiện subcategories
                new Subcategory { Id = 8, Name = "Sạc", Description = "Sạc điện thoại và máy tính bảng", CategoryId = 3, ImageUrl = "/images/subcategories/charger.jpg" },
                new Subcategory { Id = 9, Name = "Tai nghe", Description = "Tai nghe và loa", CategoryId = 3, ImageUrl = "/images/subcategories/headphones.jpg" },
                new Subcategory { Id = 10, Name = "Sạc dự phòng", Description = "Pin sạc dự phòng", CategoryId = 3, ImageUrl = "/images/subcategories/powerbank.jpg" },
                new Subcategory { Id = 11, Name = "Ốp lưng", Description = "Ốp lưng điện thoại", CategoryId = 3, ImageUrl = "/images/subcategories/case.jpg" }
            );

            // Seed Products with new structure
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "iPhone 15 Pro Max",
                    Description = "iPhone 15 Pro Max với chip A17 Pro mạnh mẽ, camera 48MP, màn hình 6.7 inch Super Retina XDR",
                    Price = 29990000,
                    ImageUrl = "/images/products/iphone-15-pro-max.jpg",
                    Brand = "Apple",
                    Model = "iPhone 15 Pro Max",
                    Color = "Titan tự nhiên",
                    Storage = "256GB",
                    RAM = "8GB",
                    Screen = "6.7 inch Super Retina XDR",
                    Camera = "48MP + 12MP + 12MP",
                    Battery = "4441mAh",
                    Processor = "A17 Pro",
                    StockQuantity = 50,
                    IsFeatured = true,
                    CategoryId = 1,
                    SubcategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "Samsung Galaxy S24 Ultra với S Pen tích hợp, camera 200MP, màn hình 6.8 inch Dynamic AMOLED 2X",
                    Price = 27990000,
                    ImageUrl = "/images/products/samsung-galaxy-s24-ultra.jpg",
                    Brand = "Samsung",
                    Model = "Galaxy S24 Ultra",
                    Color = "Titanium Gray",
                    Storage = "512GB",
                    RAM = "12GB",
                    Screen = "6.8 inch Dynamic AMOLED 2X",
                    Camera = "200MP + 12MP + 50MP + 10MP",
                    Battery = "5000mAh",
                    Processor = "Snapdragon 8 Gen 3",
                    StockQuantity = 45,
                    IsFeatured = true,
                    CategoryId = 1,
                    SubcategoryId = 2
                },
                new Product
                {
                    Id = 3,
                    Name = "Xiaomi 14 Ultra",
                    Description = "Xiaomi 14 Ultra với camera Leica, màn hình 6.73 inch AMOLED, chip Snapdragon 8 Gen 3",
                    Price = 19990000,
                    ImageUrl = "/images/products/xiaomi-14-ultra.jpg",
                    Brand = "Xiaomi",
                    Model = "14 Ultra",
                    Color = "Black",
                    Storage = "512GB",
                    RAM = "16GB",
                    Screen = "6.73 inch AMOLED",
                    Camera = "50MP + 50MP + 50MP + 50MP",
                    Battery = "5000mAh",
                    Processor = "Snapdragon 8 Gen 3",
                    StockQuantity = 30,
                    IsFeatured = false,
                    CategoryId = 1,
                    SubcategoryId = 3
                },
                new Product
                {
                    Id = 4,
                    Name = "OPPO Find X7 Ultra",
                    Description = "OPPO Find X7 Ultra với camera Hasselblad, màn hình 6.82 inch AMOLED, chip MediaTek Dimensity 9300",
                    Price = 18990000,
                    ImageUrl = "/images/products/oppo-find-x7-ultra.jpg",
                    Brand = "OPPO",
                    Model = "Find X7 Ultra",
                    Color = "Blue",
                    Storage = "512GB",
                    RAM = "16GB",
                    Screen = "6.82 inch AMOLED",
                    Camera = "50MP + 50MP + 50MP + 50MP",
                    Battery = "5000mAh",
                    Processor = "MediaTek Dimensity 9300",
                    StockQuantity = 25,
                    IsFeatured = false,
                    CategoryId = 1,
                    SubcategoryId = 4
                },
                new Product
                {
                    Id = 5,
                    Name = "iPhone 15",
                    Description = "iPhone 15 với chip A16 Bionic, camera 48MP, màn hình 6.1 inch Super Retina XDR",
                    Price = 19990000,
                    ImageUrl = "/images/products/iphone-15.jpg",
                    Brand = "Apple",
                    Model = "iPhone 15",
                    Color = "Blue",
                    Storage = "128GB",
                    RAM = "6GB",
                    Screen = "6.1 inch Super Retina XDR",
                    Camera = "48MP + 12MP",
                    Battery = "3349mAh",
                    Processor = "A16 Bionic",
                    StockQuantity = 60,
                    IsFeatured = false,
                    CategoryId = 1,
                    SubcategoryId = 1
                },
                new Product
                {
                    Id = 6,
                    Name = "iPad Pro 12.9 inch",
                    Description = "iPad Pro 12.9 inch với chip M2, màn hình Liquid Retina XDR, hỗ trợ Apple Pencil",
                    Price = 35990000,
                    ImageUrl = "/images/products/ipad-pro-12-9.jpg",
                    Brand = "Apple",
                    Model = "iPad Pro 12.9 inch",
                    Color = "Space Gray",
                    Storage = "256GB",
                    RAM = "8GB",
                    Screen = "12.9 inch Liquid Retina XDR",
                    Camera = "12MP + 10MP",
                    Battery = "10758mAh",
                    Processor = "M2",
                    StockQuantity = 20,
                    IsFeatured = true,
                    CategoryId = 2,
                    SubcategoryId = 5
                },
                new Product
                {
                    Id = 7,
                    Name = "Samsung Galaxy Tab S9 Ultra",
                    Description = "Samsung Galaxy Tab S9 Ultra với màn hình 14.6 inch, S Pen tích hợp, chip Snapdragon 8 Gen 2",
                    Price = 25990000,
                    ImageUrl = "/images/products/samsung-galaxy-tab-s9-ultra.jpg",
                    Brand = "Samsung",
                    Model = "Galaxy Tab S9 Ultra",
                    Color = "Graphite",
                    Storage = "256GB",
                    RAM = "12GB",
                    Screen = "14.6 inch Dynamic AMOLED 2X",
                    Camera = "13MP + 8MP + 8MP",
                    Battery = "11200mAh",
                    Processor = "Snapdragon 8 Gen 2",
                    StockQuantity = 15,
                    IsFeatured = false,
                    CategoryId = 2,
                    SubcategoryId = 6
                },
                new Product
                {
                    Id = 8,
                    Name = "Sạc nhanh 20W",
                    Description = "Sạc nhanh 20W tương thích với iPhone và các thiết bị khác",
                    Price = 590000,
                    ImageUrl = "/images/products/charger-20w.jpg",
                    Brand = "Apple",
                    Model = "20W USB-C Power Adapter",
                    Color = "White",
                    Storage = null,
                    RAM = null,
                    Screen = null,
                    Camera = null,
                    Battery = null,
                    Processor = null,
                    StockQuantity = 100,
                    IsFeatured = false,
                    CategoryId = 3,
                    SubcategoryId = 8
                },
                new Product
                {
                    Id = 9,
                    Name = "AirPods Pro 2",
                    Description = "AirPods Pro 2 với chống ồn chủ động, âm thanh không gian, chống nước IPX4",
                    Price = 5990000,
                    ImageUrl = "/images/products/airpods-pro-2.jpg",
                    Brand = "Apple",
                    Model = "AirPods Pro 2",
                    Color = "White",
                    Storage = null,
                    RAM = null,
                    Screen = null,
                    Camera = null,
                    Battery = "6 giờ",
                    Processor = null,
                    StockQuantity = 80,
                    IsFeatured = true,
                    CategoryId = 3,
                    SubcategoryId = 9
                },
                new Product
                {
                    Id = 10,
                    Name = "Sạc dự phòng 10000mAh",
                    Description = "Sạc dự phòng 10000mAh với công nghệ sạc nhanh, thiết kế nhỏ gọn",
                    Price = 890000,
                    ImageUrl = "/images/products/powerbank-10000mah.jpg",
                    Brand = "Anker",
                    Model = "PowerCore 10000",
                    Color = "Black",
                    Storage = null,
                    RAM = null,
                    Screen = null,
                    Camera = null,
                    Battery = "10000mAh",
                    Processor = null,
                    StockQuantity = 120,
                    IsFeatured = false,
                    CategoryId = 3,
                    SubcategoryId = 10
                }
            );

            // Seed Vouchers
            modelBuilder.Entity<Voucher>().HasData(
                new Voucher
                {
                    Id = 1,
                    Code = "SALE50K",
                    Type = VoucherType.FixedAmount,
                    DiscountValue = 50000,
                    MinOrderTotal = 500000,
                    StartDate = DateTime.Now.Date,
                    EndDate = DateTime.Now.Date.AddMonths(1),
                    GlobalUsageLimit = 100,
                    PerUserUsageLimit = 1,
                    IsActive = true,
                    UsedCount = 0
                },
                new Voucher
                {
                    Id = 2,
                    Code = "GIAM10PHANTRAM",
                    Type = VoucherType.Percent,
                    DiscountValue = 10,
                    MinOrderTotal = 1000000,
                    StartDate = DateTime.Now.Date,
                    EndDate = DateTime.Now.Date.AddMonths(2),
                    GlobalUsageLimit = 200,
                    PerUserUsageLimit = 2,
                    IsActive = true,
                    UsedCount = 0
                }
            );
        }
    }
} 
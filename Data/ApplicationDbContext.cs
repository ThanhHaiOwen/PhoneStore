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

            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.ShippingFee).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.DiscountApplied).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<InventoryReceipt>().Property(ir => ir.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<PurchaseOrder>().Property(po => po.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<PhoneStore.Models.VoucherRedemption>().Property(vr => vr.DiscountApplied).HasPrecision(18, 2);
            modelBuilder.Entity<PhoneStore.Models.Voucher>().Property(v => v.DiscountValue).HasPrecision(18, 2);
            modelBuilder.Entity<PhoneStore.Models.Voucher>().Property(v => v.MinOrderTotal).HasPrecision(18, 2);
            modelBuilder.Entity<InventoryReceiptItem>().Property(iri => iri.UnitCost).HasPrecision(18, 2);
            modelBuilder.Entity<PurchaseOrderItem>().Property(poi => poi.UnitCost).HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Subcategory).WithMany(s => s.Products)
                .HasForeignKey(p => p.SubcategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subcategory>()
                .HasOne(s => s.Category).WithMany(c => c.Subcategories)
                .HasForeignKey(s => s.CategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product).WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order).WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product).WithMany()
                .HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhoneStore.Models.Voucher>().HasIndex(v => v.Code).IsUnique();

            modelBuilder.Entity<PhoneStore.Models.UserVoucher>()
                .HasOne(uv => uv.Voucher).WithMany(v => v.UserVouchers)
                .HasForeignKey(uv => uv.VoucherId);

            modelBuilder.Entity<PhoneStore.Models.VoucherRedemption>()
                .HasOne(vr => vr.UserVoucher).WithMany(uv => uv.Redemptions)
                .HasForeignKey(vr => vr.UserVoucherId);

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // 6 Danh mục chuẩn hệ sinh thái Apple (ảnh PNG tách nền trong suốt)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "iPhone", Description = "iPhone chính hãng VN/A bảo hành Apple 12 tháng", ImageUrl = "/images/products/clean/iphone-16-pro-max.png" },
                new Category { Id = 2, Name = "Mac", Description = "MacBook Air, MacBook Pro, iMac chip Apple Silicon chính hãng", ImageUrl = "/images/products/clean/macbook-air-m3.png" },
                new Category { Id = 3, Name = "iPad", Description = "iPad Pro M4, iPad Air M2 chính hãng Apple", ImageUrl = "/images/products/clean/ipad-air-m2.png" },
                new Category { Id = 4, Name = "Watch", Description = "Apple Watch Series 10, Ultra 2 chính hãng VN/A", ImageUrl = "/images/products/clean/apple-watch-s10.png" },
                new Category { Id = 5, Name = "Tai nghe, Loa", Description = "AirPods Pro 2, AirPods 4, AirPods Max chính hãng Apple", ImageUrl = "/images/products/clean/airpods-pro-2.png" },
                new Category { Id = 6, Name = "Phụ kiện", Description = "Sạc nhanh USB-C, Ốp lưng MagSafe chính hãng Apple", ImageUrl = "/images/products/clean/magsafe-silicone-case.png" }
            );

            // 15 Dòng sản phẩm (Subcategories) chuẩn Apple
            modelBuilder.Entity<Subcategory>().HasData(
                new Subcategory { Id = 1, Name = "iPhone 16 Series", Description = "iPhone 16 Pro Max, 16 Pro, 16 Plus, 16", CategoryId = 1, ImageUrl = "/images/products/clean/iphone-16-pro-max.png" },
                new Subcategory { Id = 2, Name = "iPhone 15 Series", Description = "iPhone 15 Pro Max, 15 Plus, 15", CategoryId = 1, ImageUrl = "/images/products/clean/iphone-15-pro-max.png" },
                new Subcategory { Id = 3, Name = "iPhone 14 Series", Description = "iPhone 14 Pro Max, 14 Pro, 14", CategoryId = 1, ImageUrl = "/images/products/clean/iphone-14-pro-max.png" },
                new Subcategory { Id = 4, Name = "iPhone 13 Series", Description = "iPhone 13 Pro Max, 13 Pro, 13", CategoryId = 1, ImageUrl = "/images/products/clean/iphone-13-pro-max.png" },

                new Subcategory { Id = 5, Name = "MacBook Air", Description = "MacBook Air M3 siêu mỏng nhẹ", CategoryId = 2, ImageUrl = "/images/products/clean/macbook-air-m3.png" },
                new Subcategory { Id = 6, Name = "MacBook Pro", Description = "MacBook Pro M4 / M4 Pro chuyên nghiệp", CategoryId = 2, ImageUrl = "/images/products/clean/macbook-pro-m4.png" },
                new Subcategory { Id = 7, Name = "iMac", Description = "iMac 24 inch 4.5K chip M4", CategoryId = 2, ImageUrl = "/images/products/clean/imac-m4.png" },

                new Subcategory { Id = 8, Name = "iPad Pro", Description = "iPad Pro M4 màn hình Ultra Retina XDR", CategoryId = 3, ImageUrl = "/images/products/clean/ipad-pro-m4.png" },
                new Subcategory { Id = 9, Name = "iPad Air", Description = "iPad Air M2 11 inch & 13 inch", CategoryId = 3, ImageUrl = "/images/products/clean/ipad-air-m2.png" },

                new Subcategory { Id = 10, Name = "Apple Watch Series 10", Description = "Apple Watch Series 10 siêu mỏng màn hình rộng", CategoryId = 4, ImageUrl = "/images/products/clean/apple-watch-s10.png" },
                new Subcategory { Id = 11, Name = "Apple Watch Ultra 2", Description = "Apple Watch Ultra 2 khung Titan 49mm", CategoryId = 4, ImageUrl = "/images/products/clean/apple-watch-ultra2.png" },

                new Subcategory { Id = 12, Name = "AirPods Pro", Description = "AirPods Pro 2 chống ồn chủ động ANC", CategoryId = 5, ImageUrl = "/images/products/clean/airpods-pro-2.png" },
                new Subcategory { Id = 13, Name = "AirPods & Max", Description = "AirPods 4 và AirPods Max USB-C", CategoryId = 5, ImageUrl = "/images/products/clean/airpods-max.png" },

                new Subcategory { Id = 14, Name = "Sạc & Cáp Apple", Description = "Adapter sạc nhanh PD chính hãng Apple", CategoryId = 6, ImageUrl = "/images/products/clean/charger-20w.png" },
                new Subcategory { Id = 15, Name = "Ốp lưng MagSafe", Description = "Ốp lưng trong suốt & Silicone MagSafe chính hãng", CategoryId = 6, ImageUrl = "/images/products/clean/magsafe-silicone-case.png" }
            );

            // 36 Sản phẩm 100% Apple chính hãng (đầy đủ 4-12 sản phẩm mỗi danh mục)
            modelBuilder.Entity<Product>().HasData(
                // === iPHONE (12 sản phẩm) ===
                new Product { Id = 1, Name = "iPhone 16 Pro Max 256GB", Description = "iPhone 16 Pro Max Titan Sa Mạc đẳng cấp, chip A18 Pro cực mạnh, nút Điều Khiển Camera mới và màn hình 6.9 inch Super Retina XDR 120Hz.", Price = 33990000, ImageUrl = "/images/products/clean/iphone-16-pro-max.png", Brand = "Apple", Model = "iPhone 16 Pro Max", Color = "Titan Sa Mạc", Storage = "256GB", RAM = "8GB", Screen = "6.9 inch Super Retina XDR 120Hz", Camera = "48MP Fusion + 48MP Ultra Wide + 12MP 5x", Battery = "4685mAh", Processor = "Apple A18 Pro", StockQuantity = 50, IsFeatured = true, ViewCount = 1850, CategoryId = 1, SubcategoryId = 1 },
                new Product { Id = 2, Name = "iPhone 16 Pro Max 512GB", Description = "iPhone 16 Pro Max dung lượng lớn 512GB lưu trữ thoải mái video ProRes 4K 120fps, chip A18 Pro dẫn đầu hiệu năng.", Price = 39990000, ImageUrl = "/images/products/clean/iphone-16-pro-max.png", Brand = "Apple", Model = "iPhone 16 Pro Max", Color = "Titan Sa Mạc", Storage = "512GB", RAM = "8GB", Screen = "6.9 inch Super Retina XDR 120Hz", Camera = "48MP Fusion + 48MP Ultra Wide + 12MP 5x", Battery = "4685mAh", Processor = "Apple A18 Pro", StockQuantity = 32, IsFeatured = true, ViewCount = 1120, CategoryId = 1, SubcategoryId = 1 },
                new Product { Id = 3, Name = "iPhone 16 Pro 128GB", Description = "iPhone 16 Pro màn hình 6.3 inch gọn nhẹ với khung Titan cấp độ 5, chip A18 Pro và zoom quang 5x chuyên nghiệp.", Price = 28490000, ImageUrl = "/images/products/clean/iphone-16-pro-max.png", Brand = "Apple", Model = "iPhone 16 Pro", Color = "Titan Sa Mạc", Storage = "128GB", RAM = "8GB", Screen = "6.3 inch Super Retina XDR 120Hz", Camera = "48MP Fusion + 48MP Ultra Wide + 12MP 5x", Battery = "3582mAh", Processor = "Apple A18 Pro", StockQuantity = 44, IsFeatured = true, ViewCount = 1340, CategoryId = 1, SubcategoryId = 1 },
                new Product { Id = 4, Name = "iPhone 16 Plus 128GB", Description = "iPhone 16 Plus màu Xanh Lưu Ly nổi bật, chip A18 hỗ trợ Apple Intelligence và thời lượng pin ấn tượng cả ngày.", Price = 25490000, ImageUrl = "/images/products/clean/iphone-16-plus.png", Brand = "Apple", Model = "iPhone 16 Plus", Color = "Xanh Lưu Ly", Storage = "128GB", RAM = "8GB", Screen = "6.7 inch Super Retina XDR", Camera = "48MP Fusion + 12MP Ultra Wide", Battery = "4674mAh", Processor = "Apple A18", StockQuantity = 45, IsFeatured = true, ViewCount = 980, CategoryId = 1, SubcategoryId = 1 },
                new Product { Id = 5, Name = "iPhone 16 128GB", Description = "iPhone 16 thế hệ mới với nút Camera Control, nút Action tiện lợi và chip Apple A18 siêu tiết kiệm năng lượng.", Price = 22290000, ImageUrl = "/images/products/clean/iphone-16-plus.png", Brand = "Apple", Model = "iPhone 16", Color = "Xanh Lưu Ly", Storage = "128GB", RAM = "8GB", Screen = "6.1 inch Super Retina XDR", Camera = "48MP Fusion + 12MP Ultra Wide", Battery = "3561mAh", Processor = "Apple A18", StockQuantity = 60, IsFeatured = true, ViewCount = 1210, CategoryId = 1, SubcategoryId = 1 },
                new Product { Id = 6, Name = "iPhone 15 Pro Max 256GB", Description = "iPhone 15 Pro Max khung Titan Tự Nhiên chuẩn hàng không vũ trụ, chip A17 Pro 3nm, cổng USB-C 3 tốc độ cao.", Price = 29490000, ImageUrl = "/images/products/clean/iphone-15-pro-max.png", Brand = "Apple", Model = "iPhone 15 Pro Max", Color = "Titan Tự Nhiên", Storage = "256GB", RAM = "8GB", Screen = "6.7 inch Super Retina XDR 120Hz", Camera = "48MP + 12MP + 12MP (5x)", Battery = "4441mAh", Processor = "Apple A17 Pro", StockQuantity = 40, IsFeatured = true, ViewCount = 1620, CategoryId = 1, SubcategoryId = 2 },
                new Product { Id = 7, Name = "iPhone 15 128GB", Description = "iPhone 15 phiên bản Hồng pastel thời thượng với Dynamic Island thông minh, camera chính 48MP và mặt kính pha màu tinh tế.", Price = 19290000, ImageUrl = "/images/products/clean/iphone-15-pink.png", Brand = "Apple", Model = "iPhone 15", Color = "Hồng", Storage = "128GB", RAM = "6GB", Screen = "6.1 inch Super Retina XDR", Camera = "48MP + 12MP", Battery = "3349mAh", Processor = "Apple A16 Bionic", StockQuantity = 60, IsFeatured = true, ViewCount = 870, CategoryId = 1, SubcategoryId = 2 },
                new Product { Id = 8, Name = "iPhone 14 Pro Max 256GB", Description = "iPhone 14 Pro Max Tím Đậm sang trọng, màn hình ProMotion 120Hz Always-On và chip A16 Bionic mạnh mẽ.", Price = 24990000, ImageUrl = "/images/products/clean/iphone-14-pro-max.png", Brand = "Apple", Model = "iPhone 14 Pro Max", Color = "Tím Đậm", Storage = "256GB", RAM = "6GB", Screen = "6.7 inch Super Retina XDR 120Hz", Camera = "48MP + 12MP + 12MP", Battery = "4323mAh", Processor = "Apple A16 Bionic", StockQuantity = 25, IsFeatured = false, ViewCount = 630, CategoryId = 1, SubcategoryId = 3 },
                new Product { Id = 9, Name = "iPhone 14 Pro 128GB", Description = "iPhone 14 Pro Vàng Gold gọn gàng trong lòng bàn tay với khung thép không gỉ và cụm 3 camera chuyên nghiệp.", Price = 21990000, ImageUrl = "/images/products/clean/iphone-14-pro-gold.png", Brand = "Apple", Model = "iPhone 14 Pro", Color = "Vàng Gold", Storage = "128GB", RAM = "6GB", Screen = "6.1 inch Super Retina XDR 120Hz", Camera = "48MP + 12MP + 12MP", Battery = "3200mAh", Processor = "Apple A16 Bionic", StockQuantity = 30, IsFeatured = false, ViewCount = 490, CategoryId = 1, SubcategoryId = 3 },
                new Product { Id = 10, Name = "iPhone 14 128GB", Description = "iPhone 14 Xanh Dương trẻ trung, bền bỉ chuẩn Ceramic Shield, quay phim chế độ Hành Động mượt mà.", Price = 15990000, ImageUrl = "/images/products/clean/iphone-14-blue.png", Brand = "Apple", Model = "iPhone 14", Color = "Xanh Dương", Storage = "128GB", RAM = "6GB", Screen = "6.1 inch Super Retina XDR", Camera = "12MP + 12MP", Battery = "3279mAh", Processor = "Apple A15 Bionic", StockQuantity = 40, IsFeatured = false, ViewCount = 520, CategoryId = 1, SubcategoryId = 3 },
                new Product { Id = 11, Name = "iPhone 13 Pro Max 256GB", Description = "iPhone 13 Pro Max Xanh Sierra màn hình ProMotion 120Hz siêu mượt, thời lượng pin ấn tượng.", Price = 19990000, ImageUrl = "/images/products/clean/iphone-13-pro-max.png", Brand = "Apple", Model = "iPhone 13 Pro Max", Color = "Xanh Sierra", Storage = "256GB", RAM = "6GB", Screen = "6.7 inch Super Retina XDR 120Hz", Camera = "12MP + 12MP + 12MP", Battery = "4352mAh", Processor = "Apple A15 Bionic", StockQuantity = 18, IsFeatured = false, ViewCount = 610, CategoryId = 1, SubcategoryId = 4 },
                new Product { Id = 12, Name = "iPhone 13 128GB", Description = "iPhone 13 Hồng thiết kế kinh điển, hiệu năng ổn định dài lâu với chip A15 Bionic và màn hình OLED sắc nét.", Price = 13490000, ImageUrl = "/images/products/clean/iphone-13-pink.png", Brand = "Apple", Model = "iPhone 13", Color = "Hồng", Storage = "128GB", RAM = "4GB", Screen = "6.1 inch Super Retina XDR", Camera = "12MP + 12MP", Battery = "3240mAh", Processor = "Apple A15 Bionic", StockQuantity = 55, IsFeatured = false, ViewCount = 710, CategoryId = 1, SubcategoryId = 4 },

                // === MAC (6 sản phẩm) ===
                new Product { Id = 13, Name = "MacBook Air 13 inch M3 16GB/256GB", Description = "MacBook Air M3 siêu mỏng nhẹ chỉ 1.24kg, thời lượng pin lên đến 18 giờ, màn hình Liquid Retina 13.6 inch rực rỡ.", Price = 27490000, ImageUrl = "/images/products/clean/macbook-air-m3.png", Brand = "Apple", Model = "MacBook Air 13 M3", Color = "Đêm Xanh Thẳm", Storage = "256GB SSD", RAM = "16GB", Screen = "13.6 inch Liquid Retina", Camera = "1080p FaceTime HD", Battery = "Lên đến 18 giờ", Processor = "Apple M3 (8-core CPU)", StockQuantity = 35, IsFeatured = true, ViewCount = 960, CategoryId = 2, SubcategoryId = 5 },
                new Product { Id = 14, Name = "MacBook Air 15 inch M3 16GB/512GB", Description = "MacBook Air 15 inch màn hình rộng rãi làm việc đa nhiệm siêu mượt, 6 loa âm thanh không gian sống động.", Price = 35490000, ImageUrl = "/images/products/clean/macbook-air-m3.png", Brand = "Apple", Model = "MacBook Air 15 M3", Color = "Đêm Xanh Thẳm", Storage = "512GB SSD", RAM = "16GB", Screen = "15.3 inch Liquid Retina", Camera = "1080p FaceTime HD", Battery = "Lên đến 18 giờ", Processor = "Apple M3 (8-core CPU, 10-core GPU)", StockQuantity = 24, IsFeatured = true, ViewCount = 670, CategoryId = 2, SubcategoryId = 5 },
                new Product { Id = 15, Name = "MacBook Pro 14 inch M4 16GB/512GB", Description = "MacBook Pro 14 inch chip Apple M4 màu Đen Không Gian, màn hình Liquid Retina XDR 120Hz chuẩn chuyên nghiệp.", Price = 39990000, ImageUrl = "/images/products/clean/macbook-pro-m4.png", Brand = "Apple", Model = "MacBook Pro 14 M4", Color = "Đen Không Gian", Storage = "512GB SSD", RAM = "16GB", Screen = "14.2 inch Liquid Retina XDR 120Hz", Camera = "12MP Center Stage", Battery = "Lên đến 24 giờ", Processor = "Apple M4 (10-core CPU)", StockQuantity = 20, IsFeatured = true, ViewCount = 890, CategoryId = 2, SubcategoryId = 6 },
                new Product { Id = 16, Name = "MacBook Pro 16 inch M4 Pro 24GB/512GB", Description = "MacBook Pro 16 inch hiệu năng khủng với chip Apple M4 Pro, RAM 24GB phục vụ dựng phim 8K, 3D và AI.", Price = 62990000, ImageUrl = "/images/products/clean/macbook-pro-m4.png", Brand = "Apple", Model = "MacBook Pro 16 M4 Pro", Color = "Đen Không Gian", Storage = "512GB SSD", RAM = "24GB", Screen = "16.2 inch Liquid Retina XDR 120Hz", Camera = "12MP Center Stage", Battery = "Lên đến 24 giờ", Processor = "Apple M4 Pro (14-core CPU)", StockQuantity = 12, IsFeatured = true, ViewCount = 540, CategoryId = 2, SubcategoryId = 6 },
                new Product { Id = 17, Name = "iMac 24 inch M4 16GB/256GB", Description = "iMac 24 inch All-in-One siêu mỏng với màn hình Retina 4.5K sắc nét, đi kèm Magic Keyboard và Magic Mouse đồng màu.", Price = 34990000, ImageUrl = "/images/products/clean/imac-m4.png", Brand = "Apple", Model = "iMac 24 M4", Color = "Xanh Bạc", Storage = "256GB SSD", RAM = "16GB", Screen = "24 inch 4.5K Retina", Camera = "12MP Center Stage", Battery = "Nguồn trực tiếp", Processor = "Apple M4", StockQuantity = 15, IsFeatured = true, ViewCount = 460, CategoryId = 2, SubcategoryId = 7 },
                new Product { Id = 18, Name = "iMac 24 inch M4 16GB/512GB (4 Cổng)", Description = "iMac 24 inch phiên bản 4 cổng Thunderbolt 4, bàn phím Magic Keyboard có Touch ID và cổng mạng Gigabit Ethernet.", Price = 42990000, ImageUrl = "/images/products/clean/imac-m4.png", Brand = "Apple", Model = "iMac 24 M4 4-Port", Color = "Xanh Bạc", Storage = "512GB SSD", RAM = "16GB", Screen = "24 inch 4.5K Retina", Camera = "12MP Center Stage", Battery = "Nguồn trực tiếp", Processor = "Apple M4 (10-core CPU)", StockQuantity = 10, IsFeatured = false, ViewCount = 310, CategoryId = 2, SubcategoryId = 7 },

                // === iPAD (5 sản phẩm) ===
                new Product { Id = 19, Name = "iPad Pro M4 13 inch WiFi 256GB", Description = "iPad Pro mỏng nhất lịch sử Apple với màn hình OLED hai lớp Ultra Retina XDR và sức mạnh vượt trội từ chip M4.", Price = 36990000, ImageUrl = "/images/products/clean/ipad-pro-m4.png", Brand = "Apple", Model = "iPad Pro M4 13 inch", Color = "Đen Không Gian", Storage = "256GB", RAM = "8GB", Screen = "13 inch Ultra Retina XDR OLED", Camera = "12MP Wide + LiDAR", Battery = "10290mAh", Processor = "Apple M4", StockQuantity = 22, IsFeatured = true, ViewCount = 720, CategoryId = 3, SubcategoryId = 8 },
                new Product { Id = 20, Name = "iPad Pro M4 11 inch WiFi 256GB", Description = "iPad Pro M4 11 inch cơ động hoàn hảo, màn hình OLED 120Hz siêu sáng và tương thích Apple Pencil Pro.", Price = 28490000, ImageUrl = "/images/products/clean/ipad-pro-m4.png", Brand = "Apple", Model = "iPad Pro M4 11 inch", Color = "Đen Không Gian", Storage = "256GB", RAM = "8GB", Screen = "11 inch Ultra Retina XDR OLED", Camera = "12MP Wide + LiDAR", Battery = "8160mAh", Processor = "Apple M4", StockQuantity = 28, IsFeatured = true, ViewCount = 640, CategoryId = 3, SubcategoryId = 8 },
                new Product { Id = 21, Name = "iPad Pro M4 13 inch 5G 512GB", Description = "iPad Pro M4 13 inch tích hợp kết nối 5G siêu tốc và bộ nhớ 512GB cho công việc sáng tạo di động mọi nơi.", Price = 47990000, ImageUrl = "/images/products/clean/ipad-pro-m4.png", Brand = "Apple", Model = "iPad Pro M4 13 5G", Color = "Đen Không Gian", Storage = "512GB", RAM = "8GB", Screen = "13 inch Ultra Retina XDR OLED", Camera = "12MP Wide + LiDAR", Battery = "10290mAh", Processor = "Apple M4", StockQuantity = 12, IsFeatured = false, ViewCount = 380, CategoryId = 3, SubcategoryId = 8 },
                new Product { Id = 22, Name = "iPad Air M2 11 inch WiFi 128GB", Description = "iPad Air chip Apple M2 mượt mà cho học tập, ghi chú và thiết kế sáng tạo, tương thích hoàn hảo với Apple Pencil Pro.", Price = 16490000, ImageUrl = "/images/products/clean/ipad-air-m2.png", Brand = "Apple", Model = "iPad Air M2 11 inch", Color = "Xanh Dương", Storage = "128GB", RAM = "8GB", Screen = "11 inch Liquid Retina", Camera = "12MP trước & sau", Battery = "7606mAh", Processor = "Apple M2", StockQuantity = 38, IsFeatured = true, ViewCount = 810, CategoryId = 3, SubcategoryId = 9 },
                new Product { Id = 23, Name = "iPad Air M2 13 inch WiFi 256GB", Description = "iPad Air lần đầu sở hữu màn hình lớn 13 inch rộng rãi, loa stereo ngang sống động và chip Apple M2 mạnh mẽ.", Price = 24490000, ImageUrl = "/images/products/clean/ipad-air-m2.png", Brand = "Apple", Model = "iPad Air M2 13 inch", Color = "Xanh Dương", Storage = "256GB", RAM = "8GB", Screen = "13 inch Liquid Retina", Camera = "12MP trước & sau", Battery = "9705mAh", Processor = "Apple M2", StockQuantity = 25, IsFeatured = true, ViewCount = 530, CategoryId = 3, SubcategoryId = 9 },

                // === WATCH (5 sản phẩm) ===
                new Product { Id = 24, Name = "Apple Watch Series 10 GPS 42mm", Description = "Apple Watch Series 10 Đen Bóng (Jet Black) siêu mỏng, màn hình OLED góc nhìn rộng, sạc nhanh 80% trong 30 phút.", Price = 10490000, ImageUrl = "/images/products/clean/apple-watch-s10.png", Brand = "Apple", Model = "Watch Series 10 42mm", Color = "Đen Bóng", Storage = "64GB", RAM = "2GB", Screen = "OLED Góc rộng 2000 nits", Camera = "Không", Battery = "18 giờ (Sạc nhanh)", Processor = "Apple S10 SiP", StockQuantity = 45, IsFeatured = true, ViewCount = 840, CategoryId = 4, SubcategoryId = 10 },
                new Product { Id = 25, Name = "Apple Watch Series 10 GPS 46mm", Description = "Apple Watch Series 10 bản mặt lớn 46mm hiển thị thông tin rộng rãi, đo nhịp tim, ECG và theo dõi giấc ngủ chính xác.", Price = 11490000, ImageUrl = "/images/products/clean/apple-watch-s10.png", Brand = "Apple", Model = "Watch Series 10 46mm", Color = "Đen Bóng", Storage = "64GB", RAM = "2GB", Screen = "46mm OLED 2000 nits", Camera = "Không", Battery = "18 giờ (Sạc nhanh)", Processor = "Apple S10 SiP", StockQuantity = 40, IsFeatured = true, ViewCount = 720, CategoryId = 4, SubcategoryId = 10 },
                new Product { Id = 26, Name = "Apple Watch Series 10 LTE 46mm", Description = "Apple Watch Series 10 hỗ trợ eSIM nghe gọi độc lập không cần mang theo iPhone khi chạy bộ hoặc tập luyện.", Price = 14290000, ImageUrl = "/images/products/clean/apple-watch-s10.png", Brand = "Apple", Model = "Watch Series 10 LTE", Color = "Đen Bóng", Storage = "64GB", RAM = "2GB", Screen = "46mm OLED 2000 nits", Camera = "Không", Battery = "18 giờ (Sạc nhanh)", Processor = "Apple S10 SiP", StockQuantity = 25, IsFeatured = false, ViewCount = 490, CategoryId = 4, SubcategoryId = 10 },
                new Product { Id = 27, Name = "Apple Watch Ultra 2 GPS + Cellular 49mm", Description = "Apple Watch Ultra 2 khung Titan siêu bền chuẩn quân đội, độ sáng 3000 nits, GPS tần số kép và pin tới 36 giờ.", Price = 21990000, ImageUrl = "/images/products/clean/apple-watch-ultra2.png", Brand = "Apple", Model = "Watch Ultra 2 49mm", Color = "Titan Tự Nhiên", Storage = "64GB", RAM = "2GB", Screen = "49mm Retina 3000 nits Sapphire", Camera = "Không", Battery = "36 giờ (72 giờ tiết kiệm)", Processor = "Apple S9 SiP", StockQuantity = 18, IsFeatured = true, ViewCount = 710, CategoryId = 4, SubcategoryId = 11 },
                new Product { Id = 28, Name = "Apple Watch Ultra 2 Dây Alpine Cam 49mm", Description = "Phiên bản dây Alpine Loop màu Cam thể thao biểu tượng, chống nước 100m thích hợp lặn biển và leo núi chuyên nghiệp.", Price = 22990000, ImageUrl = "/images/products/clean/apple-watch-ultra2.png", Brand = "Apple", Model = "Watch Ultra 2 Alpine", Color = "Titan Cam", Storage = "64GB", RAM = "2GB", Screen = "49mm Retina 3000 nits Sapphire", Camera = "Không", Battery = "36 giờ", Processor = "Apple S9 SiP", StockQuantity = 14, IsFeatured = true, ViewCount = 520, CategoryId = 4, SubcategoryId = 11 },

                // === TAI NGHE, LOA (4 sản phẩm) ===
                new Product { Id = 29, Name = "AirPods Pro 2 (USB-C) Chính Hãng", Description = "AirPods Pro thế hệ 2 với chip H2 mạnh mẽ, chống ồn chủ động gấp 2 lần, Âm Thanh Thích Ứng và hộp sạc MagSafe USB-C.", Price = 5390000, ImageUrl = "/images/products/clean/airpods-pro-2.png", Brand = "Apple", Model = "AirPods Pro 2 USB-C", Color = "Trắng", Storage = "USB-C", RAM = null, Screen = null, Camera = null, Battery = "6 giờ (30 giờ hộp sạc)", Processor = "Apple H2", StockQuantity = 90, IsFeatured = true, ViewCount = 1320, CategoryId = 5, SubcategoryId = 12 },
                new Product { Id = 30, Name = "AirPods 4 Chống Ồn Chủ Động (ANC)", Description = "AirPods 4 thiết kế công thái học mới vừa vặn cả ngày, tích hợp chống ồn chủ động ANC, chip H2 và sạc không dây.", Price = 4490000, ImageUrl = "/images/products/clean/airpods-4.png", Brand = "Apple", Model = "AirPods 4 ANC", Color = "Trắng", Storage = "USB-C", RAM = null, Screen = null, Camera = null, Battery = "5 giờ (30 giờ hộp sạc)", Processor = "Apple H2", StockQuantity = 75, IsFeatured = true, ViewCount = 890, CategoryId = 5, SubcategoryId = 13 },
                new Product { Id = 31, Name = "AirPods 4 Bản Tiêu Chuẩn (USB-C)", Description = "AirPods 4 bản tiêu chuẩn gọn nhẹ, chất âm nâng cấp vượt trội với chip Apple H2 và Âm Thanh Không Gian cá nhân hóa.", Price = 3390000, ImageUrl = "/images/products/clean/airpods-4.png", Brand = "Apple", Model = "AirPods 4 Standard", Color = "Trắng", Storage = "USB-C", RAM = null, Screen = null, Camera = null, Battery = "5 giờ (30 giờ hộp sạc)", Processor = "Apple H2", StockQuantity = 85, IsFeatured = false, ViewCount = 610, CategoryId = 5, SubcategoryId = 13 },
                new Product { Id = 32, Name = "AirPods Max (USB-C) Chính Hãng", Description = "Tai nghe chụp tai cao cấp AirPods Max Đêm Xanh Thẳm, âm thanh độ trung thực cao chuẩn phòng thu, chống ồn Pro.", Price = 13490000, ImageUrl = "/images/products/clean/airpods-max.png", Brand = "Apple", Model = "AirPods Max USB-C", Color = "Đêm Xanh Thẳm", Storage = "USB-C", RAM = null, Screen = null, Camera = null, Battery = "20 giờ nghe nhạc", Processor = "Apple H1 (Dual)", StockQuantity = 25, IsFeatured = true, ViewCount = 640, CategoryId = 5, SubcategoryId = 13 },

                // === PHỤ KIỆN APPLE (4 sản phẩm) ===
                new Product { Id = 33, Name = "Adapter Sạc Apple USB-C 20W Chính Hãng", Description = "Củ sạc nhanh Apple 20W USB-C Power Delivery chính hãng VN/A, bảo vệ pin tối ưu cho iPhone, iPad và AirPods.", Price = 520000, ImageUrl = "/images/products/clean/charger-20w.png", Brand = "Apple", Model = "20W USB-C Power Adapter", Color = "Trắng", Storage = "20W PD", RAM = null, Screen = null, Camera = null, Battery = "Sạc nhanh 50% trong 30 phút", Processor = null, StockQuantity = 150, IsFeatured = true, ViewCount = 1080, CategoryId = 6, SubcategoryId = 14 },
                new Product { Id = 34, Name = "Ốp lưng MagSafe Trong Suốt iPhone 16 Pro Max", Description = "Ốp lưng trong suốt chính hãng Apple với lớp phủ chống ố vàng, vòng nam châm MagSafe hít cực chắc, tôn màu Titan.", Price = 1290000, ImageUrl = "/images/products/clean/magsafe-clear-case.png", Brand = "Apple", Model = "Clear Case with MagSafe", Color = "Trong suốt", Storage = "MagSafe", RAM = null, Screen = null, Camera = null, Battery = null, Processor = null, StockQuantity = 80, IsFeatured = true, ViewCount = 560, CategoryId = 6, SubcategoryId = 15 },
                new Product { Id = 35, Name = "Ốp lưng Silicone MagSafe Chính Hãng Apple", Description = "Ốp lưng Silicone cao cấp bề mặt mịn mượt như nhung, lót sợi microfiber bên trong chống trầy xước hoàn hảo cho iPhone.", Price = 1190000, ImageUrl = "/images/products/clean/magsafe-silicone-case.png", Brand = "Apple", Model = "Silicone Case with MagSafe", Color = "Xanh Rêu", Storage = "MagSafe", RAM = null, Screen = null, Camera = null, Battery = null, Processor = null, StockQuantity = 70, IsFeatured = true, ViewCount = 490, CategoryId = 6, SubcategoryId = 15 },
                new Product { Id = 36, Name = "Ốp lưng MagSafe Trong Suốt Chống Sốc iPhone Pro", Description = "Ốp lưng MagSafe viền chống sốc bảo vệ 4 góc chuẩn rơi rớt, tương thích hoàn hảo sạc không dây MagSafe 15W.", Price = 990000, ImageUrl = "/images/products/clean/magsafe-clear-pro.png", Brand = "Apple", Model = "MagSafe Protective Case", Color = "Trong suốt", Storage = "MagSafe", RAM = null, Screen = null, Camera = null, Battery = null, Processor = null, StockQuantity = 95, IsFeatured = true, ViewCount = 430, CategoryId = 6, SubcategoryId = 15 }
            );

            // Vouchers Apple
            modelBuilder.Entity<Voucher>().HasData(
                new Voucher { Id = 1, Code = "APPLE500K", Type = VoucherType.FixedAmount, DiscountValue = 500000, MinOrderTotal = 10000000, StartDate = DateTime.Now.Date, EndDate = DateTime.Now.Date.AddMonths(3), GlobalUsageLimit = 100, PerUserUsageLimit = 1, IsActive = true, UsedCount = 0 },
                new Voucher { Id = 2, Code = "GIAM10PHANTRAM", Type = VoucherType.Percent, DiscountValue = 10, MinOrderTotal = 1000000, StartDate = DateTime.Now.Date, EndDate = DateTime.Now.Date.AddMonths(3), GlobalUsageLimit = 200, PerUserUsageLimit = 2, IsActive = true, UsedCount = 0 }
            );
        }
    }
}

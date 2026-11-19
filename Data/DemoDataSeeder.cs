using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhoneStore.Models;

namespace PhoneStore.Data
{
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            // 1. Tạo danh sách khách hàng mẫu Việt Nam nếu chưa có
            var demoCustomers = new (string Email, string FirstName, string LastName, string Phone, string Address, string City)[]
            {
                ("minhkhoi.nguyen@gmail.com", "Minh Khôi", "Nguyễn", "0903812456", "245 Nguyễn Thị Minh Khai, Quận 3", "TP. Hồ Chí Minh"),
                ("thaolinh.tran@gmail.com", "Thảo Linh", "Trần", "0912445789", "88 Lý Thường Kiệt, Quận Hoàn Kiếm", "Hà Nội"),
                ("quochoang.le@gmail.com", "Quốc Hoàng", "Lê", "0938776123", "112 Bạch Đằng, Quận Hải Châu", "Đà Nẵng"),
                ("ngochan.pham@gmail.com", "Ngọc Hân", "Phạm", "0987651234", "320 Võ Văn Tần, Quận 3", "TP. Hồ Chí Minh"),
                ("ducanh.vo@gmail.com", "Đức Anh", "Võ", "0974552901", "54 Nguyễn Chí Thanh, Quận Đống Đa", "Hà Nội"),
                ("giahuy.bui@gmail.com", "Gia Huy", "Bùi", "0909331845", "19 Hòa Bình, Quận Ninh Kiều", "Cần Thơ"),
                ("thuhuong.do@gmail.com", "Thu Hương", "Đỗ", "0918229471", "72 Lê Lợi, Quận 1", "TP. Hồ Chí Minh"),
                ("quangvinh.dang@gmail.com", "Quang Vinh", "Đặng", "0945118209", "140 Trần Phú, Quận Ngô Quyền", "Hải Phòng")
            };

            var customerUsers = new List<(ApplicationUser User, string FullName, string Phone, string FullAddress)>();

            foreach (var c in demoCustomers)
            {
                var user = await userManager.FindByEmailAsync(c.Email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = c.Email,
                        Email = c.Email,
                        EmailConfirmed = true,
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        PhoneNumber = c.Phone,
                        Address = c.Address,
                        City = c.City,
                        Country = "Việt Nam",
                        CreatedAt = DateTime.Now.AddDays(-75)
                    };
                    var res = await userManager.CreateAsync(user, "Customer123!");
                    if (res.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "User");
                    }
                }
                customerUsers.Add((user, $"{c.LastName} {c.FirstName}", c.Phone, $"{c.Address}, {c.City}"));
            }

            // 2. Seed 26 đơn hàng Apple mẫu trải đều 60 ngày (chỉ chạy khi chưa có đơn hàng)
            if (!await context.Orders.AnyAsync() && customerUsers.Count >= 8)
            {
                var productsById = await context.Products.ToDictionaryAsync(p => p.Id);
                if (productsById.Count > 0)
                {
                    var now = DateTime.Now;
                    var orderSpecs = new (int DaysAgo, int Hour, int CustIdx, string Status, string? VoucherCode, decimal Discount, string? Notes, (int ProductId, int Qty)[] Items)[]
                    {
                        // Tháng trước (để biểu đồ theo tháng và tỷ lệ tăng trưởng có dữ liệu thật)
                        (52, 10, 0, "Delivered", "APPLE500K", 500000m, "Giao giờ hành chính", new[] { (1, 1), (35, 1) }),
                        (48, 15, 1, "Delivered", null, 0m, null, new[] { (13, 1), (33, 1) }),
                        (44, 11, 2, "Delivered", "IPHONE300K", 300000m, "Kiểm tra seal trước khi thanh toán", new[] { (6, 1) }),
                        (41, 16, 3, "Delivered", null, 0m, null, new[] { (24, 1), (29, 1) }),
                        (38, 14, 4, "Delivered", "MAC1TR", 1000000m, "Xuất hóa đơn VAT công ty", new[] { (15, 1) }),
                        (35, 9,  5, "Delivered", null, 0m, null, new[] { (22, 1), (34, 1) }),
                        (33, 19, 6, "Cancelled", null, 0m, "Khách đổi ý muốn nâng cấp lên phiên bản 512GB", new[] { (3, 1) }),
                        (31, 13, 7, "Delivered", null, 0m, null, new[] { (5, 1), (36, 1) }),

                        // 30 ngày gần nhất (phủ đều theo ngày cho dashboard doanh thu)
                        (26, 10, 1, "Delivered", "APPLE500K", 500000m, null, new[] { (2, 1), (29, 1) }),
                        (23, 17, 0, "Delivered", null, 0m, null, new[] { (19, 1) }),
                        (20, 12, 3, "Delivered", "AIRPODS200K", 200000m, null, new[] { (29, 2), (33, 2) }),
                        (18, 15, 2, "Delivered", null, 0m, "Gọi điện trước 15 phút", new[] { (14, 1) }),
                        (15, 11, 4, "Delivered", "IPHONE300K", 300000m, null, new[] { (4, 1), (35, 1) }),
                        (13, 18, 5, "Delivered", null, 0m, null, new[] { (27, 1) }),
                        (11, 10, 6, "Delivered", null, 0m, null, new[] { (7, 1), (30, 1) }),
                        (9,  14, 7, "Delivered", "MAC1TR", 1000000m, "Giao tận nơi có kỹ thuật hỗ trợ chuyển dữ liệu", new[] { (16, 1) }),
                        (8,  16, 0, "Delivered", null, 0m, null, new[] { (20, 1), (34, 1) }),
                        (6,  11, 1, "Delivered", "APPLE500K", 500000m, null, new[] { (1, 1), (25, 1) }),
                        (5,  19, 2, "Cancelled", null, 0m, "Đặt nhầm địa chỉ giao hàng, khách đã tạo đơn mới", new[] { (23, 1) }),
                        (4,  10, 3, "Delivered", null, 0m, null, new[] { (17, 1) }),
                        (3,  15, 4, "Confirmed", "IPHONE300K", 300000m, "Đang đóng gói tại kho TP.HCM", new[] { (3, 1), (36, 1) }),
                        (2,  13, 5, "Confirmed", null, 0m, null, new[] { (13, 1), (29, 1) }),
                        (2,  17, 6, "Processing", "AIRPODS200K", 200000m, null, new[] { (31, 1), (33, 1) }),
                        (1,  11, 7, "Processing", null, 0m, "Khách thanh toán chuyển khoản trước", new[] { (1, 1), (35, 1) }),
                        (1,  16, 0, "Confirmed", "APPLE500K", 500000m, null, new[] { (15, 1) }),
                        (0,  9,  1, "Pending", null, 0m, "Chờ xác nhận gọi điện với khách", new[] { (6, 1), (24, 1) }),
                        (0,  11, 2, "Pending", "PHUKIEN100K", 100000m, "Giao nhanh nội thành 2h", new[] { (29, 1), (35, 1) })
                    };

                    foreach (var spec in orderSpecs)
                    {
                        var cust = customerUsers[spec.CustIdx % customerUsers.Count];
                        var orderDate = now.Date.AddDays(-spec.DaysAgo).AddHours(spec.Hour).AddMinutes((spec.DaysAgo * 7) % 50);
                        if (orderDate > now) orderDate = now.AddMinutes(-25);

                        var orderItems = new List<OrderItem>();
                        decimal subTotal = 0m;

                        foreach (var (prodId, qty) in spec.Items)
                        {
                            if (!productsById.TryGetValue(prodId, out var prod)) continue;
                            orderItems.Add(new OrderItem
                            {
                                ProductId = prod.Id,
                                Quantity = qty,
                                UnitPrice = prod.Price
                            });
                            subTotal += prod.Price * qty;
                        }

                        if (!orderItems.Any()) continue;

                        decimal finalTotal = Math.Max(0m, subTotal - spec.Discount);

                        var order = new Order
                        {
                            UserId = cust.User.Id,
                            CustomerName = cust.FullName,
                            Email = cust.User.Email,
                            PhoneNumber = cust.Phone,
                            ShippingAddress = cust.FullAddress,
                            OrderDate = orderDate,
                            Status = spec.Status,
                            ShippingFee = 0m,
                            VoucherCode = spec.VoucherCode,
                            DiscountApplied = spec.Discount > 0 ? spec.Discount : null,
                            TotalAmount = finalTotal,
                            Notes = spec.Notes,
                            ShippedDate = (spec.Status == "Confirmed" || spec.Status == "Delivered") ? orderDate.AddHours(6) : null,
                            DeliveredDate = spec.Status == "Delivered" ? orderDate.AddDays(1).AddHours(4) : null,
                            OrderItems = orderItems
                        };

                        context.Orders.Add(order);
                    }

                    await context.SaveChangesAsync();
                }
            }

            // 3. Seed 12 đánh giá sản phẩm thực tế nếu chưa có
            if (!await context.Reviews.AnyAsync() && customerUsers.Count >= 6)
            {
                var productIds = await context.Products.Select(p => p.Id).ToListAsync();
                var reviewSpecs = new (int ProductId, int CustIdx, int Rating, string Comment, int DaysAgo)[]
                {
                    (1,  0, 5, "Máy nguyên seal VN/A, màu Titan Sa Mạc ngoài đời sang hơn trên ảnh rất nhiều. Giao hàng nội thành chưa tới 2 tiếng.", 20),
                    (1,  1, 5, "Pin iPhone 16 Pro Max dùng cực kỳ trâu, nút Camera Control bấm quen tay rất tiện khi chụp nhanh.", 14),
                    (2,  3, 5, "Bản 512GB quay ProRes thoải mái không lo đầy bộ nhớ. Nhân viên hỗ trợ chuyển dữ liệu từ máy cũ rất nhiệt tình.", 11),
                    (6,  2, 5, "Khung Titan Tự Nhiên cầm nhẹ tay hơn hẳn đời 14 Pro Max, giá hiện tại rất hợp lý.", 18),
                    (13, 1, 5, "MacBook Air M3 bản 16GB RAM chạy mượt mọi tác vụ văn phòng và Figma, pin dùng gần 2 ngày làm việc.", 16),
                    (15, 4, 5, "Màn hình Liquid Retina XDR của MacBook Pro M4 cực kỳ sắc nét, máy mát và gần như không nghe tiếng quạt.", 9),
                    (19, 0, 5, "Màn OLED trên iPad Pro M4 hiển thị màu đen sâu tuyệt đối, mỏng nhẹ bất ngờ.", 12),
                    (22, 5, 4, "iPad Air M2 học tập và ghi chú rất ngon, giao hàng nhanh. Tiếc là không kèm bút nhưng shop tư vấn rõ ràng.", 15),
                    (24, 3, 5, "Apple Watch Series 10 đeo siêu mỏng, sạc nhanh 30 phút đã gần đầy pin.", 8),
                    (27, 5, 5, "Watch Ultra 2 pin 3 ngày mới phải sạc lại, đi chạy bộ bắt GPS cực chuẩn.", 6),
                    (29, 2, 5, "Chống ồn chủ động trên AirPods Pro 2 USB-C quá ấn tượng, đi máy bay cực êm.", 7),
                    (35, 6, 4, "Ốp Silicone MagSafe cầm mịn tay, nam châm hít sạc không dây rất chắc chắn.", 5)
                };

                foreach (var r in reviewSpecs)
                {
                    if (!productIds.Contains(r.ProductId)) continue;
                    var cust = customerUsers[r.CustIdx % customerUsers.Count];
                    context.Reviews.Add(new Review
                    {
                        ProductId = r.ProductId,
                        UserId = cust.User.Id,
                        UserName = cust.FullName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = DateTime.Now.AddDays(-r.DaysAgo)
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

# Tính năng Theo dõi Lượt xem Sản phẩm

## Mô tả
Tính năng này cho phép theo dõi số lượt xem chi tiết của từng sản phẩm khi người dùng nhấn vào nút "Xem chi tiết". Dữ liệu được lưu trữ và hiển thị trong phần thống kê admin.

## Các thay đổi đã thực hiện

### 1. Model Product
- Thêm thuộc tính `ViewCount` (int) với giá trị mặc định là 0
- Thêm attribute `[Display(Name = "Lượt xem")]` để hiển thị tên tiếng Việt

### 2. Controller ProductsController
- Cập nhật method `Details(int? id)` để tăng số lượt xem khi người dùng xem chi tiết sản phẩm
- Thêm logic: `product.ViewCount++` và `await _context.SaveChangesAsync()`

### 3. View Product Details
- Cập nhật file `Views/Products/Details.cshtml`
- Thêm hiển thị số lượt xem với icon mắt: `<i class="fas fa-eye me-1"></i>@Model.ViewCount lượt xem`

### 4. Admin Statistics
- Cập nhật `Areas/Admin/Controllers/StatisticsController.cs`
- Thêm thống kê:
  - Tổng số lượt xem: `var totalViews = await _context.Products.SumAsync(p => p.ViewCount)`
  - Top 5 sản phẩm được xem nhiều nhất
  - Trung bình lượt xem/sản phẩm

### 5. Admin Statistics View
- Cập nhật `Areas/Admin/Views/Statistics/Index.cshtml`
- Hiển thị thông tin lượt xem trong card summary
- Hiển thị top sản phẩm được xem nhiều nhất trong bảng

### 6. Database Migration
- Tạo migration `AddViewCountToProduct`
- Thêm cột `ViewCount` vào bảng `Products` với giá trị mặc định là 0

## Cách hoạt động

1. **Khi người dùng xem chi tiết sản phẩm:**
   - Controller `ProductsController.Details()` được gọi
   - Số lượt xem của sản phẩm được tăng lên 1
   - Dữ liệu được lưu vào database

2. **Hiển thị trong trang chi tiết sản phẩm:**
   - Số lượt xem được hiển thị với icon mắt
   - Format: "X lượt xem"

3. **Thống kê trong admin:**
   - Tổng số lượt xem tất cả sản phẩm
   - Top 5 sản phẩm được xem nhiều nhất
   - Trung bình lượt xem/sản phẩm

## Lợi ích

- **Phân tích hành vi người dùng:** Biết được sản phẩm nào được quan tâm nhiều nhất
- **Tối ưu hóa kinh doanh:** Tập trung vào sản phẩm hot, cải thiện sản phẩm ít được xem
- **Báo cáo marketing:** Cung cấp dữ liệu cho chiến dịch marketing
- **UX/UI:** Hiểu được sở thích của khách hàng

## Lưu ý kỹ thuật

- Số lượt xem được tăng mỗi lần load trang chi tiết (không phân biệt user)
- Có thể cải thiện bằng cách:
  - Chỉ tăng lượt xem cho user mới (dựa trên session/IP)
  - Thêm tracking theo thời gian
  - Phân tích chi tiết hơn về hành vi người dùng

## Cài đặt

1. Đảm bảo đã chạy migration: `dotnet ef database update`
2. Restart ứng dụng để áp dụng các thay đổi
3. Kiểm tra tính năng bằng cách xem chi tiết sản phẩm và kiểm tra admin statistics 
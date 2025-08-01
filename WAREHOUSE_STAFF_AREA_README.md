# WarehouseStaff Area - Hệ thống quản lý kho cho nhân viên kho

## Tổng quan

Area `WarehouseStaff` được tạo riêng biệt cho nhân viên kho với giao diện và chức năng chuyên biệt, tách biệt hoàn toàn khỏi Admin Area.

## Cấu trúc thư mục

```
Areas/WarehouseStaff/
├── Controllers/
│   └── WarehouseController.cs          # Controller chính cho nhân viên kho
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml            # Layout riêng cho WarehouseStaff
│   ├── Warehouse/
│   │   ├── Index.cshtml              # Dashboard
│   │   ├── Products.cshtml           # Danh sách sản phẩm
│   │   ├── ProductDetails.cshtml     # Chi tiết sản phẩm
│   │   ├── Inventory.cshtml          # Quản lý phiếu nhập kho
│   │   ├── CreateReceipt.cshtml      # Tạo phiếu nhập kho
│   │   ├── ReceiptDetails.cshtml     # Chi tiết phiếu nhập kho
│   │   ├── ReceiptHistory.cshtml     # Lịch sử phiếu nhập kho
│   │   └── Reports.cshtml            # Báo cáo kho
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
```

## Chức năng chính

### 1. Dashboard (Index)
- Thống kê tổng quan kho
- Tổng số sản phẩm
- Tổng phiếu nhập kho
- Giá trị tồn kho
- Phiếu nhập kho gần đây
- Menu điều hướng nhanh

### 2. Quản lý sản phẩm (Products)
- Xem danh sách tất cả sản phẩm
- Thông tin tồn kho với màu sắc phân loại
- Chỉ có quyền xem (không thêm/sửa/xóa)
- Xem chi tiết sản phẩm

### 3. Quản lý kho (Inventory)
- Danh sách phiếu nhập kho
- Tạo phiếu nhập kho mới
- Chỉnh sửa phiếu nhập kho
- Xem chi tiết phiếu nhập kho
- Lịch sử giao dịch

### 4. Báo cáo kho (Reports)
- Thống kê tồn kho
- Sản phẩm sắp hết hàng
- Top sản phẩm có tồn kho cao nhất
- Biểu đồ thống kê

## Quyền truy cập

### WarehouseStaff Role
- **Truy cập:** Chỉ nhân viên có role `WarehouseStaff`
- **Quyền:** Xem và quản lý kho (không có quyền quản lý hệ thống)

### Chức năng được phép
- ✅ Xem dashboard kho
- ✅ Xem danh sách sản phẩm
- ✅ Xem chi tiết sản phẩm
- ✅ Tạo phiếu nhập kho
- ✅ Chỉnh sửa phiếu nhập kho
- ✅ Xem lịch sử phiếu nhập kho
- ✅ Xem báo cáo kho
- ✅ Tải xuống tệp đính kèm

### Chức năng bị hạn chế
- ❌ Thêm/sửa/xóa sản phẩm
- ❌ Quản lý danh mục
- ❌ Quản lý đơn hàng
- ❌ Quản lý người dùng
- ❌ Xóa phiếu nhập kho

## URL Routing

Tất cả URL trong WarehouseStaff Area đều có prefix `/WarehouseStaff`:

- `/WarehouseStaff/Warehouse` - Dashboard
- `/WarehouseStaff/Warehouse/Products` - Danh sách sản phẩm
- `/WarehouseStaff/Warehouse/ProductDetails/{id}` - Chi tiết sản phẩm
- `/WarehouseStaff/Warehouse/Inventory` - Quản lý kho
- `/WarehouseStaff/Warehouse/CreateReceipt` - Tạo phiếu nhập kho
- `/WarehouseStaff/Warehouse/ReceiptDetails/{id}` - Chi tiết phiếu nhập kho
- `/WarehouseStaff/Warehouse/ReceiptHistory` - Lịch sử phiếu nhập kho
- `/WarehouseStaff/Warehouse/Reports` - Báo cáo kho

## Giao diện

### Layout riêng biệt
- Menu navigation chuyên biệt cho kho
- Màu sắc và icon phù hợp với chủ đề kho
- Responsive design cho mobile

### Tính năng UI/UX
- Dashboard với thống kê trực quan
- Bảng dữ liệu với phân loại màu sắc
- Form tạo phiếu nhập kho với validation
- Modal và alert thông báo
- Icon FontAwesome cho trực quan

## Bảo mật

### Authorization
```csharp
[Area("WarehouseStaff")]
[Authorize(Roles = "WarehouseStaff")]
public class WarehouseController : Controller
```

### Validation
- Kiểm tra quyền truy cập
- Validate dữ liệu đầu vào
- Xử lý lỗi gracefully

## Tích hợp với hệ thống

### Database
- Sử dụng chung `ApplicationDbContext`
- Tương tác với các model: `Product`, `InventoryReceipt`, `InventoryReceiptItem`, `InventoryAttachment`

### Services
- Sử dụng `InventoryService` cho logic nghiệp vụ
- Tích hợp với hệ thống file upload

### Authentication
- Sử dụng chung Identity system
- Role-based authorization

## Hướng dẫn sử dụng

### Cho nhân viên kho
1. Đăng nhập với tài khoản có role `WarehouseStaff`
2. Truy cập `/WarehouseStaff/Warehouse`
3. Sử dụng menu để điều hướng giữa các chức năng
4. Tạo phiếu nhập kho khi có hàng về
5. Theo dõi báo cáo tồn kho định kỳ

### Cho Admin
1. Gán role `WarehouseStaff` cho nhân viên kho
2. Theo dõi hoạt động qua Admin Area
3. Quản lý quyền truy cập

## Lưu ý kỹ thuật

### Area Registration
Đảm bảo Area được đăng ký trong `Program.cs`:
```csharp
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
```

### Dependencies
- Bootstrap 5
- FontAwesome 6
- jQuery
- ASP.NET Core Identity

### Performance
- Sử dụng async/await cho database operations
- Lazy loading cho related entities
- Caching cho thống kê (có thể implement thêm)

## Tương lai

### Tính năng có thể thêm
- Export báo cáo PDF/Excel
- Notification system
- Real-time stock alerts
- Barcode scanning
- Mobile app integration
- Advanced analytics dashboard 
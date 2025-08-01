# Quản Lý Voucher - Tính Năng Mới

## Tổng Quan
Đã thêm các chức năng xóa và chỉnh sửa voucher vào hệ thống quản lý voucher hiện có.

## Các Tính Năng Mới

### 1. Chỉnh Sửa Voucher (Edit)
- **Đường dẫn**: `/Admin/Vouchers/Edit/{id}`
- **Chức năng**: Cho phép admin chỉnh sửa thông tin voucher
- **Các trường có thể chỉnh sửa**:
  - Mã voucher
  - Loại giảm giá (cố định/phần trăm)
  - Giá trị giảm
  - Tổng đơn hàng tối thiểu
  - Thời gian hiệu lực (ngày bắt đầu/kết thúc)
  - Giới hạn sử dụng toàn cục
  - Giới hạn sử dụng mỗi người
  - Trạng thái kích hoạt

### 2. Xóa Voucher (Delete)
- **Đường dẫn**: `/Admin/Vouchers/Delete/{id}`
- **Chức năng**: Cho phép admin xóa voucher
- **Điều kiện xóa**:
  - Voucher chưa được sử dụng (UsedCount = 0)
  - Không có người dùng nào đã claim voucher này
- **Bảo vệ**: 
  - Hiển thị thông báo lỗi chi tiết nếu không thể xóa
  - Hiển thị trạng thái "Có thể xóa" trong danh sách
  - Vô hiệu hóa nút xóa cho voucher không thể xóa
  - Tooltip hiển thị lý do không thể xóa

## Cải Tiến Giao Diện

### 1. Trang Danh Sách Voucher
- **Thiết kế**: Bootstrap 5 với Font Awesome icons
- **Tính năng**:
  - Tìm kiếm voucher theo mã
  - Lọc theo trạng thái hoạt động
  - Hiển thị progress bar cho tỷ lệ sử dụng
  - Cột "Có thể xóa" hiển thị trạng thái xóa được
  - Nút Edit và Delete cho mỗi voucher
  - Vô hiệu hóa nút xóa cho voucher không thể xóa
  - Tooltip hiển thị lý do không thể xóa
  - Modal xác nhận xóa
  - Thông báo thành công/lỗi chi tiết

### 2. Trang Chỉnh Sửa Voucher
- **Thiết kế**: Form responsive với validation
- **Tính năng**:
  - Form validation client-side và server-side
  - UI động thay đổi theo loại giảm giá
  - Hướng dẫn và lưu ý cho người dùng
  - Nút quay lại và lưu thay đổi

## Cấu Trúc Code

### 1. Interface (IVoucherService)
```csharp
// Methods mới
Task<Voucher?> GetByIdAsync(int id);
Task<Voucher> UpdateAsync(int id, VoucherUpdateDto dto);
Task DeleteAsync(int id);
```

### 2. DTO Mới
```csharp
public class VoucherUpdateDto
{
    public string Code { get; set; }
    public VoucherType Type { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal MinOrderTotal { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int GlobalUsageLimit { get; set; }
    public int PerUserUsageLimit { get; set; }
    public bool IsActive { get; set; }
}
```

### 3. Controller Actions
```csharp
[HttpGet]
public async Task<IActionResult> Edit(int id)

[HttpPost]
public async Task<IActionResult> Edit(int id, VoucherUpdateDto dto)

[HttpPost]
public async Task<IActionResult> Delete(int id)
```

## Validation và Bảo Mật

### 1. Validation
- **Client-side**: Sử dụng jQuery validation
- **Server-side**: ModelState validation
- **Business logic**: Kiểm tra mã voucher trùng lặp

### 2. Bảo Mật
- **CSRF Protection**: ValidateAntiForgeryToken
- **Authorization**: Chỉ admin mới có quyền truy cập
- **Data Integrity**: Kiểm tra điều kiện trước khi xóa

## Hướng Dẫn Sử Dụng

### 1. Chỉnh Sửa Voucher
1. Vào trang quản lý voucher
2. Click nút Edit (biểu tượng bút chì) bên cạnh voucher cần chỉnh sửa
3. Thay đổi thông tin cần thiết
4. Click "Lưu Thay Đổi"

### 2. Xóa Voucher
1. Vào trang quản lý voucher
2. Click nút Delete (biểu tượng thùng rác) bên cạnh voucher cần xóa
3. Xác nhận trong modal hiện ra
4. Click "Xóa" để hoàn tất

## Bảo Vệ Dữ Liệu

### 1. Ngăn Chặn Xóa Voucher Đã Sử Dụng
- **Lý do**: Đảm bảo tính toàn vẹn dữ liệu lịch sử đơn hàng
- **Kiểm tra**: UsedCount > 0
- **Thông báo**: Hiển thị số lần đã sử dụng

### 2. Ngăn Chặn Xóa Voucher Đã Claim
- **Lý do**: Tránh mất dữ liệu người dùng đã claim
- **Kiểm tra**: Có UserVoucher records
- **Thông báo**: Hiển thị số người đã claim

### 3. Hiển Thị Trạng Thái Xóa Được
- **Cột mới**: "Có thể xóa" trong danh sách
- **Màu sắc**: Xanh (có thể) / Đỏ (không thể)
- **Tooltip**: Hiển thị lý do không thể xóa

## Lưu Ý Quan Trọng

1. **Không thể xóa voucher đã được sử dụng**: Hệ thống sẽ kiểm tra và ngăn chặn việc xóa voucher đã có người sử dụng
2. **Không thể xóa voucher đã được claim**: Voucher đã có người claim cũng không thể xóa
3. **Mã voucher trùng lặp**: Không thể chỉnh sửa mã voucher thành mã đã tồn tại
4. **Thời gian hiệu lực**: Ngày kết thúc phải sau ngày bắt đầu
5. **Tính toàn vẹn dữ liệu**: Hệ thống ưu tiên bảo vệ dữ liệu lịch sử hơn việc xóa

## Tương Lai

Có thể mở rộng thêm các tính năng:
- Import/Export voucher từ file Excel
- Tạo voucher hàng loạt
- Lịch sử thay đổi voucher
- Thống kê hiệu quả voucher 
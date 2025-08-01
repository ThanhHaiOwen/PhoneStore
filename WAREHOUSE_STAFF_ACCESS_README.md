# Quyền truy cập Admin Dashboard cho Nhân viên kho

## Mô tả
Nhân viên kho (WarehouseStaff) có thể truy cập vào Admin Dashboard nhưng chỉ có quyền xem thông tin, không thể thực hiện các thao tác chỉnh sửa, thêm, xóa. Riêng phần quản lý kho thì có đầy đủ quyền.

## Quyền truy cập chi tiết

### ✅ **Được phép truy cập và xem:**

#### **1. Admin Dashboard (Index)**
- Xem thống kê tổng quan (sản phẩm, đơn hàng, danh mục)
- Xem đơn hàng gần đây
- Truy cập các menu quản lý (chỉ xem)

#### **2. Quản lý sản phẩm (Products)**
- Xem danh sách tất cả sản phẩm
- Xem thông tin chi tiết sản phẩm
- Xem hình ảnh, giá, tồn kho, trạng thái
- **Không thể**: Thêm, sửa, xóa sản phẩm

#### **3. Quản lý đơn hàng (Orders)**
- Xem danh sách tất cả đơn hàng
- Xem thông tin khách hàng, sản phẩm, tổng tiền
- Xem trạng thái đơn hàng
- **Không thể**: Cập nhật trạng thái đơn hàng

#### **4. Quản lý danh mục (Categories)**
- Xem danh sách tất cả danh mục
- Xem thông tin danh mục, mô tả, trạng thái
- **Không thể**: Thêm, sửa, xóa danh mục

### ✅ **Được phép thực hiện đầy đủ:**

#### **5. Quản lý kho (Inventory)**
- Xem danh sách phiếu nhập kho
- Tạo phiếu nhập kho mới
- Xem chi tiết phiếu nhập kho
- Sửa thông tin phiếu nhập kho
- Xem lịch sử giao dịch kho
- Tải file đính kèm

### ❌ **Không được phép truy cập:**

#### **6. Quản lý Roles**
- Không thể truy cập trang quản lý vai trò người dùng
- Không thể gán/thu hồi role cho user khác

## Giao diện người dùng

### **Thông báo khi đăng nhập:**
- Hiển thị alert thông báo "Chế độ xem" cho WarehouseStaff
- Giải thích rõ quyền truy cập hiện tại

### **Menu Dashboard:**
- Ẩn nút "Quản lý Roles" với WarehouseStaff
- Thêm nút "Quản lý kho" cho WarehouseStaff
- Cập nhật mô tả chức năng phù hợp với quyền

### **Các trang quản lý:**
- Ẩn các nút thao tác (Thêm, Sửa, Xóa, Cập nhật)
- Ẩn cột "Thao tác" trong bảng
- Chỉ hiển thị thông tin để xem

## Bảo mật

### **Controller Level:**
- Sử dụng `[Authorize(Roles = "Admin,WarehouseStaff")]` cho truy cập chung
- Sử dụng `[Authorize(Roles = "Admin")]` cho các action chỉnh sửa
- WarehouseStaff chỉ có thể truy cập các action GET (xem)

### **View Level:**
- Kiểm tra `User.IsInRole("Admin")` để ẩn/hiện nút thao tác
- Hiển thị thông báo phù hợp với quyền

## Cách sử dụng

### **Đăng nhập WarehouseStaff:**
1. Đăng nhập với tài khoản có role WarehouseStaff
2. Truy cập Admin Dashboard
3. Xem thông báo "Chế độ xem"
4. Sử dụng các chức năng xem thông tin

### **Quản lý kho:**
1. Nhấn nút "Quản lý kho" trong Dashboard
2. Thực hiện đầy đủ các chức năng quản lý kho
3. Tạo, sửa, xem phiếu nhập kho

### **Xem thông tin khác:**
1. Truy cập các menu quản lý khác
2. Chỉ xem thông tin, không có nút thao tác
3. Không thể thực hiện chỉnh sửa

## Troubleshooting

### **Không thể truy cập Admin Dashboard:**
- Kiểm tra user đã được gán role WarehouseStaff chưa
- Kiểm tra role đã được tạo trong database chưa

### **Vẫn thấy nút thao tác:**
- Refresh trang để cập nhật quyền
- Kiểm tra cache browser
- Đăng xuất và đăng nhập lại

### **Không thấy menu Quản lý kho:**
- Kiểm tra user có role WarehouseStaff không
- Kiểm tra controller Inventory đã được cấu hình đúng chưa

## Lưu ý quan trọng

### **Bảo mật:**
- WarehouseStaff không thể truy cập các chức năng quản trị
- Chỉ có thể xem thông tin, không thể thay đổi
- Riêng quản lý kho có đầy đủ quyền

### **UX/UI:**
- Giao diện rõ ràng về quyền truy cập
- Thông báo phù hợp cho từng role
- Ẩn/hiện nút thao tác theo quyền

### **Mở rộng:**
- Có thể thêm role khác với quyền tương tự
- Dễ dàng cấu hình quyền cho từng chức năng
- Hệ thống phân quyền linh hoạt 
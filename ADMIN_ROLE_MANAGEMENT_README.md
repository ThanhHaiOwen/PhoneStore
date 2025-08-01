# Hướng dẫn Quản lý Role trong Admin Panel

## Mô tả
Admin có thể gán và thu hồi role "WarehouseStaff" (Nhân viên kho) cho bất kỳ user nào thông qua giao diện quản lý user.

## Cách truy cập

### 1. **Đăng nhập Admin**
- Đăng nhập với tài khoản có role Admin
- Truy cập Admin Dashboard

### 2. **Vào quản lý User**
- Menu: **Admin** → **Role Management** → **Users**
- Hoặc truy cập trực tiếp: `/Role/Users`

## Giao diện quản lý User

### **Danh sách Users**
- Hiển thị tất cả users trong hệ thống
- Thông tin: ID, Username, Email, Email Confirmed, Phone Number, Roles
- Cột "Roles" hiển thị các role hiện tại của user

### **Màu sắc Role Badge**
- 🔴 **Admin**: Badge màu đỏ
- 🔵 **WarehouseStaff**: Badge màu xanh info
- 🔵 **User**: Badge màu xanh primary

## Chức năng gán/thu hồi Role

### **Gán Role Admin**
- Nút: 🔵 **"Cấp Admin"** (màu xanh)
- Icon: `fas fa-user-plus`
- Hành động: Gán role "Admin" cho user

### **Thu hồi Role Admin**
- Nút: 🟡 **"Thu hồi Admin"** (màu vàng)
- Icon: `fas fa-user-minus`
- Hành động: Thu hồi role "Admin" khỏi user

### **Gán Role WarehouseStaff**
- Nút: 🔵 **"Cấp Nhân viên kho"** (màu xanh info)
- Icon: `fas fa-warehouse`
- Hành động: Gán role "WarehouseStaff" cho user

### **Thu hồi Role WarehouseStaff**
- Nút: 🔵 **"Thu hồi Nhân viên kho"** (màu xanh outline)
- Icon: `fas fa-warehouse`
- Hành động: Thu hồi role "WarehouseStaff" khỏi user

### **Xóa User**
- Nút: 🔴 **"Xóa User"** (màu đỏ)
- Icon: `fas fa-trash`
- Hành động: Xóa tài khoản user khỏi hệ thống

## Quy trình sử dụng

### **Tạo nhân viên kho mới:**

1. **Tạo tài khoản user** (nếu chưa có)
   - User đăng ký tài khoản thông thường
   - Hoặc admin tạo tài khoản

2. **Gán role WarehouseStaff**
   - Vào trang quản lý Users
   - Tìm user cần gán role
   - Nhấn nút **"Cấp Nhân viên kho"**
   - Xác nhận hành động

3. **Kiểm tra kết quả**
   - User sẽ có badge **"WarehouseStaff"** màu xanh info
   - User có thể đăng nhập và truy cập chức năng kho

### **Thu hồi quyền nhân viên kho:**

1. **Vào trang quản lý Users**
2. **Tìm user cần thu hồi quyền**
3. **Nhấn nút "Thu hồi Nhân viên kho"**
4. **Xác nhận hành động**

## Bảo mật và Lưu ý

### **Kiểm tra trước khi thao tác:**
- ✅ Xác nhận đúng user cần gán/thu hồi role
- ✅ Kiểm tra role hiện tại của user
- ✅ Đảm bảo không thu hồi quyền Admin duy nhất

### **Lưu ý quan trọng:**
- ⚠️ Không thể xóa Admin duy nhất trong hệ thống
- ⚠️ Không thể xóa tài khoản của chính mình
- ⚠️ Mọi thao tác đều có xác nhận trước khi thực hiện

### **Thông báo kết quả:**
- ✅ **SuccessMessage**: Thao tác thành công
- ❌ **ErrorMessage**: Có lỗi xảy ra
- ℹ️ **InfoMessage**: Thông tin bổ sung

## Troubleshooting

### **Lỗi "Role không tồn tại":**
```sql
-- Chạy script để tạo role
-- File: EnsureWarehouseStaffRole.sql
```

### **User không thấy role mới:**
- Kiểm tra user đã được gán role chưa
- Refresh trang quản lý Users
- Kiểm tra database có role không

### **Không thể gán role:**
- Kiểm tra quyền Admin của tài khoản hiện tại
- Kiểm tra user có tồn tại không
- Kiểm tra role có tồn tại trong database không

## SQL Scripts hỗ trợ

### **Tạo role WarehouseStaff:**
```sql
-- File: AddWarehouseStaffRole.sql
-- Tạo role mới trong database
```

### **Gán role cho user cụ thể:**
```sql
-- File: AssignWarehouseStaffRole.sql
-- Thay đổi email trong script
```

### **Đảm bảo role tồn tại:**
```sql
-- File: EnsureWarehouseStaffRole.sql
-- Kiểm tra và tạo role nếu cần
``` 
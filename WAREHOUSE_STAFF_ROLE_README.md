# Role Nhân viên kho (WarehouseStaff)

## Mô tả
Role "WarehouseStaff" được tạo để phân quyền cho nhân viên kho, cho phép họ truy cập và quản lý các chức năng liên quan đến kho hàng.

## Quyền hạn của WarehouseStaff

### ✅ **Được phép:**
- Xem danh sách phiếu nhập kho
- Tạo phiếu nhập kho mới
- Xem chi tiết phiếu nhập kho
- Sửa thông tin phiếu nhập kho
- Xem lịch sử giao dịch kho
- Tải file đính kèm

### ❌ **Không được phép:**
- Xóa phiếu nhập kho (chỉ Admin mới được xóa)
- Truy cập các chức năng quản trị khác

## Cách tạo role

### Bước 1: Chạy script tạo role
```sql
-- Chạy file: AddWarehouseStaffRole.sql
-- Script sẽ tạo role "WarehouseStaff" trong database
```

### Bước 2: Gán role cho user
```sql
-- Chạy file: AssignWarehouseStaffRole.sql
-- Thay đổi email trong script thành email của user muốn gán role
```

## Cách sử dụng

### 1. **Tạo tài khoản cho nhân viên kho:**
- Đăng ký tài khoản mới trong hệ thống
- Hoặc sử dụng tài khoản có sẵn

### 2. **Gán role WarehouseStaff:**
- Chạy script `AssignWarehouseStaffRole.sql`
- Thay đổi email trong script thành email của nhân viên kho

### 3. **Đăng nhập và sử dụng:**
- Nhân viên kho đăng nhập với tài khoản đã được gán role
- Truy cập Admin → Inventory Management
- Thực hiện các chức năng quản lý kho

## Kiểm tra role

### Xem danh sách roles:
```sql
SELECT Id, Name, NormalizedName FROM AspNetRoles ORDER BY Name;
```

### Xem users và roles:
```sql
SELECT 
    u.Email,
    u.UserName,
    r.Name as Role
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
ORDER BY u.Email, r.Name;
```

## Bảo mật

- Role WarehouseStaff chỉ có quyền truy cập chức năng kho
- Không thể xóa phiếu nhập kho (chỉ Admin mới được)
- Không thể truy cập các chức năng quản trị khác
- Mọi thao tác đều được ghi log

## Troubleshooting

### Lỗi "Access Denied":
- Kiểm tra user đã được gán role WarehouseStaff chưa
- Kiểm tra role đã được tạo trong database chưa

### Không thấy menu Inventory:
- Đảm bảo user đã đăng nhập
- Kiểm tra quyền truy cập Area Admin

### Không thể tạo phiếu nhập kho:
- Kiểm tra có đơn đặt hàng (PO) chưa hoàn thành không
- Kiểm tra quyền ghi file đính kèm 
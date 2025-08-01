# Hướng dẫn quản lý Roles trong PhoneStore

## Tổng quan
Hệ thống PhoneStore sử dụng ASP.NET Core Identity để quản lý vai trò người dùng. Hiện tại có 2 roles chính:

- **Admin**: Quản trị viên, có quyền truy cập vào tất cả chức năng quản lý
- **User**: Khách hàng, có quyền mua sắm và quản lý đơn hàng cá nhân

## Cách tạo Role "User" cho khách hàng

### Phương pháp 1: Tự động qua ứng dụng
Role "User" sẽ được tạo tự động khi ứng dụng khởi động thông qua code seeding trong `Program.cs`.

### Phương pháp 2: Thủ công qua Admin Dashboard
1. Đăng nhập với tài khoản Admin
2. Truy cập Admin Dashboard
3. Click vào "Quản lý Roles"
4. Click nút "Đảm bảo Role User"

### Phương pháp 3: Chạy script SQL
Chạy file `CheckAndCreateUserRole.sql` trong SQL Server Management Studio hoặc Azure Data Studio.

## Kiểm tra Roles hiện có

### Qua Admin Dashboard
1. Đăng nhập Admin
2. Vào "Quản lý Roles"
3. Xem danh sách roles trong bảng

### Qua SQL Query
```sql
SELECT Id, Name, NormalizedName FROM AspNetRoles ORDER BY Name;
```

## Phân quyền theo Role

### Admin Role
- Truy cập Admin Dashboard
- Quản lý sản phẩm, danh mục, đơn hàng
- Quản lý roles và users
- Xem thống kê hệ thống

### User Role
- Xem sản phẩm và danh mục
- Thêm sản phẩm vào giỏ hàng
- Đặt hàng và quản lý đơn hàng cá nhân
- Đánh giá sản phẩm
- Quản lý voucher cá nhân

## Tạo Role mới

### Qua Admin Dashboard
1. Vào "Quản lý Roles"
2. Nhập tên role mới
3. Click "Tạo Role"

### Qua Code
```csharp
var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
if (!await roleManager.RoleExistsAsync("NewRole"))
{
    await roleManager.CreateAsync(new IdentityRole("NewRole"));
}
```

## Gán Role cho User

### Khi đăng ký tài khoản mới
Tự động gán role "User" cho tài khoản mới đăng ký.

### Thủ công
```csharp
var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
await userManager.AddToRoleAsync(user, "RoleName");
```

## Kiểm tra User có Role nào

```csharp
var roles = await userManager.GetRolesAsync(user);
bool isAdmin = roles.Contains("Admin");
bool isUser = roles.Contains("User");
```

## Troubleshooting

### Role không được tạo
1. Kiểm tra connection string
2. Chạy migration: `dotnet ef database update`
3. Restart ứng dụng

### User không có role
1. Kiểm tra bảng AspNetUserRoles
2. Gán role thủ công qua Admin Dashboard
3. Kiểm tra code đăng ký

### Lỗi quyền truy cập
1. Kiểm tra user có role phù hợp
2. Kiểm tra attribute `[Authorize(Roles = "RoleName")]`
3. Đăng xuất và đăng nhập lại

## File liên quan
- `Program.cs`: Code seeding roles
- `Controllers/RoleController.cs`: Quản lý roles
- `Views/Role/Index.cshtml`: Giao diện quản lý roles
- `CheckAndCreateUserRole.sql`: Script SQL tạo roles
- `Areas/Admin/Views/Admin/Index.cshtml`: Link đến quản lý roles 
# Phone Store - ASP.NET Core E-commerce Website

Một website thương mại điện tử hiện đại được xây dựng bằng ASP.NET Core, chuyên về kinh doanh điện thoại di động và phụ kiện.

## Tính năng chính

### Dành cho khách hàng
- 🛍️ Mua sắm trực tuyến với giao diện thân thiện
- 🔍 Tìm kiếm và lọc sản phẩm theo nhiều tiêu chí
- 🛒 Giỏ hàng và thanh toán trực tuyến
- 🎡 Vòng quay may mắn để nhận voucher giảm giá
- 👤 Quản lý tài khoản cá nhân
- 📦 Theo dõi đơn hàng
- ⭐ Đánh giá sản phẩm

### Quản lý cửa hàng (Admin)
- 📊 Thống kê doanh số bán hàng
- 📦 Quản lý sản phẩm và danh mục
- 🏷️ Quản lý voucher giảm giá
- 👥 Quản lý người dùng và phân quyền
- 📋 Xem báo cáo và thống kê

### Nhân viên kho (Warehouse Staff)
- 📦 Quản lý kho hàng
- 📝 Kiểm kê hàng hóa
- 🚚 Xử lý đơn hàng
- 📊 Báo cáo tồn kho

## Công nghệ sử dụng

- **Framework**: ASP.NET Core 6.0
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Frontend**: 
  - Bootstrap 5
  - jQuery
  - HTML5/CSS3
- **Email Service**: SMTP với Gmail
- **Localization**: Hỗ trợ đa ngôn ngữ (Tiếng Việt, Tiếng Anh)

## Tính năng bảo mật

- 🔐 Xác thực người dùng an toàn
- 📧 Xác minh email
- 🔑 Quản lý mật khẩu bảo mật
- 👤 Phân quyền người dùng
- 🔒 Bảo vệ dữ liệu người dùng

## Hướng dẫn cài đặt

1. Clone repository:
```bash
git clone https://github.com/ThanhHaiOwen/PhoneStore.git
```

2. Cài đặt các dependencies:
```bash
dotnet restore
```

3. Cập nhật database:
```bash
dotnet ef database update
```

4. Chạy ứng dụng:
```bash
dotnet run
```

## Yêu cầu hệ thống

- .NET 6.0 SDK
- SQL Server
- Visual Studio 2022 hoặc VS Code

## Tác giả

👤 **Võ Thanh Hải**

## Giấy phép

Dự án này được phát hành dưới giấy phép [MIT License](LICENSE).

# Hướng dẫn Quản lý Mật khẩu - PhoneStore

## Tổng quan
Hệ thống PhoneStore đã được tích hợp đầy đủ các chức năng quản lý mật khẩu bao gồm:
- **Quên mật khẩu**: Gửi email đặt lại mật khẩu
- **Đổi mật khẩu**: Thay đổi mật khẩu khi đã đăng nhập
- **Thông tin tài khoản**: Xem và quản lý thông tin cá nhân

## 1. Chức năng Quên mật khẩu

### Cách sử dụng:
1. **Truy cập**: Click "Quên mật khẩu?" trên trang đăng nhập
2. **Nhập email**: Điền email đã đăng ký
3. **Gửi yêu cầu**: Click "Gửi link đặt lại mật khẩu"
4. **Kiểm tra email**: Mở email và click link đặt lại mật khẩu
5. **Đặt mật khẩu mới**: Nhập mật khẩu mới và xác nhận
6. **Hoàn thành**: Đăng nhập với mật khẩu mới

### Đường dẫn:
- **Quên mật khẩu**: `/Account/ForgotPassword`
- **Đặt lại mật khẩu**: `/Account/ResetPassword`
- **Xác nhận**: `/Account/ResetPasswordConfirmation`

### Bảo mật:
- Token có thời hạn 1 giờ
- Token chỉ sử dụng được 1 lần
- Không tiết lộ thông tin user có tồn tại hay không

## 2. Chức năng Đổi mật khẩu

### Cách sử dụng:
1. **Đăng nhập**: Đăng nhập vào tài khoản
2. **Truy cập**: Click tên user → "Đổi mật khẩu"
3. **Nhập thông tin**:
   - Mật khẩu hiện tại
   - Mật khẩu mới
   - Xác nhận mật khẩu mới
4. **Xác nhận**: Click "Đổi mật khẩu"
5. **Đăng nhập lại**: Hệ thống sẽ đăng xuất và yêu cầu đăng nhập lại

### Đường dẫn:
- **Đổi mật khẩu**: `/Account/ChangePassword`

### Bảo mật:
- Yêu cầu mật khẩu hiện tại để xác thực
- Tự động đăng xuất sau khi đổi mật khẩu
- Validation độ mạnh mật khẩu

## 3. Thông tin Tài khoản

### Cách sử dụng:
1. **Đăng nhập**: Đăng nhập vào tài khoản
2. **Truy cập**: Click tên user → "Thông tin tài khoản"
3. **Xem thông tin**: Hiển thị email, số điện thoại, ngày tạo tài khoản
4. **Quản lý**: Các link nhanh đến các chức năng khác

### Đường dẫn:
- **Thông tin tài khoản**: `/Account/Profile`

### Tính năng:
- Hiển thị thông tin cá nhân
- Link nhanh đến đổi mật khẩu
- Link nhanh đến quên mật khẩu
- Link đến đơn hàng và sản phẩm yêu thích

## 4. Menu Navigation

### Menu User (khi đã đăng nhập):
- **Thông tin tài khoản**: Xem thông tin cá nhân
- **Đổi mật khẩu**: Thay đổi mật khẩu
- **Đơn hàng của tôi**: Xem lịch sử đơn hàng
- **Sản phẩm yêu thích**: Quản lý sản phẩm yêu thích
- **Đăng xuất**: Thoát khỏi tài khoản

### Menu Guest (khi chưa đăng nhập):
- **Đăng nhập**: Truy cập trang đăng nhập
- **Đăng ký**: Tạo tài khoản mới

## 5. Cấu hình Email

### SMTP Settings (appsettings.json):
```json
{
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "SenderName": "PhoneStore",
    "SenderEmail": "your-email@gmail.com",
    "EnableSsl": true,
    "UseStartTls": true
  }
}
```

### Email Template:
- Header với logo PhoneStore
- Thông tin rõ ràng về mục đích
- Button đặt lại mật khẩu
- Thông tin về thời hạn token
- Footer với thông tin liên hệ

## 6. Validation và Bảo mật

### Password Requirements:
- Tối thiểu 6 ký tự
- Validation xác nhận mật khẩu
- Tuân thủ policy của ASP.NET Core Identity

### Security Features:
- CSRF protection với ValidateAntiForgeryToken
- Secure password hashing
- Session management
- Automatic logout sau khi đổi mật khẩu

## 7. Các file đã thêm/cập nhật

### Controllers:
- **`AccountController.cs`**: Thêm actions Profile, ChangePassword

### ViewModels:
- **`ChangePasswordViewModel.cs`**: Model cho đổi mật khẩu

### Views:
- **`Profile.cshtml`**: Trang thông tin tài khoản
- **`ChangePassword.cshtml`**: Trang đổi mật khẩu
- **`Login.cshtml`**: Cập nhật hiển thị thông báo thành công
- **`_LoginPartial.cshtml`**: Cập nhật menu navigation

### README Files:
- **`PASSWORD_MANAGEMENT_README.md`**: Hướng dẫn này
- **`FORGOT_PASSWORD_README.md`**: Hướng dẫn quên mật khẩu

## 8. Troubleshooting

### Email không gửi được:
1. Kiểm tra cấu hình SMTP trong appsettings.json
2. Đảm bảo email và app password đúng
3. Kiểm tra firewall và network settings

### Không đổi được mật khẩu:
1. Kiểm tra mật khẩu hiện tại có đúng không
2. Đảm bảo mật khẩu mới đủ mạnh (tối thiểu 6 ký tự)
3. Kiểm tra xác nhận mật khẩu có khớp không

### Token hết hạn:
1. Token reset password có thời hạn 1 giờ
2. Nếu hết hạn, yêu cầu gửi lại email
3. Kiểm tra spam folder nếu không nhận được email

## 9. Lưu ý quan trọng

### Cho Developer:
1. **Testing**: Test với email thật để đảm bảo hoạt động
2. **Security**: Token có thời hạn, không lưu trữ vĩnh viễn
3. **Logging**: Có log để debug các vấn đề

### Cho User:
1. **Kiểm tra Spam**: Email có thể vào spam folder
2. **Thời hạn**: Link reset password chỉ có hiệu lực 1 giờ
3. **Bảo mật**: Không chia sẻ link reset password với người khác
4. **Đăng xuất**: Sau khi đổi mật khẩu sẽ tự động đăng xuất

## 10. Tài khoản Test

### Admin Account:
- **Email**: admin@phonestore.com
- **Password**: Admin123!
- **Role**: Admin

### Test User Account:
- Tạo tài khoản mới qua đăng ký
- Hoặc sử dụng email bất kỳ để test quên mật khẩu 
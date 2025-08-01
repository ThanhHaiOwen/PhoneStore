# Hướng dẫn Chức năng Quên mật khẩu

## Tính năng đã thêm

### 1. Quên mật khẩu
- **Đường dẫn**: `/Account/ForgotPassword`
- **Chức năng**: Cho phép user nhập email để nhận link đặt lại mật khẩu
- **Giao diện**: Form đơn giản với validation

### 2. Gửi email đặt lại mật khẩu
- **Chức năng**: Tự động gửi email chứa link đặt lại mật khẩu
- **Bảo mật**: Token có thời hạn 1 giờ
- **Email template**: HTML đẹp với thông tin chi tiết

### 3. Đặt lại mật khẩu
- **Đường dẫn**: `/Account/ResetPassword`
- **Chức năng**: Cho phép user nhập mật khẩu mới
- **Validation**: Kiểm tra độ mạnh mật khẩu và xác nhận

### 4. Xác nhận thành công
- **Đường dẫn**: `/Account/ResetPasswordConfirmation`
- **Chức năng**: Thông báo đặt lại mật khẩu thành công

## Luồng hoạt động

### Bước 1: Yêu cầu đặt lại mật khẩu
1. User click "Quên mật khẩu?" trên trang đăng nhập
2. Nhập email vào form
3. Click "Gửi link đặt lại mật khẩu"

### Bước 2: Nhận email
1. Hệ thống tạo token reset password
2. Gửi email chứa link đặt lại mật khẩu
3. Hiển thị trang xác nhận đã gửi email

### Bước 3: Đặt lại mật khẩu
1. User click link trong email
2. Nhập mật khẩu mới và xác nhận
3. Click "Đặt lại mật khẩu"

### Bước 4: Hoàn thành
1. Hệ thống lưu mật khẩu mới
2. Hiển thị trang xác nhận thành công
3. User có thể đăng nhập với mật khẩu mới

## Bảo mật

### Token Security
- Token được tạo bằng `GeneratePasswordResetTokenAsync()`
- Token có thời hạn 1 giờ
- Token chỉ sử dụng được 1 lần

### Email Security
- Không tiết lộ thông tin về user có tồn tại hay không
- Email chứa link an toàn với token
- Có thông báo về thời hạn token

### Password Requirements
- Mật khẩu mới phải có ít nhất 6 ký tự
- Có validation xác nhận mật khẩu
- Tuân thủ policy của Identity

## Cấu hình Email

### SMTP Settings
Đảm bảo cấu hình SMTP trong `appsettings.json`:

```json
{
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "EnableSsl": true,
    "UserName": "your-email@gmail.com",
    "Password": "your-app-password"
  }
}
```

### Email Template
Email được gửi với template HTML đẹp:
- Header với logo PhoneStore
- Thông tin rõ ràng về mục đích
- Button đặt lại mật khẩu
- Thông tin về thời hạn token
- Footer với thông tin liên hệ

## Các file đã thêm/cập nhật

### Controllers
- **`AccountController.cs`**: Thêm các action cho quên mật khẩu

### ViewModels
- **`ForgotPasswordViewModel.cs`**: Model cho form quên mật khẩu
- **`ResetPasswordViewModel.cs`**: Model cho form đặt lại mật khẩu

### Views
- **`ForgotPassword.cshtml`**: Trang nhập email
- **`ForgotPasswordConfirmation.cshtml`**: Trang xác nhận đã gửi email
- **`ResetPassword.cshtml`**: Trang đặt lại mật khẩu
- **`ResetPasswordConfirmation.cshtml`**: Trang xác nhận thành công

## Lưu ý quan trọng

### Cho Developer
1. **Cấu hình Email**: Đảm bảo SMTP được cấu hình đúng
2. **Testing**: Test với email thật để đảm bảo hoạt động
3. **Security**: Token có thời hạn, không lưu trữ vĩnh viễn

### Cho User
1. **Kiểm tra Spam**: Email có thể vào spam folder
2. **Thời hạn**: Link chỉ có hiệu lực trong 1 giờ
3. **Bảo mật**: Không chia sẻ link reset password với người khác

## Troubleshooting

### Email không gửi được
- Kiểm tra cấu hình SMTP
- Đảm bảo email và password đúng
- Kiểm tra firewall/antivirus

### Link không hoạt động
- Kiểm tra token có hết hạn chưa
- Đảm bảo URL đúng format
- Kiểm tra database connection

### Validation errors
- Đảm bảo mật khẩu đủ mạnh
- Kiểm tra email format
- Xác nhận mật khẩu khớp nhau 
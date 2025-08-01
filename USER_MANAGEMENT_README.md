# Hướng dẫn Quản lý Users và Roles

## Tính năng mới đã thêm

### 1. Quản lý Users
- **Đường dẫn**: `/Role/Users`
- **Chức năng**: Hiển thị danh sách tất cả users trong hệ thống
- **Thông tin hiển thị**:
  - ID User
  - Username
  - Email
  - Trạng thái xác nhận email
  - Số điện thoại
  - Roles hiện tại
  - Nút cấp/thu hồi quyền Admin
  - Nút xóa tài khoản

### 2. Cấp quyền Admin
- **Chức năng**: Admin có thể cấp quyền Admin cho bất kỳ user nào
- **Cách sử dụng**:
  1. Vào trang `/Role/Users`
  2. Tìm user cần cấp quyền
  3. Click nút "Cấp Admin" (icon +)
  4. Xác nhận hành động

### 3. Thu hồi quyền Admin
- **Chức năng**: Admin có thể thu hồi quyền Admin của user
- **Cách sử dụng**:
  1. Vào trang `/Role/Users`
  2. Tìm user có quyền Admin
  3. Click nút "Thu hồi Admin" (icon -)
  4. Xác nhận hành động

### 4. Xóa tài khoản User
- **Chức năng**: Admin có thể xóa tài khoản của user
- **Cách sử dụng**:
  1. Vào trang `/Role/Users`
  2. Tìm user cần xóa
  3. Click nút "Xóa User" (icon thùng rác)
  4. Xác nhận hành động
- **Bảo vệ**:
  - Không thể xóa tài khoản của chính mình
  - Không thể xóa admin duy nhất trong hệ thống
  - Có cảnh báo trước khi xóa

## Cách truy cập

### Từ Admin Dashboard:
1. Đăng nhập với tài khoản Admin
2. Vào Admin Dashboard (`/Admin`)
3. Click vào "Roles" trong menu
4. Click vào "Quản lý Users"

### Truy cập trực tiếp:
- URL: `/Role/Users`

## Bảo mật

- Chỉ Admin mới có thể truy cập trang này
- Có xác nhận trước khi thực hiện các hành động quan trọng
- Hiển thị thông báo thành công/lỗi sau mỗi hành động
- Bảo vệ khỏi xóa tài khoản của chính mình
- Bảo vệ khỏi xóa admin duy nhất

## Lưu ý

- Khi cấp quyền Admin cho user, user đó sẽ có toàn quyền truy cập vào Admin Dashboard
- Nên cẩn thận khi cấp quyền Admin cho user không đáng tin cậy
- Có thể thu hồi quyền Admin bất cứ lúc nào
- **Xóa tài khoản là hành động không thể hoàn tác**
- Nên cân nhắc kỹ trước khi xóa tài khoản user

## Tài khoản Admin mặc định

- **Email**: admin@phonestore.com
- **Password**: Admin123!
- **Role**: Admin

## Cấu trúc Code

### Controller: `RoleController.cs`
- `Users()`: Hiển thị danh sách users
- `AssignAdminRole()`: Cấp quyền Admin
- `RemoveAdminRole()`: Thu hồi quyền Admin
- `DeleteUser()`: Xóa tài khoản user

### View: `Users.cshtml`
- Hiển thị bảng danh sách users
- Form để cấp/thu hồi quyền Admin
- Form để xóa tài khoản user
- Thông báo kết quả hành động
- Giao diện cải thiện với icons và tooltips

### ViewModel: `UserRoleViewModel`
- Chứa thông tin user và roles
- Sử dụng để truyền dữ liệu từ controller đến view

## Giao diện cải thiện

### Icons và Tooltips
- Sử dụng Font Awesome icons cho các nút
- Tooltips hiển thị khi hover chuột
- Giao diện gọn gàng và dễ sử dụng

### Bảo vệ dữ liệu
- Kiểm tra user hiện tại trước khi xóa
- Kiểm tra số lượng admin trước khi xóa
- Thông báo lỗi rõ ràng cho từng trường hợp

### Responsive Design
- Bảng responsive cho mobile
- Buttons được nhóm lại để tiết kiệm không gian
- CSS tùy chỉnh cho giao diện đẹp hơn 
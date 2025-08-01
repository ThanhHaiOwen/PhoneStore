# Tính năng Đa ngôn ngữ (Localization) - PhoneStore

## Tổng quan
Project PhoneStore đã được tích hợp tính năng đa ngôn ngữ hỗ trợ tiếng Anh (en-US) và tiếng Việt (vi-VN).

## Cấu hình đã thực hiện

### 1. Cấu hình trong Program.cs
- Thêm `AddLocalization()` với `ResourcesPath = "Resources"`
- Cấu hình `RequestLocalizationOptions` với 2 culture: `en-US` và `vi-VN`
- Thêm middleware `UseRequestLocalization()` với `QueryStringRequestCultureProvider` và `CookieRequestCultureProvider`

### 2. Cấu trúc thư mục Resources
```
Resources/
├── Controllers.HomeController.en-US.resx
├── Controllers.HomeController.vi-VN.resx
├── Views.Home.About.en-US.resx
├── Views.Home.About.vi-VN.resx
├── Views.Home.Contact.en-US.resx
├── Views.Home.Contact.vi-VN.resx
├── Views.Home.Index.en-US.resx
├── Views.Home.Index.vi-VN.resx
├── Views.Shared._Layout.en-US.resx
└── Views.Shared._Layout.vi-VN.resx
```

### 3. Cập nhật Views
- Thêm `@inject IViewLocalizer Localizer` vào các view
- Thay thế chuỗi cứng bằng `@Localizer["KeyName"]`
- Cập nhật `_ViewImports.cshtml` với `@using Microsoft.AspNetCore.Mvc.Localization`

### 4. Cập nhật Controllers
- Inject `IStringLocalizer<HomeController>` vào HomeController
- Sử dụng `_localizer["KeyName"]` trong controller

### 5. Dropdown chọn ngôn ngữ
- Thêm dropdown trong `_Layout.cshtml` để chọn ngôn ngữ
- Sử dụng QueryString parameter `?culture=en-US` hoặc `?culture=vi-VN`
- Cookie được tự động lưu để duy trì lựa chọn ngôn ngữ

## Cách sử dụng

### 1. Chuyển đổi ngôn ngữ
- Sử dụng dropdown ở góc trên bên phải của navigation bar
- Chọn "English" cho tiếng Anh hoặc "Tiếng Việt" cho tiếng Việt
- Ngôn ngữ sẽ được lưu vào cookie và duy trì trong các lần truy cập tiếp theo

### 2. Thêm resource cho view mới
1. Tạo file `.resx` trong thư mục `Resources/` với tên theo format:
   - `Views.{Controller}.{Action}.en-US.resx`
   - `Views.{Controller}.{Action}.vi-VN.resx`

2. Thêm các cặp key-value vào file `.resx`:
```xml
<data name="WelcomeMessage" xml:space="preserve">
    <value>Welcome to our store</value>
</data>
```

3. Trong view, inject localizer và sử dụng:
```csharp
@inject IViewLocalizer Localizer
@Localizer["WelcomeMessage"]
```

### 3. Thêm resource cho controller mới
1. Tạo file `.resx` trong thư mục `Resources/` với tên theo format:
   - `Controllers.{ControllerName}.en-US.resx`
   - `Controllers.{ControllerName}.vi-VN.resx`

2. Inject localizer vào controller:
```csharp
private readonly IStringLocalizer<YourController> _localizer;

public YourController(IStringLocalizer<YourController> localizer)
{
    _localizer = localizer;
}
```

3. Sử dụng trong controller:
```csharp
ViewBag.Message = _localizer["WelcomeMessage"];
```

## Các file đã được cập nhật

### Views
- `Views/Shared/_Layout.cshtml` - Layout chính với dropdown ngôn ngữ
- `Views/Home/About.cshtml` - Trang giới thiệu
- `Views/Home/Contact.cshtml` - Trang liên hệ
- `Views/_ViewImports.cshtml` - Import localization

### Controllers
- `Controllers/HomeController.cs` - Thêm localization cho About, Contact, Error actions

### Resources
- `Resources/Views.Shared._Layout.en-US.resx` - Layout tiếng Anh
- `Resources/Views.Shared._Layout.vi-VN.resx` - Layout tiếng Việt
- `Resources/Controllers.HomeController.en-US.resx` - HomeController tiếng Anh
- `Resources/Controllers.HomeController.vi-VN.resx` - HomeController tiếng Việt
- `Resources/Views.Home.About.en-US.resx` - About view tiếng Anh
- `Resources/Views.Home.About.vi-VN.resx` - About view tiếng Việt
- `Resources/Views.Home.Contact.en-US.resx` - Contact view tiếng Anh
- `Resources/Views.Home.Contact.vi-VN.resx` - Contact view tiếng Việt
- `Resources/Views.Home.Index.en-US.resx` - Index view tiếng Anh
- `Resources/Views.Home.Index.vi-VN.resx` - Index view tiếng Việt

## Lưu ý quan trọng

1. **Encoding trong file .resx**: Sử dụng `©` thay vì `&copy;` để tránh lỗi XML
2. **HTML entities**: Sử dụng `&amp;` thay vì `&` trong file .resx
3. **Culture persistence**: Cookie được tự động lưu để duy trì lựa chọn ngôn ngữ
4. **Default culture**: Mặc định là `en-US`, có thể thay đổi trong `Program.cs`

## Test tính năng

1. Chạy project: `dotnet run`
2. Truy cập website
3. Sử dụng dropdown để chuyển đổi giữa tiếng Anh và tiếng Việt
4. Kiểm tra các trang: Home, About, Contact
5. Refresh trang để đảm bảo cookie hoạt động đúng

## Mở rộng

Để thêm ngôn ngữ mới (ví dụ: tiếng Trung):
1. Thêm culture mới vào `Program.cs`: `new CultureInfo("zh-CN")`
2. Tạo các file `.resx` tương ứng với suffix `zh-CN`
3. Thêm option vào dropdown trong `_Layout.cshtml`
4. Cập nhật các view và controller để sử dụng localization 
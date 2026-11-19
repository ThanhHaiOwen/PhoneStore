using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PhoneStore.ViewModels;
using System.Security.Claims;
using System;
using System.Linq;
using PhoneStore.Services;
using PhoneStore.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using PhoneStore.Data;
using Microsoft.EntityFrameworkCore;

namespace PhoneStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Log để debug
            Console.WriteLine($"Login attempt - Email: {model.Email}");
            
            if (ModelState.IsValid)
            {
                // Kiểm tra user có tồn tại không
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    Console.WriteLine("User not found");
                    ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }
                
                // Kiểm tra role của user trước khi kiểm tra email
                var userRoles = await _userManager.GetRolesAsync(user);
                
                // Chỉ kiểm tra email xác nhận nếu không phải Admin
                if (!userRoles.Contains("Admin") && !await _userManager.IsEmailConfirmedAsync(user))
                {
                    ModelState.AddModelError(string.Empty, "Bạn cần xác nhận email trước khi đăng nhập.");
                    return View(model);
                }
                
                Console.WriteLine($"User found: {user.UserName}");
                
                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
                
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản tạm thời bị khóa 15 phút do nhập sai mật khẩu nhiều lần. Vui lòng thử lại sau.");
                    return View(model);
                }

                if (result.Succeeded)
                {
                    // Nếu là Admin thì đăng nhập luôn
                    if (userRoles.Contains("Admin"))
                    {
                        await _signInManager.SignInAsync(user, model.RememberMe);
                        await LogActivity("Login", "User", user.Id.GetHashCode(), $"Admin đăng nhập: {user.Email}");
                        return RedirectToAction("Index", "Admin", new { area = "Admin" });
                    }
                    else if (userRoles.Contains("WarehouseStaff"))
                    {
                        var otp = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                        HttpContext.Session.SetString("OtpCode", otp);
                        HttpContext.Session.SetString("OtpEmail", user.Email);
                        HttpContext.Session.SetString("OtpUserId", user.Id);
                        HttpContext.Session.SetString("OtpRememberMe", model.RememberMe.ToString());
                        HttpContext.Session.SetString("OtpRoleRedirect", "WarehouseStaff");
                        HttpContext.Session.SetString("OtpCreatedAt", DateTime.UtcNow.ToString("o"));
                        try
                        {
                            var subject = "Mã xác thực OTP - PhoneStore";
                            var message = $@"<h2>Mã xác thực đăng nhập</h2><p>Mã OTP của bạn là: <b>{otp}</b></p><p>Mã có hiệu lực trong 5 phút.</p>";
                            await _emailSender.SendEmailAsync(user.Email, subject, message);
                            return RedirectToAction("VerifyOtp");
                        }
                        catch
                        {
                            await _signInManager.SignInAsync(user, model.RememberMe);
                            return RedirectToAction("Index", "Admin", new { area = "Admin" });
                        }
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, model.RememberMe);
                        await LogActivity("Login", "User", user.Id.GetHashCode(), $"Khách hàng đăng nhập: {user.Email}");
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }
            }
            else
            {
                Console.WriteLine($"ModelState invalid: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Log để debug
            Console.WriteLine($"Register attempt - Email: {model.Email}, FirstName: {model.FirstName}");
            
            if (ModelState.IsValid)
            {
                try
                {
                    var user = new ApplicationUser 
                    { 
                        UserName = model.Email, 
                        Email = model.Email, 
                        PhoneNumber = model.PhoneNumber,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        CreatedAt = DateTime.Now
                    };
                    
                    var result = await _userManager.CreateAsync(user, model.Password);
                    
                    if (result.Succeeded)
                    {
                        Console.WriteLine("User created successfully");
                        
                        // Tự động gán role "User" cho tài khoản mới
                        await _userManager.AddToRoleAsync(user, "User");

                        // Tạo token xác nhận email
                        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                        var callbackUrl = Url.Action(
                            "ConfirmEmail",
                            "Account",
                            new { userId = user.Id, code = code },
                            protocol: Request.Scheme);

                        // Gửi email xác nhận
                        var subject = "Xác nhận email - PhoneStore";
                        var message = $@"
                            <h2>Xác nhận email</h2>
                            <p>Chào {model.FirstName},</p>
                            <p>Vui lòng xác nhận email của bạn bằng cách nhấn vào liên kết dưới đây:</p>
                            <p><a href='{callbackUrl}'>Xác nhận email</a></p>
                            <p>Nếu bạn không đăng ký tài khoản, vui lòng bỏ qua email này.</p>";

                        await _emailSender.SendEmailAsync(user.Email, subject, message);

                        TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng kiểm tra email để xác nhận tài khoản.";
                        await LogActivity("Register", "User", user.Id.GetHashCode(), $"Khách hàng đăng ký: {user.Email}");

                        // Không tự động đăng nhập, chuyển về trang thông báo
                        return RedirectToAction("RegisterConfirmation");
                    }
                    else
                    {
                        Console.WriteLine($"User creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                    ModelState.AddModelError(string.Empty, $"Lỗi: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"ModelState invalid: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
            }

            return View(model);
        }

        // GET: ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // GET: TestEmail (tạm thời để debug)
        [HttpGet]
        public async Task<IActionResult> TestEmail()
        {
            try
            {
                Console.WriteLine("Testing email sending...");
                var subject = "Test Email - PhoneStore";
                var message = "<h2>Test Email</h2><p>This is a test email from PhoneStore.</p>";
                
                await _emailSender.SendEmailAsync("dangtronghoanganh16022004@gmail.com", subject, message);
                
                return Content("Email sent successfully! Check your inbox.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test email failed: {ex.Message}");
                return Content($"Email test failed: {ex.Message}");
            }
        }

        // POST: ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            Console.WriteLine($"ForgotPassword called with email: {model.Email}");
            
            if (ModelState.IsValid)
            {
                Console.WriteLine("ModelState is valid, searching for user...");
                var user = await _userManager.FindByEmailAsync(model.Email);
                
                if (user == null)
                {
                    Console.WriteLine($"User not found for email: {model.Email}");
                    // Không tiết lộ thông tin về user có tồn tại hay không
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }

                Console.WriteLine($"User found: {user.UserName}, EmailConfirmed: {await _userManager.IsEmailConfirmedAsync(user)}");
                
                if (!(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    Console.WriteLine("User email not confirmed, redirecting...");
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }

                // Tạo token để reset password
                Console.WriteLine("Generating password reset token...");
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Action("ResetPassword", "Account", 
                    new { userId = user.Id, code = code }, protocol: Request.Scheme);
                
                Console.WriteLine($"Generated callback URL: {callbackUrl}");

                // Gửi email
                var subject = "Đặt lại mật khẩu - PhoneStore";
                var message = $@"
                    <h2>Đặt lại mật khẩu</h2>
                    <p>Xin chào,</p>
                    <p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản PhoneStore.</p>
                    <p>Vui lòng click vào link bên dưới để đặt lại mật khẩu:</p>
                    <p><a href='{callbackUrl}' style='background-color: #007bff; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Đặt lại mật khẩu</a></p>
                    <p>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>
                    <p>Link này sẽ hết hạn sau 1 giờ.</p>
                    <p>Trân trọng,<br>Team PhoneStore</p>";

                Console.WriteLine("Attempting to send email...");
                try
                {
                    await _emailSender.SendEmailAsync(model.Email, subject, message);
                    Console.WriteLine("Email sent successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending email: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi gửi email. Vui lòng thử lại sau.");
                    return View(model);
                }

                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }
            else
            {
                Console.WriteLine($"ModelState invalid: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
            }

            return View(model);
        }

        // GET: ForgotPasswordConfirmation
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string? code = null)
        {
            return code == null ? View("Error") : View();
        }

        // POST: ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Không tiết lộ thông tin về user có tồn tại hay không
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: ResetPasswordConfirmation
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        // GET: Profile
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var model = new ProfileViewModel
            {
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                PostalCode = user.PostalCode,
                CurrentAvatar = user.AvatarPath
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // Cập nhật thông tin cơ bản
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.DateOfBirth = model.DateOfBirth;
            user.Address = model.Address;
            user.City = model.City;
            user.Country = model.Country;
            user.PostalCode = model.PostalCode;
            user.UpdatedAt = DateTime.Now;

            // Xử lý upload ảnh đại diện an toàn (kiểm tra đuôi file, kích thước & magic bytes)
            if (model.NewAvatar != null && model.NewAvatar.Length > 0)
            {
                var check = PhoneStore.Helpers.FileUploadValidator.ValidateImage(model.NewAvatar);
                if (!check.IsValid)
                {
                    ModelState.AddModelError("NewAvatar", check.ErrorMessage ?? "Ảnh đại diện không hợp lệ.");
                    return View(model);
                }

                var uploadsFolder = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars"));
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var fileName = $"{Guid.NewGuid():N}{check.SafeExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.NewAvatar.CopyToAsync(stream);
                }

                // Xóa ảnh cũ an toàn (chống Path Traversal: bắt buộc nằm trong uploadsFolder)
                if (!string.IsNullOrEmpty(user.AvatarPath))
                {
                    var oldAvatarPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.AvatarPath.TrimStart('/')));
                    if (oldAvatarPath.StartsWith(uploadsFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(oldAvatarPath))
                    {
                        System.IO.File.Delete(oldAvatarPath);
                    }
                }

                user.AvatarPath = $"/images/avatars/{fileName}";
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await LogActivity("UpdateProfile", "User", user.Id.GetHashCode(), $"Cập nhật thông tin cá nhân: {user.Email}");
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // GET: ChangePassword
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                // Đăng xuất user để yêu cầu đăng nhập lại với mật khẩu mới
                await _signInManager.SignOutAsync();
                TempData["SuccessMessage"] = "Mật khẩu đã được thay đổi thành công. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            Console.WriteLine("Logout method called");
            await _signInManager.SignOutAsync();
            Console.WriteLine("User signed out successfully");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> LogoutGet()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        private async Task LogActivity(string action, string? entity, int? entityId, string? description)
        {
            var userId = User.Identity?.Name ?? "Unknown";
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            using (var context = new PhoneStore.Data.ApplicationDbContext(HttpContext.RequestServices.GetService<Microsoft.EntityFrameworkCore.DbContextOptions<PhoneStore.Data.ApplicationDbContext>>()))
            {
                var log = new ActivityLog
                {
                    UserId = userId,
                    UserName = userId,
                    Action = action,
                    Entity = entity,
                    EntityId = entityId,
                    Description = description,
                    Timestamp = DateTime.Now,
                    IpAddress = ip
                };
                context.ActivityLogs.Add(log);
                await context.SaveChangesAsync();
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return View("Error");
            }
            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Xác nhận email thành công! Bạn có thể đăng nhập.";
                return RedirectToAction("Login");
            }
            else
            {
                TempData["ErrorMessage"] = "Xác nhận email thất bại!";
                return View("Error");
            }
        }

        [HttpGet]
        public IActionResult RegisterConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            var email = HttpContext.Session.GetString("OtpEmail");
            var createdAtStr = HttpContext.Session.GetString("OtpCreatedAt");
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(createdAtStr))
            {
                return RedirectToAction("Login");
            }
            DateTime createdAt = DateTime.Parse(createdAtStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
            DateTime expiresAt = createdAt.AddMinutes(5);
            ViewBag.OtpExpiresAt = expiresAt.ToUniversalTime().ToString("o");
            return View(new OtpViewModel { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(OtpViewModel model)
        {
            var sessionOtp = HttpContext.Session.GetString("OtpCode");
            var sessionEmail = HttpContext.Session.GetString("OtpEmail");
            var sessionUserId = HttpContext.Session.GetString("OtpUserId");
            var sessionRememberMe = HttpContext.Session.GetString("OtpRememberMe");
            var sessionRoleRedirect = HttpContext.Session.GetString("OtpRoleRedirect");

            if (string.IsNullOrEmpty(sessionOtp) || string.IsNullOrEmpty(sessionEmail) || string.IsNullOrEmpty(sessionUserId))
            {
                ModelState.AddModelError(string.Empty, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
                return View(model);
            }

            if (model.OtpCode == sessionOtp && model.Email == sessionEmail)
            {
                // Đăng nhập thành công
                var user = await _userManager.FindByIdAsync(sessionUserId);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản không tồn tại.");
                    return View(model);
                }
                await _signInManager.SignInAsync(user, sessionRememberMe == "True");
                await LogActivity("Login", "User", user.Id.GetHashCode(), $"Đăng nhập 2FA thành công: {user.Email}");
                // Xoá session OTP
                HttpContext.Session.Remove("OtpCode");
                HttpContext.Session.Remove("OtpEmail");
                HttpContext.Session.Remove("OtpUserId");
                HttpContext.Session.Remove("OtpRememberMe");
                HttpContext.Session.Remove("OtpRoleRedirect");
                HttpContext.Session.Remove("OtpCreatedAt"); // Xoá thời điểm tạo OTP
                if (sessionRoleRedirect == "WarehouseStaff")
                {
                    return RedirectToAction("Index", "Warehouse", new { area = "WarehouseStaff" });
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không đúng hoặc đã hết hạn.");
                return View(model);
            }
        }

        // POST: Account/ExternalLogin (Đăng nhập bằng Google)
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLogin(string provider, string? returnUrl = null)
        {
            var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
            if (!schemes.Any(s => string.Equals(s.Name, provider, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["ErrorMessage"] = "Đăng nhập bằng Google chưa được cấu hình ClientId & ClientSecret trong appsettings.json. Vui lòng thêm khóa Google OAuth để sử dụng!";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        // GET: Account/ExternalLoginCallback
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!string.IsNullOrEmpty(remoteError))
            {
                TempData["ErrorMessage"] = $"Lỗi từ nhà cung cấp đăng nhập: {remoteError}";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Không thể lấy thông tin đăng nhập từ Google. Vui lòng thử lại.";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            // Nếu tài khoản đã liên kết Google trước đó -> đăng nhập luôn
            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (signInResult.Succeeded)
            {
                var existingLinkedUser = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                if (existingLinkedUser != null)
                {
                    await LogActivity("Login", "User", existingLinkedUser.Id.GetHashCode(), $"Đăng nhập Google thành công: {existingLinkedUser.Email}");
                }
                return LocalRedirect(returnUrl);
            }

            // Lấy email từ tài khoản Google
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Tài khoản Google không cung cấp địa chỉ Email.";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? info.Principal.FindFirstValue(ClaimTypes.Name) ?? "Người dùng";
                var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "";

                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName,
                    CreatedAt = DateTime.Now
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    TempData["ErrorMessage"] = "Không thể tạo tài khoản từ Google: " + string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Login), new { returnUrl });
                }

                await _userManager.AddToRoleAsync(user, "User");
            }
            else if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
            }

            await _userManager.AddLoginAsync(user, info);
            await _signInManager.SignInAsync(user, isPersistent: false);
            await LogActivity("Login", "User", user.Id.GetHashCode(), $"Đăng nhập/Đăng ký Google thành công: {user.Email}");

            return LocalRedirect(returnUrl);
        }
    }
} 
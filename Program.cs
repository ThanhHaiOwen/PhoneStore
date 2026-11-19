using Microsoft.EntityFrameworkCore;
using PhoneStore.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.DataProtection;
using PhoneStore.Services;
using PhoneStore.Models;
using PhoneStore.Middleware;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Ẩn header Server của Kestrel để giảm lộ thông tin hệ thống
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
});

// Hỗ trợ biến môi trường PORT khi deploy lên Render / Railway / Fly.io
var cloudPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(cloudPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{cloudPort}");
}

// Lưu bền vững DataProtection Keys vào Volume (/app/data/keys) khi chạy trên Railway để cookie đăng nhập/CSRF không bị hỏng sau restart
if (Directory.Exists("/app/data"))
{
    var keysDir = new DirectoryInfo("/app/data/keys");
    if (!keysDir.Exists) keysDir.Create();
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(keysDir)
        .SetApplicationName("PhoneStore");
}

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Localization
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Add MVC with Localization
builder.Services.AddMvc()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Configure supported cultures
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("vi-VN")
};

// Add Entity Framework
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (connectionString.Contains(".db") || (connectionString.Contains("Data Source=") && !connectionString.Contains("Server=")))
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionString));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}

// Add Identity với chính sách mật khẩu & chống brute-force (Lockout)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Tăng cường bảo mật Cookie đăng nhập (HttpOnly, SameSite=Lax, Secure theo HTTPS)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__PhoneStore.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

// Configure External Cookie so Google OAuth works smoothly over http://localhost and https://
builder.Services.ConfigureExternalCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Add Google OAuth Authentication (tự động kích hoạt khi có ClientId & ClientSecret)
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            options.CallbackPath = "/signin-google";
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.Events.OnRemoteFailure = context =>
            {
                context.Response.Redirect("/Account/Login");
                context.HandleResponse();
                return Task.CompletedTask;
            };
        });
}

// Add Session (Cookie bảo mật HttpOnly + SameSite=Lax)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = "__PhoneStore.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.IsEssential = true;
});

// Configure SMTP Settings
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// Add Email Service
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<PhoneStore.Services.IVoucherService, PhoneStore.Services.VoucherService>();
builder.Services.AddHostedService<PhoneStore.Services.VoucherCleanupService>();
// Đã xóa đăng ký MomoPaymentService

// Add Lucky Wheel Service
builder.Services.AddScoped<ILuckyWheelService, LuckyWheelService>();

// Add Page View Log Service
builder.Services.AddScoped<IPageViewLogService, PageViewLogService>();

var app = builder.Build();

// Hỗ trợ HTTPS Reverse Proxy (Render / Railway / Fly.io) để Google OAuth nhận đúng https://
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeadersOptions.KnownNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

// Bật HTTP Security Headers (CSP, X-Frame-Options, nosniff, Referrer-Policy...) & Rate Limiting chống brute-force
app.UseSecurityHeaders();
app.UseSimpleRateLimiting();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (string.IsNullOrWhiteSpace(cloudPort))
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

// Add Request Localization Middleware
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("vi-VN"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new IRequestCultureProvider[]
    {
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider
        {
            CookieName = ".AspNetCore.Culture"
        }
    }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

// Add Theme Middleware
app.UseThemeMiddleware();

// Add Page View Logging Middleware
app.UsePageViewLogging();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!string.IsNullOrWhiteSpace(connectionString) && connectionString.Contains("Data Source=", StringComparison.OrdinalIgnoreCase))
    {
        var ds = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault(p => p.Trim().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
            ?.Split('=', 2)[1].Trim();
        if (!string.IsNullOrWhiteSpace(ds))
        {
            var dir = Path.GetDirectoryName(ds);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }
    }
    context.Database.EnsureCreated();

    // Seed role Admin nếu chưa có
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    
    Task.Run(async () => {
        // Tạo role Admin nếu chưa có
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Tạo role User (khách hàng) nếu chưa có
        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        // Tạo tài khoản admin mặc định nếu chưa có
        var adminUser = await userManager.FindByEmailAsync("admin@phonestore.com");
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = "admin@phonestore.com",
                Email = "admin@phonestore.com",
                EmailConfirmed = true
            };
            
            var initialAdminPass = Environment.GetEnvironmentVariable("ADMIN_INITIAL_PASSWORD");
            var result = await userManager.CreateAsync(adminUser, !string.IsNullOrWhiteSpace(initialAdminPass) ? initialAdminPass : "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
        else
        {
            // Đảm bảo user admin có role Admin
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Bổ sung thêm bộ Voucher Apple phong phú cho Vòng quay may mắn (không xóa dữ liệu cũ)
        var extraVouchers = new[]
        {
            new Voucher { Code = "MAC1TR", Type = VoucherType.FixedAmount, DiscountValue = 1000000, MinOrderTotal = 25000000, StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(3), GlobalUsageLimit = 50, PerUserUsageLimit = 1, IsActive = true },
            new Voucher { Code = "IPHONE300K", Type = VoucherType.FixedAmount, DiscountValue = 300000, MinOrderTotal = 10000000, StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(3), GlobalUsageLimit = 150, PerUserUsageLimit = 2, IsActive = true },
            new Voucher { Code = "AIRPODS200K", Type = VoucherType.FixedAmount, DiscountValue = 200000, MinOrderTotal = 3000000, StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(3), GlobalUsageLimit = 200, PerUserUsageLimit = 2, IsActive = true },
            new Voucher { Code = "PHUKIEN100K", Type = VoucherType.FixedAmount, DiscountValue = 100000, MinOrderTotal = 500000, StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(3), GlobalUsageLimit = 300, PerUserUsageLimit = 3, IsActive = true }
        };
        foreach (var v in extraVouchers)
        {
            if (!await context.Vouchers.AnyAsync(x => x.Code == v.Code))
            {
                context.Vouchers.Add(v);
            }
        }
        await context.SaveChangesAsync();

        // Seed dữ liệu test (khách hàng, đơn hàng Apple, đánh giá) nếu DB chưa có đơn hàng
        await DemoDataSeeder.SeedAsync(context, userManager);
    }).GetAwaiter().GetResult();
}

app.Run();

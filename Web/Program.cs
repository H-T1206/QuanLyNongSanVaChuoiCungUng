using Microsoft.AspNetCore.Authentication.Cookies;
using Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// ---------- ??ng nh?p b?ng cookie ----------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/XacThuc/DangNhap";              // ch?a ??ng nh?p ? chuy?n t?i ?ây
        o.AccessDeniedPath = "/XacThuc/KhongCoQuyen";   // sai vai trò ? chuy?n t?i ?ây
        o.Cookie.Name = "AgriSupply.DangNhap";
        o.Cookie.HttpOnly = true;                        // JavaScript không ??c ???c cookie
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromDays(7);         // b?ng th?i h?n refresh token
        o.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

// ---------- HttpClient g?i API ----------
var diaChiApi = new Uri(builder.Configuration["Api:BaseUrl"]
                        ?? throw new InvalidOperationException("Thi?u Api:BaseUrl trong appsettings.json"));

builder.Services.AddTransient<GanTokenHandler>();
builder.Services.AddHttpClient("ApiKhongToken", c => c.BaseAddress = diaChiApi);          // ch? dùng ?? làm m?i token
builder.Services.AddHttpClient<ApiClient>(c => c.BaseAddress = diaChiApi)
                .AddHttpMessageHandler<GanTokenHandler>();                                  // m?i l?i g?i khác

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();   // ??c cookie ? bi?t ai ?ang dùng Web
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
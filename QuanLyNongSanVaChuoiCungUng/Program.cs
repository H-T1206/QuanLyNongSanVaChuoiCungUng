using System.Text;
using System.Threading.RateLimiting;
using API.Middleware;
using BLL;
using DAL;
using DAL.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serilog ----------
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day));

// ---------- Kết nối CSDL ----------
var sqlCs = builder.Configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:SqlServer");
builder.Services.AddSingleton<IDbConnectionFactory>(new SqlConnectionFactory(sqlCs));

// ---------- Cấu hình JWT ----------
var cauHinhJwt = builder.Configuration.GetSection("Jwt").Get<CauHinhJwt>() ?? new CauHinhJwt();
if (string.IsNullOrWhiteSpace(cauHinhJwt.Key) || cauHinhJwt.Key.Length < 32)
    throw new InvalidOperationException("Thiếu Jwt:Key (tối thiểu 32 ký tự) trong appsettings.json");
builder.Services.AddSingleton(cauHinhJwt);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = cauHinhJwt.Issuer,
            ValidateAudience = true,
            ValidAudience = cauHinhJwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cauHinhJwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// ---------- Giới hạn tần suất đăng nhập (NFR-05) ----------
var dangNhapMoiPhut = builder.Configuration.GetValue("GioiHanTanSuat:DangNhapMoiPhut", 5);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("dang-nhap", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "khong-ro",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = dangNhapMoiPhut, Window = TimeSpan.FromMinutes(1) }));
});

// ---------- Đăng ký DAL, BLL ----------
builder.Services.AddScoped<IVaiTroRepository, VaiTroRepository>();
builder.Services.AddScoped<ITaiKhoanRepository, TaiKhoanRepository>();
builder.Services.AddScoped<ITokenLamMoiRepository, TokenLamMoiRepository>();
builder.Services.AddScoped<IVaiTroBusiness, VaiTroBusiness>();
builder.Services.AddScoped<IXacThucBusiness, XacThucBusiness>();
builder.Services.AddSingleton<ITokenService, TokenService>();

// ---------- Xử lý lỗi chung ----------
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ---------- Health check ----------
builder.Services.AddHealthChecks()
    .AddSqlServer(sqlCs, name: "sqlserver")
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!, name: "redis");

// ---------- Controller + Swagger ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AgriSupplyChain API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Dán access token (không cần chữ Bearer)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

// ---------- Tạo tài khoản Admin đầu tiên (FR-01) ----------
var emailAdmin = app.Configuration["AdminMacDinh:Email"];
if (!string.IsNullOrWhiteSpace(emailAdmin))
{
    using var scope = app.Services.CreateScope();
    try
    {
        await scope.ServiceProvider.GetRequiredService<IXacThucBusiness>().TaoAdminMacDinhAsync(
            emailAdmin,
            app.Configuration["AdminMacDinh:MatKhau"]!,
            app.Configuration["AdminMacDinh:HoTen"] ?? "Quản trị viên");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Không tạo được tài khoản Admin mặc định");
    }
}

app.Run();

public partial class Program { }
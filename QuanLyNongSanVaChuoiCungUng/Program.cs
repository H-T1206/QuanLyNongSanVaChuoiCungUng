using API.Middleware;
using API.Services;
using BLL;
using BLL.Interfaces;
using DAL;
using DAL.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model;
using Serilog;
using StackExchange.Redis;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;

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

// ---------- Redis ----------
var redisCs = builder.Configuration.GetConnectionString("Redis")
              ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Redis");
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var tuyChon = ConfigurationOptions.Parse(redisCs);
    tuyChon.AbortOnConnectFail = false;   // Redis chưa bật thì API vẫn khởi động được
    return ConnectionMultiplexer.Connect(tuyChon);
});

// ---------- Cấu hình JWT ----------
var cauHinhJwt = builder.Configuration.GetSection("Jwt").Get<CauHinhJwt>() ?? new CauHinhJwt();
if (string.IsNullOrWhiteSpace(cauHinhJwt.Key) || cauHinhJwt.Key.Length < 32)
    throw new InvalidOperationException("Thiếu Jwt:Key (tối thiểu 32 ký tự) trong appsettings.json");
builder.Services.AddSingleton(cauHinhJwt);

// ---------- Cấu hình email + đặt lại mật khẩu (3.2) ----------
builder.Services.AddSingleton(builder.Configuration.GetSection("Email").Get<CauHinhEmail>() ?? new CauHinhEmail());
builder.Services.AddSingleton(builder.Configuration.GetSection("DatLaiMatKhau").Get<CauHinhDatLaiMatKhau>()
                              ?? new CauHinhDatLaiMatKhau());

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;   // giữ nguyên tên claim: sub, email, name, role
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

// ---------- Giới hạn tần suất đăng nhập ----------
var dangNhapMoiPhut = builder.Configuration.GetValue("GioiHanTanSuat:DangNhapMoiPhut", 5);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("dang-nhap", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "khong-ro",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = dangNhapMoiPhut, Window = TimeSpan.FromMinutes(1) }));
});

// ---------- Đăng ký DAL, BLL ----------
builder.Services.AddHttpContextAccessor();                                             // 3.3
builder.Services.AddScoped<INguoiDungHienTai, NguoiDungHienTai>();                     // 3.3

builder.Services.AddScoped<IVaiTroRepository, VaiTroRepository>();
builder.Services.AddScoped<ITaiKhoanRepository, TaiKhoanRepository>();
builder.Services.AddScoped<ITokenLamMoiRepository, TokenLamMoiRepository>();
builder.Services.AddScoped<IMaDatLaiMatKhauRepository, MaDatLaiMatKhauRepository>();
builder.Services.AddScoped<INhatKyRepository, NhatKyRepository>();    
builder.Services.AddScoped<ISanPhamRepository, SanPhamRepository>();
builder.Services.AddScoped<ITrangTraiRepository, TrangTraiRepository>();
builder.Services.AddScoped<IDoiTacRepository, DoiTacRepository>();
builder.Services.AddScoped<ILoNongSanRepository, LoNongSanRepository>();
builder.Services.AddScoped<IGiayChungNhanRepository, GiayChungNhanRepository>();

builder.Services.AddScoped<IVaiTroBusiness, VaiTroBusiness>();
builder.Services.AddScoped<IXacThucBusiness, XacThucBusiness>();
builder.Services.AddScoped<IMatKhauBusiness, MatKhauBusiness>();
builder.Services.AddScoped<INhatKyBusiness, NhatKyBusiness>();                         // 3.3
builder.Services.AddScoped<ITaiKhoanBusiness, TaiKhoanBusiness>();        
builder.Services.AddScoped<ISanPhamBusiness, SanPhamBusiness>();
builder.Services.AddScoped<ITrangTraiBusiness, TrangTraiBusiness>();
builder.Services.AddScoped<IDoiTacBusiness, DoiTacBusiness>();
builder.Services.AddScoped<ILoNongSanBusiness, LoNongSanBusiness>();
builder.Services.AddScoped<IGiayChungNhanBusiness, GiayChungNhanBusiness>();
builder.Services.AddSingleton<ILuuTruTep>(
    new LuuTruTep(Path.Combine(builder.Environment.ContentRootPath, "TepTaiLen")));

builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IEmailService, SmtpEmailService>();
builder.Services.AddSingleton<IBoNhoDem, BoNhoDemRedis>();   // cache dùng Redis

// ---------- Xử lý lỗi chung ----------
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ---------- Health check ----------
builder.Services.AddHealthChecks()
    .AddSqlServer(sqlCs, name: "sqlserver")
    .AddRedis(redisCs, name: "redis");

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
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor
});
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

// ---------- Tạo tài khoản Admin đầu tiên ----------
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
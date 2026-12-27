using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---------- Bảng chuyển tiếp ----------
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// ---------- Kiểm tra JWT ở cửa vào (dùng đúng Key, Issuer, Audience như API) ----------
var jwt = builder.Configuration.GetSection("Jwt");
var khoa = jwt["Key"] ?? throw new InvalidOperationException("Thiếu Jwt:Key trong appsettings.json");

builder.Services.AddAuthentication()
    .AddJwtBearer("Bearer", o =>                    // tên "Bearer" khớp AuthenticationProviderKey trong ocelot.json
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(khoa)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
// ← THÊM: chỉ cho phép giao diện AngularJS ở Live Server gọi sang
builder.Services.AddCors(o => o.AddPolicy("GiaoDienAngular", p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:NguonDuocPhep").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));


// ---------- Ocelot ----------
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();
app.UseCors("GiaoDienAngular");

await app.UseOcelot();   // nhận mọi request và chuyển tiếp theo ocelot.json

app.Run();
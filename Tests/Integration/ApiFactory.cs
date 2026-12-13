using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.Integration
{
    public class ApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Jwt:Issuer", "AgriSupplyChain.API");
            builder.UseSetting("Jwt:Audience", "AgriSupplyChain.Web");
            builder.UseSetting("Jwt:Key", "khoa-jwt-chi-dung-cho-test-it-nhat-32-ky-tu-0123456789");
            builder.UseSetting("GioiHanTanSuat:DangNhapMoiPhut", "1000");
            builder.UseSetting("AdminMacDinh:Email", "");   // không tạo Admin, tránh kết nối SQL khi test
        }
    }
}
using System.Net;
using System.Net.Http.Headers;
using BLL;
using Microsoft.Extensions.DependencyInjection;
using Model;

namespace Tests.Integration
{
    public class LoNongSanApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        [Fact]
        public async Task DanhSach_KhongCoToken_TraVe401()
        {
            var response = await factory.CreateClient().GetAsync("/api/lo-nong-san");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // Admin chỉ được xem: không đăng ký lô, không tải giấy chứng nhận
        [Theory]
        [InlineData("/api/lo-nong-san")]
        [InlineData("/api/lo-nong-san/1/giay-chung-nhan")]
        public async Task Post_TokenAdmin_TraVe403(string diaChi)
        {
            var tokenService = factory.Services.GetRequiredService<ITokenService>();
            var (token, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = 1, Email = "admin@agrisupply.vn", HoTen = "Quản trị hệ thống", MaVaiTro = VaiTroHeThong.Admin });
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync(diaChi, null);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
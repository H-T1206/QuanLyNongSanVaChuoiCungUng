using System.Net;
using System.Net.Http.Headers;
using BLL;
using Microsoft.Extensions.DependencyInjection;
using Model;

namespace Tests.Integration
{
    public class TrangTraiApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        [Fact]
        public async Task DanhSach_KhongCoToken_TraVe401()
        {
            var response = await factory.CreateClient().GetAsync("/api/trang-trai");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task DanhSach_TokenDaiLy_TraVe403()
        {
            var tokenService = factory.Services.GetRequiredService<ITokenService>();
            var (token, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = 3, Email = "daily1@test.vn", HoTen = "Đại lý 1", MaVaiTro = VaiTroHeThong.DaiLy });
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("/api/trang-trai");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
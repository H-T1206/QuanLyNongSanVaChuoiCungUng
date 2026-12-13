using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BLL;
using Microsoft.Extensions.DependencyInjection;
using Model;

namespace Tests.Integration
{
    public class XacThucApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        [Fact]
        public async Task Toi_KhongCoToken_TraVe401()
        {
            var client = factory.CreateClient();

            var response = await client.GetAsync("/api/xac-thuc/toi");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Toi_CoTokenHopLe_TraVe200VaDungVaiTro()
        {
            var client = factory.CreateClient();
            var tokenService = factory.Services.GetRequiredService<ITokenService>();
            var (accessToken, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = 7, Email = "nongdan@test.vn", HoTen = "Nông dân B", MaVaiTro = "NONG_DAN" });
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync("/api/xac-thuc/toi");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var thongTin = await response.Content.ReadFromJsonAsync<ThongTinTaiKhoan>();
            Assert.Equal(7, thongTin!.Id);
            Assert.Equal("NONG_DAN", thongTin.VaiTro);
        }

        [Fact]
        public async Task DangKy_DuLieuKhongHopLe_TraVe400()
        {
            var client = factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/xac-thuc/dang-ky",
                new { email = "khong-phai-email", matKhau = "123", hoTen = "" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
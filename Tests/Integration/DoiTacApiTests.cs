using System.Net;
using System.Net.Http.Headers;
using BLL;
using Microsoft.Extensions.DependencyInjection;
using Model;

namespace Tests.Integration
{
    public class DoiTacApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        // Một test chạy 2 lần, mỗi lần một địa chỉ
        [Theory]
        [InlineData("/api/dai-ly")]
        [InlineData("/api/sieu-thi")]
        public async Task DanhSach_TokenNongDan_TraVe403(string diaChi)
        {
            var tokenService = factory.Services.GetRequiredService<ITokenService>();
            var (token, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = 2, Email = "nongdan1@test.vn", HoTen = "Nông dân 1", MaVaiTro = VaiTroHeThong.NongDan });
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync(diaChi);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}
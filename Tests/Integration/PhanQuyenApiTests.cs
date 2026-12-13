using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using BLL;
using DAL;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Model;
using Moq;

namespace Tests.Integration
{
    public class PhanQuyenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        // Tạo access token thật với vai trò bất kỳ, không cần đăng nhập
        private static string TaoToken(IServiceProvider services, int id, string vaiTro)
        {
            var tokenService = services.GetRequiredService<ITokenService>();
            var (token, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = id, Email = $"{vaiTro.ToLower()}@test.vn", HoTen = "Test", MaVaiTro = vaiTro });
            return token;
        }

        [Fact]
        public async Task DanhSachTaiKhoan_KhongCoToken_TraVe401()
        {
            var client = factory.CreateClient();

            var response = await client.GetAsync("/api/tai-khoan");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task DanhSachTaiKhoan_TokenNongDan_TraVe403()
        {
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                TaoToken(factory.Services, 2, VaiTroHeThong.NongDan));

            var response = await client.GetAsync("/api/tai-khoan");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task DanhSachTaiKhoan_TokenAdmin_TraVe200VaKhongLoMatKhauBam()
        {
            // Thay repository thật (cần SQL) bằng Mock trả 1 tài khoản
            var repo = new Mock<ITaiKhoanRepository>();
            repo.Setup(r => r.TimKiemAsync(It.IsAny<TimKiemTaiKhoanRequest>()))
                .ReturnsAsync(((IEnumerable<TaiKhoan>)
                [
                    new TaiKhoan { Id = 3, Email = "daily1@test.vn", HoTen = "Đại lý 1",
                                   MaVaiTro = "DAI_LY", MatKhauBam = "$2a$11$bi-mat" }
                ], 1));

            var factoryMock = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
                s.AddScoped(_ => repo.Object)));
            var client = factoryMock.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                TaoToken(factoryMock.Services, 1, VaiTroHeThong.Admin));

            var response = await client.GetAsync("/api/tai-khoan?trang=1&soDong=20");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("matKhauBam", json, StringComparison.OrdinalIgnoreCase);   // DTO không lộ mật khẩu

            var ketQua = JsonSerializer.Deserialize<KetQuaPhanTrang<TaiKhoanChiTiet>>(json, JsonSerializerOptions.Web);
            Assert.Equal(1, ketQua!.TongSoBanGhi);
            Assert.Equal("daily1@test.vn", Assert.Single(ketQua.DuLieu).Email);
        }
    }
}
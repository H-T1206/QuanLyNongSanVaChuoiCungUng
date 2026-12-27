using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BLL;
using DAL;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Model;
using Moq;

namespace Tests.Integration
{
    public class SanPhamApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        private static HttpClient TaoClient(WebApplicationFactory<Program> f, int id, string vaiTro)
        {
            var tokenService = f.Services.GetRequiredService<ITokenService>();
            var (token, _) = tokenService.TaoAccessToken(new TaiKhoan
            { Id = id, Email = $"{vaiTro.ToLower()}@test.vn", HoTen = "Test", MaVaiTro = vaiTro });

            var client = f.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        [Fact]
        public async Task ThemSanPham_TokenNongDan_TraVe403()
        {
            var client = TaoClient(factory, 2, VaiTroHeThong.NongDan);

            var response = await client.PostAsJsonAsync("/api/san-pham",
                new { ten = "Cà chua", donViTinh = "kg", soNgayBaoQuan = 10 });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task ThemSanPham_DuLieuSai_TraVe400()
        {
            var client = TaoClient(factory, 1, VaiTroHeThong.Admin);

            var response = await client.PostAsJsonAsync("/api/san-pham",
                new { ten = "", donViTinh = "kg", soNgayBaoQuan = 0 });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task DanhSachRutGon_TokenNongDan_DocDuoc200()
        {
            // Thay SQL và Redis bằng Mock để chạy được trên GitHub Actions
            var repo = new Mock<ISanPhamRepository>();
            repo.Setup(r => r.LayTatCaAsync()).ReturnsAsync(
                [new SanPham { Id = 1, Ma = "SP-0001", Ten = "Cà chua", DonViTinh = "kg", SoNgayBaoQuan = 10 }]);
            var boNhoDem = new Mock<IBoNhoDem>();
            boNhoDem.Setup(b => b.LayAsync<List<SanPhamRutGon>>(It.IsAny<string>()))
                    .ReturnsAsync((List<SanPhamRutGon>?)null);

            var factoryMock = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            {
                s.AddScoped(_ => repo.Object);
                s.AddSingleton(boNhoDem.Object);
            }));
            var client = TaoClient(factoryMock, 2, VaiTroHeThong.NongDan);

            var response = await client.GetAsync("/api/san-pham/tat-ca");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var danhSach = await response.Content.ReadFromJsonAsync<List<SanPhamRutGon>>();
            Assert.Equal("SP-0001", Assert.Single(danhSach!).Ma);
        }
    }
}
using System.Net;
using System.Net.Http.Json;
using DAL;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Model;
using Moq;

namespace Tests.Integration
{
    public class VaiTroApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public VaiTroApiTests(WebApplicationFactory<Program> factory)
        {
            // Thay repository thật bằng bản giả, để test chạy được cả trên GitHub (không có SQL Server)
            var repo = new Mock<IVaiTroRepository>();
            repo.Setup(r => r.LayTatCaAsync()).ReturnsAsync(new List<VaiTro>
            {
                new() { Id = 1, Ma = "ADMIN",    Ten = "Quản trị viên" },
                new() { Id = 2, Ma = "NONG_DAN", Ten = "Nông dân" },
                new() { Id = 3, Ma = "DAI_LY",   Ten = "Đại lý" },
                new() { Id = 4, Ma = "SIEU_THI", Ten = "Siêu thị" }
            });

            _factory = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
            {
                services.AddScoped(_ => repo.Object);
            }));
        }

        [Fact]
        public async Task GetVaiTro_TraVe200VaDu4VaiTro()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/vai-tro");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var data = await response.Content.ReadFromJsonAsync<List<VaiTro>>();
            Assert.NotNull(data);
            Assert.Equal(4, data!.Count);
        }

        [Fact]
        public async Task DuongDanKhongTonTai_TraVe404()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/khong-ton-tai");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
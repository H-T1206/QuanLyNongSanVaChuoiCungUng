using BLL;
using DAL;
using Model;
using Moq;

namespace Tests.Unit
{
    public class VaiTroBusinessTests
    {
        [Fact]
        public async Task LayTatCaAsync_TraVeDungDanhSachTuRepository()
        {
            // Arrange: tạo repository giả trả về 2 vai trò, không cần CSDL thật
            var repo = new Mock<IVaiTroRepository>();
            repo.Setup(r => r.LayTatCaAsync()).ReturnsAsync(new List<VaiTro>
            {
                new() { Id = 1, Ma = "ADMIN",    Ten = "Quản trị viên" },
                new() { Id = 2, Ma = "NONG_DAN", Ten = "Nông dân" }
            });
            var business = new VaiTroBusiness(repo.Object);

            // Act
            var ketQua = await business.LayTatCaAsync();

            // Assert
            Assert.Equal(2, ketQua.Count);
            Assert.Equal("ADMIN", ketQua[0].Ma);
            repo.Verify(r => r.LayTatCaAsync(), Times.Once);   // BLL gọi DAL đúng 1 lần
        }

        [Fact]
        public async Task LayTatCaAsync_KhiChuaCoDuLieu_TraVeDanhSachRong()
        {
            var repo = new Mock<IVaiTroRepository>();
            repo.Setup(r => r.LayTatCaAsync()).ReturnsAsync(new List<VaiTro>());
            var business = new VaiTroBusiness(repo.Object);

            var ketQua = await business.LayTatCaAsync();

            Assert.Empty(ketQua);
        }
    }
}
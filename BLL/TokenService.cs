using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace BLL
{
    public class TokenService(CauHinhJwt cauHinh) : ITokenService
    {
        public (string Token, DateTime HetHan) TaoAccessToken(TaiKhoan taiKhoan)
        {
            var hetHan = DateTime.UtcNow.AddMinutes(cauHinh.AccessTokenPhut);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, taiKhoan.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, taiKhoan.Email),
                new Claim("name", taiKhoan.HoTen),
                new Claim("role", taiKhoan.MaVaiTro),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var khoa = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cauHinh.Key));
            var token = new JwtSecurityToken(
                issuer: cauHinh.Issuer,
                audience: cauHinh.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: hetHan,
                signingCredentials: new SigningCredentials(khoa, SecurityAlgorithms.HmacSha256));

            return (new JwtSecurityTokenHandler().WriteToken(token), hetHan);
        }

        public string TaoRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        public string BamToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
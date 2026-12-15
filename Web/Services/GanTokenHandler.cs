using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using Web.Models;

namespace Web.Services
{
    // Chen vào giữa mọi request Web gửi tới API:
    //   1. Lấy access token trong cookie đăng nhập, gắn vào header Authorization
    //   2. Access token sắp hết hạn (< 1 phút) → tự gọi lam-moi-token, cập nhật cookie
    //   3. API vẫn trả 401 (bị khoá, bị thu hồi) → đăng xuất người dùng khỏi Web
    public class GanTokenHandler(IHttpContextAccessor accessor, IHttpClientFactory httpClientFactory)
        : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var ctx = accessor.HttpContext;
            var daDangNhap = ctx?.User.Identity?.IsAuthenticated == true;

            if (daDangNhap)
            {
                var accessToken = await LayAccessTokenConHanAsync(ctx!);
                if (accessToken is not null)
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            var response = await base.SendAsync(request, ct);

            if (daDangNhap && response.StatusCode == HttpStatusCode.Unauthorized)
                await ctx!.SignOutAsync();   // token không còn hiệu lực → bắt đăng nhập lại

            return response;
        }

        private async Task<string?> LayAccessTokenConHanAsync(HttpContext ctx)
        {
            var dangNhap = await ctx.AuthenticateAsync();
            var thuocTinh = dangNhap.Properties;
            if (!dangNhap.Succeeded || thuocTinh is null) return null;

            var accessToken = thuocTinh.GetTokenValue("access_token");
            var hetHan = DateTimeOffset.Parse(thuocTinh.GetTokenValue("expires_at") ?? "2000-01-01",
                                              CultureInfo.InvariantCulture);

            // Còn hơn 1 phút thì dùng luôn
            if (accessToken is not null && hetHan > DateTimeOffset.UtcNow.AddMinutes(1))
                return accessToken;

            // Sắp hết hạn → làm mới. Dùng HttpClient KHÔNG có handler này để tránh gọi lồng vô hạn
            var refreshToken = thuocTinh.GetTokenValue("refresh_token");
            if (refreshToken is null) return null;

            var client = httpClientFactory.CreateClient("ApiKhongToken");
            using var response = await client.PostAsJsonAsync("api/xac-thuc/lam-moi-token", new { refreshToken });
            if (!response.IsSuccessStatusCode)
            {
                await ctx.SignOutAsync();
                return null;
            }

            var moi = await response.Content.ReadFromJsonAsync<KetQuaDangNhap>();
            if (moi is null) return null;

            // Ghi cặp token mới vào cookie
            thuocTinh.UpdateTokenValue("access_token", moi.AccessToken);
            thuocTinh.UpdateTokenValue("refresh_token", moi.RefreshToken);
            thuocTinh.UpdateTokenValue("expires_at", moi.AccessTokenHetHan.ToString("o", CultureInfo.InvariantCulture));
            await ctx.SignInAsync(dangNhap.Principal!, thuocTinh);

            return moi.AccessToken;
        }
    }
}
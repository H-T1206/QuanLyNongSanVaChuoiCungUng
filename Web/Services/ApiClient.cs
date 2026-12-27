using System.Net;
using System.Net.Http.Json;
using Web.Models;

namespace Web.Services
{
    // Mọi lời gọi API của Web đều đi qua lớp này
    public class ApiClient(HttpClient http)
    {
        public Task<KetQuaApi<T>> GetAsync<T>(string duongDan)
            => GuiAsync<T>(() => http.GetAsync(duongDan));

        public Task<KetQuaApi<T>> PostAsync<T>(string duongDan, object? duLieu)
            => GuiAsync<T>(() => http.PostAsJsonAsync(duongDan, duLieu));

        public Task<KetQuaApi<T>> PutAsync<T>(string duongDan, object? duLieu = null)
            => GuiAsync<T>(() => duLieu is null
                ? http.PutAsync(duongDan, null)
                : http.PutAsJsonAsync(duongDan, duLieu));
        public Task<KetQuaApi<T>> DeleteAsync<T>(string duongDan)
            => GuiAsync<T>(() => http.DeleteAsync(duongDan));

        private static async Task<KetQuaApi<T>> GuiAsync<T>(Func<Task<HttpResponseMessage>> gui)
        {
            HttpResponseMessage response;
            try
            {
                response = await gui();
            }
            catch (HttpRequestException)
            {
                return KetQuaApi<T>.Loi(503, "Không kết nối được tới máy chủ API. Kiểm tra API đã chạy chưa.");
            }

            using (response)
            {
                var ma = (int)response.StatusCode;

                if (response.IsSuccessStatusCode)
                {
                    // 204 No Content: không có dữ liệu để đọc
                    if (response.StatusCode == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
                        return KetQuaApi<T>.OK(ma, default);
                    return KetQuaApi<T>.OK(ma, await response.Content.ReadFromJsonAsync<T>());
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized && response.Content.Headers.ContentLength == 0)
                    return KetQuaApi<T>.Loi(ma, "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại");
                if (response.StatusCode == HttpStatusCode.Forbidden && response.Content.Headers.ContentLength == 0)
                    return KetQuaApi<T>.Loi(ma, "Bạn không có quyền thực hiện thao tác này");
                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                    return KetQuaApi<T>.Loi(ma, "Bạn thao tác quá nhanh, vui lòng thử lại sau 1 phút");

                // Các lỗi còn lại: đọc ProblemDetails
                try
                {
                    var loi = await response.Content.ReadFromJsonAsync<ChiTietLoiApi>();
                    return KetQuaApi<T>.Loi(ma, loi?.Title ?? "Đã xảy ra lỗi", loi?.Errors);
                }
                catch
                {
                    return KetQuaApi<T>.Loi(ma, "Đã xảy ra lỗi");
                }
            }
        }
    }
}
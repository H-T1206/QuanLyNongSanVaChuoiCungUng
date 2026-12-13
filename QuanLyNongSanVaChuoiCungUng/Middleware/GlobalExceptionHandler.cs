using BLL;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
        {
            var problem = new ProblemDetails { Instance = ctx.Request.Path };

            if (ex is NghiepVuException nv)
            {
                logger.LogWarning("Lỗi nghiệp vụ {MaTrangThai} tại {Path}: {ThongBao}",
                    nv.MaTrangThai, ctx.Request.Path, nv.Message);
                problem.Status = nv.MaTrangThai;
                problem.Title = nv.Message;
            }
            else
            {
                logger.LogError(ex, "Lỗi chưa xử lý tại {Path}", ctx.Request.Path);
                problem.Status = StatusCodes.Status500InternalServerError;
                problem.Title = "Đã xảy ra lỗi hệ thống";
            }

            problem.Extensions["traceId"] = ctx.TraceIdentifier;
            ctx.Response.StatusCode = problem.Status.Value;
            await ctx.Response.WriteAsJsonAsync(problem, ct);
            return true;
        }
    }
}
using Serilog;
using System.Net;
using System.Text.Json;

namespace Nine_CRM_API.MiddleWare
{

    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            Log.Error(ex, "Unhandled exception occurred");

            var response = new
            {
                Message = ex.Message,
                Detail = ex.InnerException?.Message,
                Path = context.Request.Path
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
          

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}

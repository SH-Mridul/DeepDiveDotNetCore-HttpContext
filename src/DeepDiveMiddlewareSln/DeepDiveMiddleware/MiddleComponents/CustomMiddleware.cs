
namespace DeepDiveMiddleware.MiddleComponents
{
    public class CustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try { 
                context.Response.ContentType = "text/html";
                await next(context);
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsync($"An error occurred: {ex.Message}");
            }
        }
    }
}

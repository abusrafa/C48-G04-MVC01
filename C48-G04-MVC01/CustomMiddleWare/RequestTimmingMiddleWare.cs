using System.Diagnostics;

namespace C48_G04_MVC01.CustomMiddleWare
{
    public class RequestTimmingMiddleWare
    {
        private readonly RequestDelegate _next;

        public RequestTimmingMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            await _next(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path}:+" + $"{watch.ElapsedMilliseconds} ms");
        }
    }
}

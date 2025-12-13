using System.Diagnostics;

namespace WebApplication1.MiddleWare
{
    public class ProfilingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ProfilingMiddleware> _logger;

        public ProfilingMiddleware(RequestDelegate next,ILogger<ProfilingMiddleware> logger)
        {
         _next = next;
          _logger = logger;
        }

        //    var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
        //_logger.LogInformation("Request {Method} {Path} executed in {ElapsedMilliseconds} ms",
        //        context.Request.Method,
        //        context.Request.Path,
        //        elapsedMilliseconds);

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try 
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
                _logger.LogInformation("Request {Method} {Path} executed in {Elapsed} ms",
                    context.Request.Method,
                    context.Request.Path,
                    elapsedMilliseconds);

            }






        }
    }
}

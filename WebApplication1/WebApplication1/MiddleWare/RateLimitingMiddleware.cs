namespace WebApplication1.MiddleWare
{
    public class RateLimitingMiddleware
    {

        private readonly RequestDelegate _next;

        // static = shared بين كل ال Threads
        private static int _requestCount = 0;
        private static DateTime _lastRequestDate = DateTime.Now;


        private const int LIMIT = 5;
        private const int WINDOW_SECONDS = 10;

        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _requestCount++;
            if (DateTime.Now.Subtract(_lastRequestDate).TotalSeconds > WINDOW_SECONDS) //timw>10s
            {
                _requestCount = 1;
                _lastRequestDate = DateTime.Now;
                await _next(context);
            }

            else
            {
                if (_requestCount > LIMIT)
                {
                    _lastRequestDate = DateTime.Now;
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.Response.WriteAsync("Rate limit exceeded. Try again later.");

                }

                else
                {
                    _lastRequestDate = DateTime.Now;
                    await _next(context);


                }

            }

        }


    }
}


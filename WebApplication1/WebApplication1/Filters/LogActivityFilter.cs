using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication1.Filters
{
    public class LogActivityFilter : IAsyncActionFilter
    {

        private readonly ILogger<LogActivityFilter> _logger;

        public LogActivityFilter(ILogger<LogActivityFilter> logger)
        {
            _logger = logger;
        }
        

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            _logger.LogInformation("(Async) Executing Action '{ActionName}' On Conroller `{Controller}`  is executing at ` {Time}` With Arguments: `{Arguments}`"
              , context.ActionDescriptor.DisplayName, context.Controller, DateTime.UtcNow, context.ActionArguments);
            foreach (var arg in context.ActionArguments)
            {
                _logger.LogInformation("Argument: `{ArgumentName}` = `{ArgumentValue}`", arg.Key, arg.Value);
            }
            await next();
            _logger.LogInformation("(Async) Executing Action `{ActionName}` finished on Controller: `{controller}`"
                , context.ActionDescriptor.DisplayName, context.Controller);
        }
    }
}

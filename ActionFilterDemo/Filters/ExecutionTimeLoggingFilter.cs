using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ActionFilterDemo.Filters
{
    // Custom asynchronous action filter inheriting from ActionFilterAttribute
    public class ExecutionTimeLoggingFilter : ActionFilterAttribute
    {
        // Stopwatch instance to measure elapsed time; nullable to allow re-initialization
        private Stopwatch? _stopwatch;
        // Logger instance to log execution time info, injected via constructor
        private readonly ILogger<ExecutionTimeLoggingFilter> _logger;
        // Constructor receives ILogger<ExecutionTimeLoggingFilter> via Dependency Injection
        public ExecutionTimeLoggingFilter(ILogger<ExecutionTimeLoggingFilter> logger)
        {
            _logger = logger; // Assign logger to private field
        }
        // Asynchronous override method that runs before and after the action method execution
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Start a new Stopwatch to begin timing the action execution
            _stopwatch = Stopwatch.StartNew();
            // Invoke the next delegate/middleware in the pipeline which runs the action method
            var executedContext = await next();
            // Stop the Stopwatch after action execution completes
            _stopwatch.Stop();
            // Get the display name of the action method being executed (for logging)
            var actionName = context.ActionDescriptor.DisplayName;
            // Log the elapsed time in milliseconds for the action execution
            _logger.LogInformation($"Execution Time for {actionName} : {_stopwatch.ElapsedMilliseconds} ms");
        }
    }
}

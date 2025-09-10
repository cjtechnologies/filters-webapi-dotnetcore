using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace FiltersDemo.Filters
{
    public class ExecutionTimeLoggingFilter : IActionFilter
    {
        private readonly ILogger<ExecutionTimeLoggingFilter> _logger;
        private Stopwatch? _stopwatch;

        // Constructor injection of logger
        public ExecutionTimeLoggingFilter(ILogger<ExecutionTimeLoggingFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("Action execution started.");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();
            _logger.LogInformation($"Action executed in {_stopwatch?.ElapsedMilliseconds} ms.");
        }
    }
}
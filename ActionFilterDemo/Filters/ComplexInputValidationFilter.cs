using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ActionFilterDemo.Filters
{
    // Custom asynchronous action filter implementing IAsyncActionFilter interface
    public class ComplexInputValidationFilter : IAsyncActionFilter
    {
        // This method runs asynchronously before and after the action method execution
        // 'context' gives info about the current request and action arguments
        // 'next' delegate is used to invoke the next action filter or action method itself
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Try to get the "StartDate" argument from the action method parameters
            // and assign it to 'startDateObj' if it exists
            // Similarly, try to get "EndDate" argument and assign to 'endDateObj'
            if (context.ActionArguments.TryGetValue("StartDate", out var startDateObj) &&
                context.ActionArguments.TryGetValue("EndDate", out var endDateObj) &&
                // Check if both objects are of type DateTime, and cast them accordingly
                startDateObj is DateTime startDate && endDateObj is DateTime endDate)
            {
                // Validate that StartDate is NOT later than EndDate
                if (startDate > endDate)
                {
                    // If validation fails, set the context.Result to a BadRequestObjectResult
                    // This creates a 400 Bad Request HTTP response with a JSON payload
                    context.Result = new BadRequestObjectResult(new
                    {
                        Status = 400,
                        Message = "StartDate cannot be later than EndDate."
                    });
                    // Short-circuit the pipeline here, preventing the action method from executing
                    return;
                }
            }
            // If validation passes or parameters don't exist, proceed to next filter or action method
            await next();
        }
    }
}

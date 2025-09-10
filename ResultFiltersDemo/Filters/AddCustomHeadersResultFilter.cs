using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ResultFiltersDemo.Filters
{
    // Custom Result Filter that adds or modifies HTTP headers in the response
    public class AddCustomHeadersResultFilter : ResultFilterAttribute
    {
        // This method runs just before the action result executes (before response is sent)
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            Console.WriteLine("AddCustomHeadersResultFilter");
            // Get the HttpResponse object from the current HTTP context
            var response = context.HttpContext.Response;

            // Add a custom header "X-API-Version" with value "1.0" if it is not already present
            if (!response.Headers.ContainsKey("X-API-Version"))
            {
                response.Headers["X-API-Version"] = "1.0";
            }

            // Conditionally add Cache-Control header only for:
            // 1. HTTP GET requests (safe to cache)
            // 2. Responses where the result is an ObjectResult (typical JSON result)
            // 3. The response status code is 200 OK (success)
            if (context.HttpContext.Request.Method == "GET" &&
                context.Result is ObjectResult objectResult &&
                (objectResult.StatusCode ?? 200) == 200)
            {
                // Add Cache-Control header to indicate public caching with max age of 3600 seconds (1 hour)
                response.Headers["Cache-Control"] = "public, max-age=3600";
            }

            // Call base method to ensure any base class logic is executed
            base.OnResultExecuting(context);
        }
    }
}
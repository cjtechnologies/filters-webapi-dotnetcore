using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ResourceFilterDemo.Filters
{
    // Custom attribute that implements a synchronous resource filter to validate API key presence
    // Can be applied to controllers or actions as an attribute
    public class ApiKeyValidationResourceFilterAttribute : Attribute, IResourceFilter
    {
        // Name of the HTTP header expected to contain the API key
        private const string ApiKeyHeaderName = "X-API-KEY";
        private const string ApiKey = "24adbef4-a966-405f-8666-5c92661cfeb3";
        // This method runs before the action method executes
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            // Access the collection of HTTP request headers
            var headers = context.HttpContext.Request.Headers;
            // Try to get the value of the API key header
            var keyAvailable = headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey);
            // If the header is missing or empty, extractedApiKey will be null or empty
            //if (!headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            if (!keyAvailable)
            {
                // Prepare a JSON payload indicating unauthorized access due to missing API key
                var payload = new
                {
                    Status = 401,
                    Message = "Unauthorized: Missing API Key."
                };
                // Set the HTTP response immediately to 401 Unauthorized with the payload
                // This short-circuits the request pipeline and prevents the action from executing
                context.Result = new JsonResult(payload)
                {
                    StatusCode = 401
                };
                // Return to stop further processing of the request
                return;
            } else if (string.IsNullOrWhiteSpace(extractedApiKey) || !string.Equals(extractedApiKey, ApiKey, StringComparison.OrdinalIgnoreCase))
            {
                // Prepare a JSON payload indicating unauthorized access due to empty API key
                var payload = new
                {
                    Status = 401,
                    Message = "Unauthorized: Invalid or Empty API Key."
                };
                // Set the HTTP response immediately to 401 Unauthorized with the payload
                // This short-circuits the request pipeline and prevents the action from executing
                context.Result = new JsonResult(payload)
                {
                    StatusCode = 401
                };
                // Return to stop further processing of the request
                return;
            }
            // If API key header is present, no action is taken here and the request proceeds
        }
        // This method runs after the action method executes
        // No post-processing is needed in this filter for after the action execution
        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            // No implementation needed here
        }
    }
}

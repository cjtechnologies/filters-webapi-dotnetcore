using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ActionFilterDemo.Filters
{
    // Custom action filter inheriting from ActionFilterAttribute for easy attribute usage
    public class APIResponseWrapperFilter : ActionFilterAttribute
    {
        // This method runs after the action method has executed
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            // Check if the action returned an ObjectResult (typical JSON/data response)
            if (context.Result is ObjectResult objectResult)
            {
                // Create a new anonymous object to wrap the original response value
                // Standardizing the response format to include Status, Message, and Data fields
                var wrappedResponse = new
                {
                    Status = objectResult.StatusCode ?? 200, // Use existing status code or default to 200 OK
                    Message = "Success",                      // Fixed success message
                    Data = objectResult.Value                 // Original response data payload
                };
                // Replace the original result with a new JsonResult wrapping the standardized response
                context.Result = new JsonResult(wrappedResponse)
                {
                    StatusCode = objectResult.StatusCode // Preserve the original status code in the new response
                };
            }
            // If the action returned an EmptyResult (no content to send)
            else if (context.Result is EmptyResult)
            {
                // Create a wrapped response indicating no content
                var wrappedResponse = new
                {
                    Status = 204,          // HTTP 204 No Content status
                    Message = "No content",// Informative message for no content
                    Data = null as object  // Null data payload
                };
                // Replace the original EmptyResult with a JsonResult wrapping the standardized no-content response
                context.Result = new JsonResult(wrappedResponse)
                {
                    StatusCode = 204       // Set HTTP status to 204 No Content
                };
            }
            // Call the base method to ensure any additional processing is performed
            base.OnActionExecuted(context);
        }
    }
}

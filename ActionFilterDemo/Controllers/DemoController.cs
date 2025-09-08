using ActionFilterDemo.Filters;
using ActionFilterDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ActionFilterDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        [HttpPost("login")]
        [APIResponseWrapperFilter]
        public IActionResult Login(LoginRequest request)
        {
            // request.UserName == "admin"
            // request.Password == "12345"
            if (request.UserName != "admin" || request.Password != "1")
            {
                return Unauthorized(new { Message = "Invalid credentials" });
            }
            return Ok(new { Name = "admin", Roles = new List<string> { "Admin","Manager","Incharge" }, AllowedMenus = new List<string> { "Inventory", "Accounts" } });
        }
        // This endpoint demonstrates Request and Response Logging
        // The RequestResponseLoggingFilter is applied here using TypeFilter attribute for dependency injection support
        [HttpGet("log-request-response")]                      // HTTP GET method mapped to route api/demo/log-request-response
        [TypeFilter(typeof(RequestResponseLoggingFilter))]    // Attach the custom RequestResponseLoggingFilter to this action
        public IActionResult LogRequestResponseDemo([FromQuery] string sampleParam)  // Accepts a query string parameter 'sampleParam'
        {
            // Return HTTP 200 OK with a simple JSON response confirming logging worked and echoing the query param
            return Ok(new { Message = "Request and response logged successfully.", Param = sampleParam });
        }


        // This endpoint demonstrates Input Validation filter usage
        // ComplexInputValidationFilter applied via TypeFilter attribute for DI
        [HttpGet("validate-input")]                             // HTTP GET method mapped to api/demo/validate-input
        [TypeFilter(typeof(ComplexInputValidationFilter))]     // Attach ComplexInputValidationFilter to validate inputs before action runs
        public IActionResult ValidateInputDemo([FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate) // Accepts StartDate and EndDate query parameters
        {
            // Return 200 OK with a JSON confirming successful validation and echoing the input dates
            return Ok(new { Message = "Input validated successfully.", StartDate, EndDate });
        }


        // This endpoint demonstrates Standardized API Response Wrapping
        // Uses the APIResponseWrapperFilter attribute directly for automatic response formatting
        [HttpGet("standardized-response")]                       // HTTP GET method mapped to api/demo/standardized-response
        [APIResponseWrapperFilter]                               // Apply the custom attribute filter that wraps the response in a standard format
        public IActionResult StandardizedResponseDemo()
        {
            // Sample data object returned from the action method
            var data = new { Value = 123, Description = "Some data", SomeName = "Some Name" };
            // Return 200 OK with the sample data; response filter will wrap this automatically
            return Ok(data);
        }


        // This endpoint demonstrates Execution Time Logging filter usage
        // ExecutionTimeLoggingFilter applied via TypeFilter attribute to measure execution duration
        [HttpGet("execution-time")]                              // HTTP GET method mapped to api/demo/execution-time
        [TypeFilter(typeof(ExecutionTimeLoggingFilter))]        // Attach the custom execution time logging filter
        public IActionResult ExecutionTimeDemo()
        {
            // Simulate processing delay of 500 milliseconds to mimic some workload
            Thread.Sleep(500);
            // Return 200 OK with a simple confirmation message
            return Ok(new { Message = "Execution time logged." });
        }
    }
}

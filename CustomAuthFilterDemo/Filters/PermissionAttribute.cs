using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CustomAuthFilterDemo.Filters
{
    // Custom authorization attribute to restrict API access based on business hours
    // Inherits from AuthorizeAttribute and implements IAuthorizationFilter for synchronous authorization logic
    public class PermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly string[] _all; // User must have all of these permissions
        private readonly string[] _any; // User must have at least one of these permissions
        public PermissionAttribute(string[]? all = null, string[]? any = null)
        {
            _all = all ?? [];
            _any = any ?? [];
        }

        // This method is called during request processing to perform authorization check
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Get the current user principal from the HTTP context
            var user = context.HttpContext.User;
            // Check if the user is NOT authenticated (null or not authenticated)
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                // Return 401 Unauthorized with a standardized JSON error response
                context.Result = CreateJsonResponse(
                    401,                                   // HTTP status code
                    "Unauthorized",                        // Error type string
                    "Authentication is required to access this resource."  // Human-readable message
                );
                return; // Stop further pipeline execution
            }
            var userPermissions = user.Claims
                    .Where(c => c.Type == "Permissions")
                    .Select(c => c.Value)
                    .ToHashSet();

            if (_all.Length > 0 && !_all.All(p => userPermissions.Contains(p)))
            {
                context.Result = CreateJsonResponse(
                    403,
                    "Forbidden",
                    $"Access requires all of the following permissions: {string.Join(", ", _all)}"
                );
                return;
            }

            if (_any.Length > 0 && !_any.Any(p => userPermissions.Contains(p)))
            {
                context.Result = CreateJsonResponse(
                    403,
                    "Forbidden",
                    $"Access requires at least one of the following permissions: {string.Join(", ", _any)}"
                );
                return;
            }
            // If method has not decorated with [Permission(all: [], any: [])], user is authenticated and request proceeds normally
        }
        // Helper method to generate consistent JSON error responses with given status code, error, and message
        private JsonResult CreateJsonResponse(int statusCode, string error, string message)
        {
            // Create anonymous object to hold the response payload
            var jsonPayload = new
            {
                Status = statusCode, // HTTP status code e.g. 401 or 403
                Error = error,       // Error string like "Unauthorized" or "Forbidden"
                Message = message    // Human-readable explanation for client
            };
            // Return a JsonResult with the payload and specified HTTP status code
            return new JsonResult(jsonPayload)
            {
                StatusCode = statusCode
            };
        }

    }
}

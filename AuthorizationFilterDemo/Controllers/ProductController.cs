using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthorizationFilterDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // Public endpoint - no authentication required
        [HttpGet("public")]
        [AllowAnonymous] // Allows anyone (even unauthenticated users) to access this endpoint
        public IActionResult Public()
        {
            return Ok("This is a public endpoint accessible to everyone.");
        }

        // Authenticated users only - no role restriction
        [HttpGet("authenticated")]
        [Authorize] // Requires a valid JWT token (any authenticated user)
        public IActionResult Authenticated()
        {
            return Ok($"Hello {User.Identity?.Name}, you are authenticated.");
        }

        // Single Role Authorization - Admin only
        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")] // Only users with "Admin" role can access this endpoint
        public IActionResult AdminOnly()
        {
            var claims = User.Claims;
            foreach (var claim in claims)
            {
                Console.WriteLine($"{claim.Type} - {claim.Value}");
            }

            var permissions = claims.Where(c => c.Type == "Permissions")
                                            .Select(c => c.Value)
                                            .ToList();
            Console.WriteLine(string.Join(", ", permissions));
            return Ok("This endpoint is restricted to Admin role users only.");
        }

        // Single Role Authorization - User only
        [HttpGet("user-only")]
        [Authorize(Roles = "User")] // Only users with "User" role can access this endpoint
        public IActionResult UserOnly()
        {
            return Ok("This endpoint is restricted to User role users only.");
        }

        // Single Role Authorization - Manager only
        [HttpGet("manager-only")]
        [Authorize(Roles = "Manager")] // Only users with "Manager" role can access this endpoint
        public IActionResult ManagerOnly()
        {
            return Ok("This endpoint is restricted to Manager role users only.");
        }

        // Multiple Roles - AND Logic (User must have both Manager and Admin)
        [HttpGet("manager-and-admin")]
        [Authorize(Roles = "Manager")] // User must have "Manager" role
        [Authorize(Roles = "Admin")] // User must ALSO have "Admin" role
        public IActionResult ManagerAndAdmin()
        {
            return Ok("You must have BOTH Manager AND Admin roles to access this endpoint.");
        }

        // Multiple Roles - OR Logic (User must have Manager OR User)
        [HttpGet("manager-or-user")]
        [Authorize(Roles = "Manager,User")] // User needs at least one of these roles
        public IActionResult ManagerOrUser()
        {
            return Ok("You have either Manager OR User role - access granted.");
        }

        [HttpGet("create-policy")]
        [Authorize]
        public IActionResult CreatePolicy()
        {
            var claims = User.HasClaim(c => c.Type == "Permissions" && c.Value == "Create");
            if (!claims)
            {
                return Unauthorized("User does not have create permission");
            }
            //var allow = claims.Where(claims => claims.Type == "Permissions" && claims.Value == "Create").FirstOrDefault()
            //    ?? throw new UnauthorizedAccessException("User does not have create permission");
            //var permissions = claims("Permissions");
            return Ok($"User {User.Identity?.Name} has create policy");
        }
    }
}

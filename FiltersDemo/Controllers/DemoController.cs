using FiltersDemo.Filters;
using Microsoft.AspNetCore.Mvc;

namespace FiltersDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DemoController : ControllerBase
    {
        // Uses ServiceFilter: filter is registered in DI and uses injected dependencies
        [HttpGet("with-servicefilter")]
        [ServiceFilter(typeof(ExecutionTimeLoggingFilter))]
        //[ServiceFilter(typeof(CustomValidationFilter), Arguments = new object[] { "X-Api-Key" })] // This won't work with ServiceFilter
        public IActionResult WithServiceFilter()
        {
            return Ok("ServiceFilter executed!");
        }

        // Uses TypeFilter: filter takes a runtime argument plus injected dependencies
        [HttpGet("with-typefilter")]
        [TypeFilter(typeof(CustomValidationFilter), Arguments = new object[] { "X-Api-Key" })]
        //[TypeFilter(typeof(ExecutionTimeLoggingFilter))] // we can register filters without dynamic arguments too
        public IActionResult WithTypeFilter()
        {
            return Ok("TypeFilter executed!");
        }
    }
}
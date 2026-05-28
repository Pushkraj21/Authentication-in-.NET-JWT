using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        [Authorize(Roles="Admin")]
        [HttpGet]
        public IActionResult GetAdminData()
        {
            return Ok("Only Admin Can Access");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Exchangable_App.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TestController : Controller
	{
		

		[HttpGet("protected")]
		[Authorize]
		public IActionResult Protected()
		{
            return Ok(new { Message = "pong" });
        }
	}
}



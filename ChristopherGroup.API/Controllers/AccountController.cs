using ChristopherGroup.API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChristopherGroup.API.Helper;

namespace ChristopherGroup.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        readonly ChristopherGroupContext _context;
        private readonly IConfiguration _config;

        public AccountController(ChristopherGroupContext context, IConfiguration config)
        {
            _config = config;
            _context = context;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            try
            {
                var users = await _context.User.FirstOrDefaultAsync(x => x.UserName == user.UserName && x.Password == user.Password);
                if (users == null)
                    return Unauthorized(new { ErrorMessage = "User Not Found" });
                else
                {
                    var token = Extensions.CreateJwtToken(
                 user.UserName,
                _config["Tokens:Key"],
                _config["Tokens:Issuer"],
                _config["Tokens:Audience"]
            );
                    return Ok(new { Token = token, UserName = user.UserName });
                }
            }
            catch (BadHttpRequestException ex)
            {
                return BadRequest(new { ErrorMessage = ex.Message + ex.StackTrace });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ErrorMessage = ex.Message + ex.StackTrace });
            }
        }

    }
}

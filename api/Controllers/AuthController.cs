using System.Security.Claims;
using System.Threading.Tasks;
using Desktop.boredom.api.db;
using Desktop.boredom.api.Enums;
using Desktop.boredom.api.Helper;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;
using Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Bcpg;

namespace Desktop.boredom.api.Controllers
{
    [ApiController]
    [Route("/api")]
    public class AuthController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly IUserRepository _UserRepository;
        public AuthController(DataContext db, IUserRepository userRepository)
        {
            _db = db;
            _UserRepository = userRepository;
        }
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Users([FromBody] User user)
        {
            var result = await _UserRepository.Register(user);

            return Ok(new ResultModel() { Data = result });
        }
        [HttpPost]
        [Route("verify")]

        public async Task<IActionResult> VerifyUser([FromBody] UserVerifyViewModel user)
        {
            var result = await _UserRepository.Verify(user);

            return Ok(result);
        }
        [Authorize]
        [HttpGet]
        [Route("users")]
        public async Task<IActionResult> Users()
        {
            return Ok(await _db.Users.ToListAsync());
        }
        // [HttpPost]
        // [Route("login")]
        // public async Task<IActionResult> Login([FromBody] LoginViewModel login)
        // {
        //     var result = await _UserRepository.Login(login);

        //     return Ok(result);
        // }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel loginParams)
        {
            User user = await _db.Users.FirstOrDefaultAsync(u => u.Email == loginParams.Email);

            if (user != null)
            {
                if (user.Password != loginParams.Password)
                {
                    return Unauthorized(new { message = "not authorized" });
                }
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, "User")
        };

                var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync("Cookies", claimsPrincipal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                    });

                return Ok(new { message = "Logged in successfully", token = "" });
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }
        [HttpGet("get_current_user")]
        public IActionResult GetCurrentUser()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;

            if (identity == null || !identity.IsAuthenticated)
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var claims = identity.Claims;
            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name).Value;


            var user = _db.Users
                .Include(u => u.Folders)
                .FirstOrDefault(u => u.Email == email);

            if (user == null)
                return NotFound();

            var currentUser = new CurrentUserViewModel
            {
                Email = user.Email,
                Id = user.Id,
                Username = user.Username,
                EmailConfirmed = user.EmailConfirmed,
                MaxSpace = Limit.UserLimit(user.PacketId),
                Space = FolderHelper.CalculateFolderSize(
                    user.Folders?.Select(f => f.Id).ToList() ?? new List<int>()
                )
            };

            return Ok(currentUser);
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return Ok(new { message = "Logged out successfully" });
        }
    }
}
using System.Security.Claims;
using System.Threading.Tasks;
using Desktop.boredom.api.db;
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

namespace Desktop.boredom.api.Controllers
{
    [ApiController]
    [Route("/api")]
    public class PacketController : ControllerBase
    {
        private readonly DataContext _db;
        public PacketController(DataContext db)
        {
            _db = db;
        }
        [HttpPost("assign")]
        public IActionResult AssignPacket([FromQuery] int UserId,[FromQuery] int PacketId)
        {
            User user = _db.Users.Find(UserId);

            if (user == null)
            {
                return BadRequest("user not found");
            }
            user.PacketId = PacketId;

            _db.SaveChanges();

            return Ok(user);
        }
    }
}
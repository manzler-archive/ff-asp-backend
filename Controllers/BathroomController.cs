using app_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace app_api.Controllers
{
    [ApiController]
    [Route("/api/v1/flushfinder")]
    public class RoomController : Controller
    {
        private readonly RoomContext _context;
        private readonly ILogger<Room> _logger;

        public RoomController(RoomContext context, ILogger<Room> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetUserRooms()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not recognized.");
            }

            var rooms = await _context.Rooms
                                      .Where(room => room.UserId == userId)
                                      .ToListAsync();

            return Ok(rooms);
        }

        [Route("rooms")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
        {
            try
            {
                var rooms = await _context.Rooms.ToListAsync();
                return Ok(rooms); // Return HTTP 200 OK with the list of rooms
            }
            catch (Exception ex)
            {
                // Log the exception details here to understand what went wrong
                return StatusCode(500, "An error occurred while retrieving data."); // Return HTTP 500
            }
        }

        [Authorize]
        [HttpPost]
        public IActionResult PostRoom([FromBody] RoomInputModel roomInput)
        {
            if (roomInput == null)
            {
                return BadRequest("Invalid room data.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not recognized.");
            }

            var room = new Room
            {
                Name = roomInput.Name,
                Description = roomInput.Description,
                Address = roomInput.Address,
                City = roomInput.City,
                State = roomInput.State,
                PostalCode = roomInput.PostalCode,
                Country = roomInput.Country,
                UserId = userId,
                DateEntered = DateTime.Now
            };

            _context.Rooms.Add(room);
            _context.SaveChanges();

            return Ok(room);
        }


        [Route("test")]
        [HttpGet]
        public string getTest()
        {
            return "It worked";
        }
    }
}

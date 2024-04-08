using app_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace app_api.Controllers
{
    [ApiController]
    [Route("/flushfinder")]
    public class RoomController : Controller
    {
        private readonly RoomContext _context;
        private readonly ILogger _logger;

        public RoomController(RoomContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<Room> GetRoom()
        {
            return _context.Rooms.ToList();
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VortexArena.Api.Data;
using VortexArena.Api.Models;

namespace VortexArena.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly VortexArenaContext _context;

        public UsersController(VortexArenaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Users.ToList());
        }

        [HttpPost]
        public IActionResult Create([FromBody]User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }
    }
}

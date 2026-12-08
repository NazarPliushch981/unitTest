using Microsoft.AspNetCore.Mvc;

namespace unitTest
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly List<UserDto> _users = new()
        {
            new UserDto { Id = 1, Name = "Олександр" },
            new UserDto { Id = 2, Name = "Марія" }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create([FromBody] UserDto user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                return BadRequest("Ім'я обов'язкове");

            user.Id = _users.Count + 1;
            _users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
    }
}
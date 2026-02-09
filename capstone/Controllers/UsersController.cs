using Microsoft.AspNetCore.Mvc;
using capstone.Services;


namespace capstone.Controllers

{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly capstone.Services.IUsersServices usersService;
        public UsersController(capstone.Services.IUsersServices usersService)
        {
            this.usersService = usersService;
        }
        [HttpGet(Name = "GetUsers")]

        public async Task<IActionResult> GetUsers()
        {
            var users = await this.usersService.GetUsers();
            return Ok(users);
        }
        [HttpGet("{id}", Name = "GetUserById")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await this.usersService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost(Name = "CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] capstone.Entities.Users user)
        {
            var createdUser = await this.usersService.CreateUser(user);
            return CreatedAtRoute("GetUserById", new { id = createdUser.Id }, createdUser);
        }

        [HttpPut("{id}", Name = "UpdateUser")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] capstone.Entities.Users user)
        {
            var updatedUser = await this.usersService.UpdateUser(id, user);
            if (updatedUser == null)
            {
                return NotFound();
            }
            return Ok(updatedUser);
        }

        [HttpDelete("{id}", Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var deleted = await this.usersService.DeleteUser(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

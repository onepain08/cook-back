using cook_back.DTOs.UserDtos;
using cook_back.Models;
using cook_back.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace cook_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserConroller(IUserService userService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var allUsers = await userService.GetAllUsers();
            return Ok(allUsers);
        }

        [Authorize(Roles = "Admin, User")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ;

            if (loggedUserId == null || !int.TryParse(loggedUserId, out int parsedLoggedUserId))
            {
                return Unauthorized();
            }

            if (!User.IsInRole("Admin"))
            {
                var loggedUser = await userService.GetUserById(parsedLoggedUserId);

                var clientUser = new ClientUserDTO
                {
                    Id = loggedUser.Id,
                    Name = loggedUser.Name,
                    Email = loggedUser.Email
                };

                return Ok(clientUser);
            }

            var user = await userService.GetUserById(id);

            if (user == null)
            {
                return NotFound($"User of id: {id} was not found.");
            }

            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("find-name")]
        public async Task<ActionResult<User>> GetByName(FindByNameDTO request)
        {
            var user = await userService.GetUserByUsername(request.Name);
            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {

            var removedUser = await userService.RemoveUser(id);
            if (removedUser is null)
            {
                return NotFound("User not found");
            }
            return Ok($"User removed: {removedUser.Id} {removedUser.Name}");

        }
    }
}

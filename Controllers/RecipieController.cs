using cook_back.DTOs.RecipieDTOs;
using cook_back.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace cook_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipieController(IRecipieService recipieService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var allRecipies = await recipieService.GetAll();
            if (!allRecipies.Any())
            {
                return NoContent();
            }
            return Ok(allRecipies);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recipie = await recipieService.GetById(id);
            if (recipie == null)
            {
                return NotFound("Recipie not found.");
            }
            return Ok(recipie);
        }

        [Authorize(Roles = "Admin, User")]
        [HttpPost]
        public async Task<IActionResult> Create(RecipieCreateRequest request, IValidator<RecipieCreateRequest> validator)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var callingUserIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callingUserIdString, out int callingUserId))
            {
                return BadRequest("User not found");
            }
            var recipie = await recipieService.Create(request, callingUserId);

            return CreatedAtAction(nameof(GetById), new { id = recipie.Id }, recipie);
        }

        [Authorize(Roles = "Admin, User")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveRecipie(int id)
        {
            var loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (loggedUserId == null || !int.TryParse(loggedUserId, out int parsedLoggedUserId))
            {
                return Unauthorized();
            }

            if (!User.IsInRole("Admin"))
            {
                var requestedToRemoveRecipie = await recipieService.GetById(id);
                if (requestedToRemoveRecipie == null)
                {
                    return BadRequest();
                }
                if (requestedToRemoveRecipie.AuthorId != parsedLoggedUserId)
                {
                    return Unauthorized("You can delete only your own recipies.");
                }
            }

            var deletedRecipie = await recipieService.Delete(id);
            if (deletedRecipie == null)
            {
                return NotFound("Recipie not found");
            }

            return Ok($"Deleted");
        }
    }
}

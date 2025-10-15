using cook_back.DTOs.IngridientDTOs;
using cook_back.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cook_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngridientController(IIngridientService ingridientService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var allIngridients = await ingridientService.GetAll();
            return Ok(allIngridients);
        }

        [HttpGet("add-library")]
        public async Task<IActionResult> AddIngridientLibrary()
        {
            var addedIngridients = await ingridientService.AddIngridientLibrary();
            return Ok(addedIngridients);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddIngridient(IngridientRequest request, IValidator<IngridientRequest> validator)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var newIngridient = await ingridientService.Add(request);
            if (newIngridient == null)
            {
                return BadRequest("Ingridient already exists.");
            }

            return Ok(newIngridient);
        }

        [HttpPatch]
        public async Task<IActionResult> EditIngridient(IngridientEditDTO request, IValidator<IngridientEditDTO> validator)
        {
            var validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.ToDictionary());
            }

            var updatedIngridient = await ingridientService.Edit(request);
            if (updatedIngridient == null)
            {
                return NotFound("Ingridient not found.");
            }

            return Ok($"Updated from: {request.Name} to: {updatedIngridient.Name}");
        }
    }
}

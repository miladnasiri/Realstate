using Microsoft.AspNetCore.Mvc;
using Realstate.Application.Common.Interfaces;
using Realstate.Domain.Entities;

namespace Realstate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyRepository _propertyRepository;

        public PropertiesController(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Property>>> GetProperties()
        {
            var properties = await _propertyRepository.GetPropertiesAsync();
            return Ok(properties);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Property>> GetProperty(Guid id)
        {
            var property = await _propertyRepository.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            return Ok(property);
        }

        [HttpPost]
        public async Task<ActionResult<Property>> CreateProperty(Property property)
        {
            property.Id = Guid.NewGuid();
            property.Created = DateTime.UtcNow;
            var createdProperty = await _propertyRepository.AddPropertyAsync(property);
            return CreatedAtAction(nameof(GetProperty), new { id = createdProperty.Id }, createdProperty);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProperty(Guid id, Property property)
        {
            if (id != property.Id)
            {
                return BadRequest();
            }

            await _propertyRepository.UpdatePropertyAsync(property);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProperty(Guid id)
        {
            await _propertyRepository.DeletePropertyAsync(id);
            return NoContent();
        }
    }
}

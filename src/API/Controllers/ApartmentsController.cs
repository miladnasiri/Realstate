using Microsoft.AspNetCore.Mvc;
using Realstate.Application.DTOs;
using Realstate.Application.Services;

namespace Realstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApartmentsController : ControllerBase
{
    private readonly IApartmentService _service;

    public ApartmentsController(IApartmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IEnumerable<ApartmentDto>> Get()
    {
        return await _service.GetAllApartmentsAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApartmentDto>> Get(Guid id)
    {
        var apartment = await _service.GetApartmentByIdAsync(id);
        if (apartment == null) return NotFound();
        return apartment;
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] ApartmentDto apartmentDto)
    {
        await _service.CreateApartmentAsync(apartmentDto);
        return CreatedAtAction(nameof(Get), new { id = apartmentDto.Id }, apartmentDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] ApartmentDto apartmentDto)
    {
        await _service.UpdateApartmentAsync(id, apartmentDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.DeleteApartmentAsync(id);
        return NoContent();
    }
}

using Microsoft.AspNetCore.Mvc;
using TrafficVisionAI.Application.Features.Vehicles.DTOs;
using TrafficVisionAI.Application.Features.Vehicles.Interfaces;

namespace TrafficVisionAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehicleController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    // GET: api/Vehicle
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _vehicleService.GetAllAsync();
        return Ok(vehicles);
    }

    // GET: api/Vehicle/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id);

        if (vehicle == null)
            return NotFound();

        return Ok(vehicle);
    }

    // POST: api/Vehicle
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VehicleRequest request)
    {
        var result = await _vehicleService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }
    // PUT: api/Vehicle/{id}
[HttpPut("{id:guid}")]
public async Task<IActionResult> Update(
    [FromRoute] Guid id,
    [FromBody] VehicleRequest request)
{
    var updated = await _vehicleService.UpdateAsync(id, request);

    if (!updated)
        return NotFound();

    return NoContent();
}
// DELETE: api/Vehicle/{id}
[HttpDelete("{id:guid}")]
public async Task<IActionResult> Delete([FromRoute] Guid id)
{
    var deleted = await _vehicleService.DeleteAsync(id);

    if (!deleted)
        return NotFound();

    return NoContent();
}
}

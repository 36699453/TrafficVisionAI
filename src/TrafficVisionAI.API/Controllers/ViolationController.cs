using Microsoft.AspNetCore.Mvc;
using TrafficVisionAI.Application.Features.Violations.DTOs;
using TrafficVisionAI.Application.Features.Violations.Interfaces;

namespace TrafficVisionAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ViolationController : ControllerBase
{
    private readonly IViolationService _violationService;

    public ViolationController(IViolationService violationService)
    {
        _violationService = violationService;
    }

    // GET: api/Violation
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var violations = await _violationService.GetAllAsync();
        return Ok(violations);
    }

    // GET: api/Violation/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var violation = await _violationService.GetByIdAsync(id);

        if (violation == null)
            return NotFound();

        return Ok(violation);
    }

    // POST: api/Violation
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ViolationRequest request)
    {
        var result = await _violationService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    // PUT: api/Violation/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] ViolationRequest request)
    {
        var updated = await _violationService.UpdateAsync(id, request);

        if (!updated)
            return NotFound();

        return NoContent();
    }
    // DELETE: api/Violation/{id}
[HttpDelete("{id:guid}")]
public async Task<IActionResult> Delete([FromRoute] Guid id)
{
    var deleted = await _violationService.DeleteAsync(id);

    if (!deleted)
        return NotFound();

    return NoContent();
}
}
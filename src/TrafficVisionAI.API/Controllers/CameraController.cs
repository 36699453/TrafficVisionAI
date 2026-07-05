using Microsoft.AspNetCore.Mvc;
using TrafficVisionAI.Application.Features.Cameras.DTOs;
using TrafficVisionAI.Application.Features.Cameras.Interfaces;

namespace TrafficVisionAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CameraController : ControllerBase
{
    private readonly ICameraService _cameraService;

    public CameraController(ICameraService cameraService)
    {
        _cameraService = cameraService;
    }

    // GET: api/Camera
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cameras = await _cameraService.GetAllAsync();
        return Ok(cameras);
    }

    // GET: api/Camera/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var camera = await _cameraService.GetByIdAsync(id);

        if (camera == null)
            return NotFound();

        return Ok(camera);
    }

    // POST: api/Camera
    [HttpPost]
    public async Task<IActionResult> Create(CameraRequest request)
    {
        var result = await _cameraService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }
}
using Microsoft.AspNetCore.Mvc;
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

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cameras = await _cameraService.GetAllAsync();
        return Ok(cameras);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var camera = await _cameraService.GetByIdAsync(id);

        if (camera == null)
            return NotFound();

        return Ok(camera);
    }
}
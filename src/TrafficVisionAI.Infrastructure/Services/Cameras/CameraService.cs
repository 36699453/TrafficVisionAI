using TrafficVisionAI.Application.Features.Cameras.DTOs;
using TrafficVisionAI.Application.Features.Cameras.Interfaces;
using TrafficVisionAI.Application.Features.Cameras.Interfaces.Repositories;
using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Infrastructure.Services.Cameras;

public class CameraService : ICameraService
{
    private readonly ICameraRepository _cameraRepository;

    public CameraService(ICameraRepository cameraRepository)
    {
        _cameraRepository = cameraRepository;
    }

    public async Task<List<CameraResponse>> GetAllAsync()
    {
        var cameras = await _cameraRepository.GetAllAsync();

        return cameras.Select(c => new CameraResponse
        {
            Id = c.Id,
            CameraName = c.CameraName,
            CameraCode = c.CameraCode,
            Location = c.Location,
            IsActive = c.IsActive
        }).ToList();
    }

    public async Task<CameraResponse?> GetByIdAsync(Guid id)
    {
        var camera = await _cameraRepository.GetByIdAsync(id);

        if (camera == null)
            return null;

        return new CameraResponse
        {
            Id = camera.Id,
            CameraName = camera.CameraName,
            CameraCode = camera.CameraCode,
            Location = camera.Location,
            IsActive = camera.IsActive
        };
    }

    public async Task<CameraResponse> CreateAsync(CameraRequest request)
{
    var camera = new Camera
    {
        CameraName = request.CameraName,
        CameraCode = request.CameraCode,
        Location = request.Location,
        Latitude = request.Latitude,
        Longitude = request.Longitude,
        RtspUrl = request.RtspUrl,
        CameraType = request.CameraType,
        Description = request.Description,
        IsActive = true
    };

    await _cameraRepository.AddAsync(camera);
    await _cameraRepository.SaveChangesAsync();

    return new CameraResponse
    {
        Id = camera.Id,
        CameraName = camera.CameraName,
        CameraCode = camera.CameraCode,
        Location = camera.Location,
        IsActive = camera.IsActive
    };
}

    public async Task<bool> UpdateAsync(Guid id, CameraRequest request)
{
    var camera = await _cameraRepository.GetByIdAsync(id);

    if (camera == null)
        return false;

    camera.CameraName = request.CameraName;
    camera.CameraCode = request.CameraCode;
    camera.Location = request.Location;
    camera.Latitude = request.Latitude;
    camera.Longitude = request.Longitude;
    camera.RtspUrl = request.RtspUrl;
    camera.CameraType = request.CameraType;
    camera.Description = request.Description;

    await _cameraRepository.UpdateAsync(camera);
    await _cameraRepository.SaveChangesAsync();

    return true;
}

    public async Task<bool> DeleteAsync(Guid id)
{
    var camera = await _cameraRepository.GetByIdAsync(id);

    if (camera == null)
        return false;

    await _cameraRepository.DeleteAsync(camera);
    await _cameraRepository.SaveChangesAsync();

    return true;
}
}
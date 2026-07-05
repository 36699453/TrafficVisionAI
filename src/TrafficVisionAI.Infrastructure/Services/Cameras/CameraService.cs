using TrafficVisionAI.Application.Features.Cameras.DTOs;
using TrafficVisionAI.Application.Features.Cameras.Interfaces;
using TrafficVisionAI.Application.Features.Cameras.Interfaces.Repositories;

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

    public Task<CameraResponse> CreateAsync(CameraRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(Guid id, CameraRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}
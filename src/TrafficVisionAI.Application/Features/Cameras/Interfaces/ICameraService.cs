using TrafficVisionAI.Application.Features.Cameras.DTOs;

namespace TrafficVisionAI.Application.Features.Cameras.Interfaces;

public interface ICameraService
{
    Task<List<CameraResponse>> GetAllAsync();

    Task<CameraResponse?> GetByIdAsync(Guid id);

    Task<CameraResponse> CreateAsync(CameraRequest request);

    Task<bool> UpdateAsync(Guid id, CameraRequest request);

    Task<bool> DeleteAsync(Guid id);
}
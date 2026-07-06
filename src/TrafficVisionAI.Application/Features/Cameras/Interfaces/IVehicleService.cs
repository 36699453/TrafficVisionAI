using TrafficVisionAI.Application.Features.Vehicles.DTOs;

namespace TrafficVisionAI.Application.Features.Vehicles.Interfaces;

public interface IVehicleService
{
    Task<List<VehicleResponse>> GetAllAsync();

    Task<VehicleResponse?> GetByIdAsync(Guid id);

    Task<VehicleResponse> CreateAsync(VehicleRequest request);

    Task<bool> UpdateAsync(Guid id, VehicleRequest request);

    Task<bool> DeleteAsync(Guid id);
}
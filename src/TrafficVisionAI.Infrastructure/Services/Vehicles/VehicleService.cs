using TrafficVisionAI.Application.Features.Vehicles.DTOs;
using TrafficVisionAI.Application.Features.Vehicles.Interfaces;
using TrafficVisionAI.Application.Features.Vehicles.Interfaces.Repositories;
using TrafficVisionAI.Infrastructure.Services.Vehicles;
using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Infrastructure.Services.Vehicles;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleService(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<List<VehicleResponse>> GetAllAsync()
    {
        var vehicles = await _vehicleRepository.GetAllAsync();

        return vehicles.Select(v => new VehicleResponse
        {
            Id = v.Id,
            RegistrationNumber = v.RegistrationNumber,
            OwnerName = v.OwnerName,
            VehicleType = v.VehicleType,
            VehicleModel = v.VehicleModel,
            VehicleColor = v.VehicleColor,
            IsActive = v.IsActive
        }).ToList();
    }

    public async Task<VehicleResponse?> GetByIdAsync(Guid id)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(id);

        if (vehicle == null)
            return null;

        return new VehicleResponse
        {
            Id = vehicle.Id,
            RegistrationNumber = vehicle.RegistrationNumber,
            OwnerName = vehicle.OwnerName,
            VehicleType = vehicle.VehicleType,
            VehicleModel = vehicle.VehicleModel,
            VehicleColor = vehicle.VehicleColor,
            IsActive = vehicle.IsActive
        };
    }

    public async Task<VehicleResponse> CreateAsync(VehicleRequest request)
{
    var existingVehicle = await _vehicleRepository
        .GetByRegistrationNumberAsync(request.RegistrationNumber);

    if (existingVehicle != null)
    {
        throw new Exception("Vehicle with this registration number already exists.");
    }

    var vehicle = new Vehicle
    {
        RegistrationNumber = request.RegistrationNumber,
        OwnerName = request.OwnerName,
        VehicleType = request.VehicleType,
        VehicleModel = request.VehicleModel,
        VehicleColor = request.VehicleColor,
        IsActive = true
    };

    await _vehicleRepository.AddAsync(vehicle);
    await _vehicleRepository.SaveChangesAsync();

    return new VehicleResponse
    {
        Id = vehicle.Id,
        RegistrationNumber = vehicle.RegistrationNumber,
        OwnerName = vehicle.OwnerName,
        VehicleType = vehicle.VehicleType,
        VehicleModel = vehicle.VehicleModel,
        VehicleColor = vehicle.VehicleColor,
        IsActive = vehicle.IsActive
    };
}

    public async Task<bool> UpdateAsync(Guid id, VehicleRequest request)
{
    var vehicle = await _vehicleRepository.GetByIdAsync(id);

    if (vehicle == null)
        return false;

    var existingVehicle = await _vehicleRepository
        .GetByRegistrationNumberAsync(request.RegistrationNumber);

    if (existingVehicle != null && existingVehicle.Id != id)
    {
        throw new Exception("Vehicle registration number already exists.");
    }

    vehicle.RegistrationNumber = request.RegistrationNumber;
    vehicle.OwnerName = request.OwnerName;
    vehicle.VehicleType = request.VehicleType;
    vehicle.VehicleModel = request.VehicleModel;
    vehicle.VehicleColor = request.VehicleColor;

    await _vehicleRepository.UpdateAsync(vehicle);
    await _vehicleRepository.SaveChangesAsync();

    return true;
}

    public async Task<bool> DeleteAsync(Guid id)
{
    var vehicle = await _vehicleRepository.GetByIdAsync(id);

    if (vehicle == null)
        return false;

    await _vehicleRepository.DeleteAsync(vehicle);
    await _vehicleRepository.SaveChangesAsync();

    return true;
}
}
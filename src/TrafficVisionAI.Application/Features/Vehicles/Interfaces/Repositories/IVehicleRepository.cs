using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Application.Features.Vehicles.Interfaces.Repositories;

public interface IVehicleRepository
{
    Task<List<Vehicle>> GetAllAsync();

    Task<Vehicle?> GetByIdAsync(Guid id);

    Task<Vehicle?> GetByRegistrationNumberAsync(string registrationNumber);

    Task AddAsync(Vehicle vehicle);

    Task UpdateAsync(Vehicle vehicle);

    Task DeleteAsync(Vehicle vehicle);

    Task SaveChangesAsync();
}
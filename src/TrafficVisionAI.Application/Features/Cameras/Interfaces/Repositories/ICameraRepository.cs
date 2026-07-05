using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Application.Features.Cameras.Interfaces.Repositories;

public interface ICameraRepository
{
    Task<List<Camera>> GetAllAsync();

    Task<Camera?> GetByIdAsync(Guid id);

    Task AddAsync(Camera camera);

    Task UpdateAsync(Camera camera);

    Task DeleteAsync(Camera camera);

    Task SaveChangesAsync();
}
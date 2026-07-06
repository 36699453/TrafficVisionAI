using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Application.Features.Violations.Interfaces.Repositories;

public interface IViolationRepository
{
    Task<List<Violation>> GetAllAsync();

    Task<Violation?> GetByIdAsync(Guid id);

    Task AddAsync(Violation violation);

    Task UpdateAsync(Violation violation);

    Task DeleteAsync(Violation violation);

    Task SaveChangesAsync();
}
using TrafficVisionAI.Application.Features.Violations.DTOs;

namespace TrafficVisionAI.Application.Features.Violations.Interfaces;

public interface IViolationService
{
    Task<List<ViolationResponse>> GetAllAsync();

    Task<ViolationResponse?> GetByIdAsync(Guid id);

    Task<ViolationResponse> CreateAsync(ViolationRequest request);

    Task<bool> UpdateAsync(Guid id, ViolationRequest request);

    Task<bool> DeleteAsync(Guid id);
}
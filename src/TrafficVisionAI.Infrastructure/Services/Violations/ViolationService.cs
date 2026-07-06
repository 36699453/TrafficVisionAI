using TrafficVisionAI.Application.Features.Violations.DTOs;
using TrafficVisionAI.Application.Features.Violations.Interfaces;
using TrafficVisionAI.Application.Features.Violations.Interfaces.Repositories;
using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Infrastructure.Services.Violations;

public class ViolationService : IViolationService
{
    private readonly IViolationRepository _violationRepository;

    public ViolationService(IViolationRepository violationRepository)
    {
        _violationRepository = violationRepository;
    }

    public async Task<List<ViolationResponse>> GetAllAsync()
    {
        var violations = await _violationRepository.GetAllAsync();

        return violations.Select(v => new ViolationResponse
        {
            Id = v.Id,
            VehicleId = v.VehicleId,
            CameraId = v.CameraId,
            ViolationType = v.ViolationType,
            FineAmount = v.FineAmount,
            ViolationTime = v.ViolationTime,
            Status = v.Status,
            ImagePath = v.ImagePath,
            Remarks = v.Remarks
        }).ToList();
    }

    public async Task<ViolationResponse?> GetByIdAsync(Guid id)
    {
        var violation = await _violationRepository.GetByIdAsync(id);

        if (violation == null)
            return null;

        return new ViolationResponse
        {
            Id = violation.Id,
            VehicleId = violation.VehicleId,
            CameraId = violation.CameraId,
            ViolationType = violation.ViolationType,
            FineAmount = violation.FineAmount,
            ViolationTime = violation.ViolationTime,
            Status = violation.Status,
            ImagePath = violation.ImagePath,
            Remarks = violation.Remarks
        };
    }

    public async Task<ViolationResponse> CreateAsync(ViolationRequest request)
{
    var violation = new Violation
    {
        VehicleId = request.VehicleId,
        CameraId = request.CameraId,
        ViolationType = request.ViolationType,
        FineAmount = request.FineAmount,
        ViolationTime = request.ViolationTime,
        ImagePath = request.ImagePath,
        Remarks = request.Remarks,
        Status = "Pending"
    };

    await _violationRepository.AddAsync(violation);
    await _violationRepository.SaveChangesAsync();

    return new ViolationResponse
    {
        Id = violation.Id,
        VehicleId = violation.VehicleId,
        CameraId = violation.CameraId,
        ViolationType = violation.ViolationType,
        FineAmount = violation.FineAmount,
        ViolationTime = violation.ViolationTime,
        Status = violation.Status,
        ImagePath = violation.ImagePath,
        Remarks = violation.Remarks
    };
}

    public async Task<bool> UpdateAsync(Guid id, ViolationRequest request)
{
    var violation = await _violationRepository.GetByIdAsync(id);

    if (violation == null)
        return false;

    violation.VehicleId = request.VehicleId;
    violation.CameraId = request.CameraId;
    violation.ViolationType = request.ViolationType;
    violation.FineAmount = request.FineAmount;
    violation.ViolationTime = request.ViolationTime;
    violation.ImagePath = request.ImagePath;
    violation.Remarks = request.Remarks;

    await _violationRepository.UpdateAsync(violation);
    await _violationRepository.SaveChangesAsync();

    return true;
}

   public async Task<bool> DeleteAsync(Guid id)
{
    var violation = await _violationRepository.GetByIdAsync(id);

    if (violation == null)
        return false;

    await _violationRepository.DeleteAsync(violation);
    await _violationRepository.SaveChangesAsync();

    return true;
}
}
namespace TrafficVisionAI.Application.Features.Violations.DTOs;

public class ViolationRequest
{
    public Guid VehicleId { get; set; }

    public Guid CameraId { get; set; }

    public string ViolationType { get; set; } = string.Empty;

    public decimal FineAmount { get; set; }

    public DateTime ViolationTime { get; set; }

    public string? ImagePath { get; set; }

    public string? Remarks { get; set; }
}
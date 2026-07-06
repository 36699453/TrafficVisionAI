namespace TrafficVisionAI.Application.Features.Violations.DTOs;

public class ViolationResponse
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public Guid CameraId { get; set; }

    public string ViolationType { get; set; } = string.Empty;

    public decimal FineAmount { get; set; }

    public DateTime ViolationTime { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public string? Remarks { get; set; }
}
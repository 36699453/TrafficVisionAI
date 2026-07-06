using TrafficVisionAI.Domain.Common;

namespace TrafficVisionAI.Domain.Entities;

public class Violation : BaseEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid CameraId { get; set; }

    public Camera? Camera { get; set; }

    public string ViolationType { get; set; } = string.Empty;

    public decimal FineAmount { get; set; }

    public DateTime ViolationTime { get; set; }

    public string Status { get; set; } = "Pending";

    public string? ImagePath { get; set; }

    public string? Remarks { get; set; }
}
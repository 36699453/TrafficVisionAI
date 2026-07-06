namespace TrafficVisionAI.Application.Features.Vehicles.DTOs;

public class VehicleResponse
{
    public Guid Id { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;

    public string OwnerName { get; set; } = string.Empty;

    public string VehicleType { get; set; } = string.Empty;

    public string VehicleModel { get; set; } = string.Empty;

    public string VehicleColor { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
namespace TrafficVisionAI.Application.Features.Cameras.DTOs;

public class CameraResponse
{
    public Guid Id { get; set; }

    public string CameraName { get; set; } = string.Empty;

    public string CameraCode { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
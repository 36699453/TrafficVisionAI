namespace TrafficVisionAI.Application.Features.Cameras.DTOs;

public class CameraRequest
{
    public string CameraName { get; set; } = string.Empty;

    public string CameraCode { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string RtspUrl { get; set; } = string.Empty;

    public string CameraType { get; set; } = "Traffic";

    public string? Description { get; set; }
}
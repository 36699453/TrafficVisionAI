namespace TrafficVisionAI.Application.Features.Authentication.DTOs;

public class LoginResponse
{
    public bool Success { get; set; }

    public string Token { get; set; } = string.Empty;

    public DateTime Expiration { get; set; }

    public string Message { get; set; } = string.Empty;
}
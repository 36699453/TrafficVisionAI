using TrafficVisionAI.Application.Features.Authentication.DTOs;

namespace TrafficVisionAI.Application.Features.Authentication.Interfaces;

public interface IAuthService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);

    Task<LoginResponse> LoginAsync(LoginRequest request);
}
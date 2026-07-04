namespace TrafficVisionAI.Application.Features.Authentication.Interfaces;

using TrafficVisionAI.Domain.Entities;

public interface IJwtService
{
    string GenerateToken(User user);
}
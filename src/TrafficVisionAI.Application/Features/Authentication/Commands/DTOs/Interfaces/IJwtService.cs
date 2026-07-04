using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Application.Features.Authentication.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user); 
}
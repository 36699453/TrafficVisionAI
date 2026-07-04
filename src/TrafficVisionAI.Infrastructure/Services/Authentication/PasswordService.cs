using BCrypt.Net;
using TrafficVisionAI.Application.Features.Authentication.Interfaces;

namespace TrafficVisionAI.Infrastructure.Services.Authentication;

public class PasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
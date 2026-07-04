using TrafficVisionAI.Application.Features.Authentication.DTOs;
using TrafficVisionAI.Application.Features.Authentication.Interfaces;
using TrafficVisionAI.Application.Interfaces.Repositories;
using TrafficVisionAI.Domain.Entities;

namespace TrafficVisionAI.Infrastructure.Services.Authentication;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return new RegisterResponse
            {
                Success = false,
                Message = "Email already exists."
            };
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = _passwordService.HashPassword(request.Password),

            // Temporary value until Role management is implemented
           // Temporary value until Role management is implemented
RoleId = Guid.Parse("1617107C-484A-47AB-854A-EF7FFAB97D3F")
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new RegisterResponse
        {
            Success = true,
            Message = "Registration successful.",
            UserId = user.Id
        };
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        throw new NotImplementedException();
    }
}
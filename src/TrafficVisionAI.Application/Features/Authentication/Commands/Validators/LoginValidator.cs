using FluentValidation;
using TrafficVisionAI.Application.Features.Authentication.DTOs;

namespace TrafficVisionAI.Application.Features.Authentication.Validators;

public class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
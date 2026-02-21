using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace TechnicalTest.Application.Users.Commands;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        // IsActive no necesita regla (bool)
    }
}
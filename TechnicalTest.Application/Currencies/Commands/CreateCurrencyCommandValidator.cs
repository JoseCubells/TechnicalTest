using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace TechnicalTest.Application.Currencies.Commands;

public class CreateCurrencyCommandValidator : AbstractValidator<CreateCurrencyCommand>
{
    public CreateCurrencyCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(10);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.RateToBase)
            .GreaterThan(0);
    }
}
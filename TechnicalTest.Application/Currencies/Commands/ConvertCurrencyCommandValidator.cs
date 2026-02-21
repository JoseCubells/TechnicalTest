using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;

namespace TechnicalTest.Application.CurrencyConversion;

public class ConvertCurrencyCommandValidator : AbstractValidator<ConvertCurrencyCommand>
{
    public ConvertCurrencyCommandValidator()
    {
        RuleFor(x => x.FromCurrencyCode)
            .NotEmpty()
            .MaximumLength(10);

        RuleFor(x => x.ToCurrencyCode)
            .NotEmpty()
            .MaximumLength(10);

        RuleFor(x => x.Amount)
            .GreaterThan(0);
    }
}
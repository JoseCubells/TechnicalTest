using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Application.Currencies.Commands;

public record CreateCurrencyCommand(string Code, string Name, decimal RateToBase);
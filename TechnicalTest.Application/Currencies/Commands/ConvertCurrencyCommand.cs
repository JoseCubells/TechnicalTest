using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Application.CurrencyConversion;

public record ConvertCurrencyCommand(string FromCurrencyCode, string ToCurrencyCode, decimal Amount);
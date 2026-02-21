using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Domain.Entities;

public class Currency
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal RateToBase { get; set; }
}
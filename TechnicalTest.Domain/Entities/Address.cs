using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Domain.Entities;

public class Address
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Street { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string? ZipCode { get; set; }

    public User User { get; set; } = default!;
}
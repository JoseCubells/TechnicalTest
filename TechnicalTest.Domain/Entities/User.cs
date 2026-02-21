using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace TechnicalTest.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public string Password { get; set; } = default!;

    public List<Address> Addresses { get; set; } = new();
}
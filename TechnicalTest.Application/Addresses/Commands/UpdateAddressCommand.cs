using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Application.Addresses.Commands;

public record UpdateAddressCommand(
    string Street,
    string City,
    string Country,
    string? ZipCode
);
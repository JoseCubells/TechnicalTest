using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Application.Users.Commands;

public record CreateUserCommand(string Name, string Email, string Password);
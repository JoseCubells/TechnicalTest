using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalTest.Application.Users.Commands;

public record UpdateUserCommand(string Name, string Email, bool IsActive);
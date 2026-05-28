using Auth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);

        string GenerateRefreshToken();
    }
}

using Auth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserAsync(string username, string password);

        Task<User> GetByUsernameAsync(string username);

        Task SaveRefreshTokenAsync(RefreshToken refreshToken);

        Task<RefreshToken> GetRefreshTokenAsync(string token);

        Task SaveChangesAsync();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }

        public List<RefreshToken> RefreshTokens { get; set; }
    }
}

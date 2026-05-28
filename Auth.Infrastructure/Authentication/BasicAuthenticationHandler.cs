using Auth.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace Auth.Infrastructure.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IUserRepository _repository;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            System.Text.Encodings.Web.UrlEncoder encoder,
            ISystemClock clock,
            IUserRepository repository)
            : base(options, logger, encoder,clock)
        {
            _repository = repository;
        }

        protected override async Task<AuthenticateResult>
            HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return AuthenticateResult.Fail("Missing Header");
            }

            try
            {
                var authHeader = AuthenticationHeaderValue
                    .Parse(Request.Headers["Authorization"]);

                var credentialBytes = Convert.FromBase64String(
                    authHeader.Parameter);

                var credentials = Encoding.UTF8
                    .GetString(credentialBytes)
                    .Split(':');

                var username = credentials[0];
                var password = credentials[1];

                var user = await _repository
                    .GetUserAsync(username, password);

                if (user == null)
                {
                    return AuthenticateResult.Fail("Invalid User");
                }

                var claims = new[]
                {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

                var identity = new ClaimsIdentity(
                    claims,
                    Scheme.Name);

                var principal = new ClaimsPrincipal(identity);

                var ticket = new AuthenticationTicket(
                    principal,
                    Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch
            {
                return AuthenticateResult.Fail("Error");
            }
        }
    }
}

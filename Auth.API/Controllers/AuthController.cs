using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController :ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly IJwtService _jwtService;

        public AuthController(IUserRepository repository, IJwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var user = await _repository
                .GetUserAsync( request.Username,request.Password);

            if (user == null)
            {
                return Unauthorized();
            }

            var accessToken =
                _jwtService.GenerateToken(user);

            var refreshToken =
                _jwtService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };

            await _repository.SaveRefreshTokenAsync(refreshTokenEntity);


            await _repository.SaveChangesAsync();

            return Ok(new AuthResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            var storedToken =
                await _repository
                    .GetRefreshTokenAsync(refreshToken);

            if (storedToken == null ||
                storedToken.IsRevoked ||
                storedToken.ExpiryDate < DateTime.UtcNow)
            {
                return Unauthorized();
            }

            var newAccessToken =
                _jwtService.GenerateToken(
                    storedToken.User);

            return Ok(new
            {
                AccessToken = newAccessToken
            });
        }
    }
}

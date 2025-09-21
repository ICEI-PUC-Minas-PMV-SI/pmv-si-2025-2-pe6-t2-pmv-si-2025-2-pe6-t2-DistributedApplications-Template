using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.Models;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IHttpClientFactory httpClientFactory,
        IConfiguration config) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var client = httpClientFactory.CreateClient("UserService");

            var response = await client.GetAsync($"api/user/username/{request.Username}");

            if (!response.IsSuccessStatusCode)
            {
                return Unauthorized("Usuário ou senha inválidos");
            }

            var user = await response.Content.ReadFromJsonAsync<UserDto>();

            if (user == null || user.PasswordHash != request.Password)
            {
                return Unauthorized("Usuário ou senha inválidos");
            }

            var token = this.GenerateJwtToken(user);
            return Ok(new { token });
        }

        private string GenerateJwtToken(UserDto user)
        {
            var key = Encoding.ASCII.GetBytes(config["Jwt:Key"] ?? string.Empty);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                ]),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

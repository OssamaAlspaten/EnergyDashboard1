using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // SHA256("Managed_Team")
        private const string USER_HASH = "6559ef5bcf172f7fbb44935e8cd3cb632d64a1739d274c88172fce526a4af185";
        // SHA256("M@n@ged1010")
        private const string PASS_HASH = "4d8c950f9cdec7204cbe338b1e95bccb85f734110ff90bf55787dc37825fc7ad";

        static string Sha256Hex(string s)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s ?? string.Empty));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public record LoginDto(string Username, string Password);

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto, [FromServices] IConfiguration cfg)
        {
            if (dto is null) return BadRequest();

            if (Sha256Hex(dto.Username) != USER_HASH || Sha256Hex(dto.Password) != PASS_HASH)
                return Unauthorized(new { message = "Invalid credentials" });

            var jwt = cfg.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(int.TryParse(jwt["ExpiryMinutes"], out var m) ? m : 180);

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: new[] { new Claim(ClaimTypes.Role, "Admin") },
                expires: expires,
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiresAtUtc = expires
            });
        }
    }
}

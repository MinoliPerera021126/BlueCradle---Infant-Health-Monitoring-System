using IHMS.Data;
using IHMS.Dtos;
using IHMS.Models;
using IHMS.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) ||
        string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.Role))
                return BadRequest("Email, password, and role are required.");

            string hashedPassword = HashHelper.ComputeSha256Hash(request.Password);

            switch (request.Role.ToLower())
            {
                case "parent":
                    var parent = _context.Parents
                        .SingleOrDefault(p => p.Email == request.Email && p.PasswordHash == hashedPassword);
                    if (parent != null)
                        return Ok(GenerateToken(parent.Email, "Parent"));
                    break;

                case "midwife":
                    var midwife = _context.Midwives
                        .SingleOrDefault(m => m.Email == request.Email && m.PasswordHash == hashedPassword);
                    if (midwife != null)
                        return Ok(GenerateToken(midwife.Email, "Midwife"));
                    break;

                default:
                    return BadRequest("Invalid role specified.");
            }

            return Unauthorized("Invalid email or password.");
        }
        private object GenerateToken(string email, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])),
                signingCredentials: creds);

            return new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                role = role // Include role here
            };
        }
    }
}

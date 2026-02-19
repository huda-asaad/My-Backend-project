using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication3.Data;
using WebApplication3.DTOs;
using System.Linq;
using System;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ Register
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                // Check if email already exists
                if (_context.AppUsers.Any(u => u.Email == dto.Email))
                    return BadRequest(new { message = "Email already exists" });

                var user = new AppUser
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Phone = dto.Phone ?? ""
                };

                _context.AppUsers.Add(user);
                _context.SaveChanges(); // Save user only

                return Ok(new { message = "Registration successful" });
            }
            catch (Exception ex)
            {
                // Detailed error info for debugging in the console
                return StatusCode(500, new
                {
                    message = "Registration failed",
                    details = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // ✅ Login
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.AppUsers.SingleOrDefault(u => u.Email == dto.Email);

            // Verify user existence and password
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid login credentials" });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token = token,
                userId = user.Id,
                userName = user.Name
            });
        }

        private string GenerateJwtToken(AppUser user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var keyString = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(keyString)) throw new Exception("JWT Key is missing in configuration");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
using DoctorManagementSystem.Data;
using DoctorManagementSystem.DTOs;
using DoctorManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DoctorManagementSystem.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        //  Password Hasher
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // 🔹 Register
        [HttpPost("register")]
        public IActionResult Register(AuthDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email))
                return BadRequest("User already exists");

            var user = new User
            {
                Email = dto.Email,

                //  Hash password
                Password = _hasher.HashPassword(null, dto.Password),

                Role = "Patient"
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok(new
            {
                message = "Registered successfully"
            });
        }

        // 🔹 Login
        [HttpPost("login")]
        public IActionResult Login(AuthDto dto)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            var result = _hasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid email or password");

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("THIS_IS_A_VERY_SECRET_KEY_THAT_IS_LONG_ENOUGH_123456789");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
            new System.Security.Claims.Claim("email", user.Email),
            new System.Security.Claims.Claim("role", user.Role)
        }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new
            {
                token = tokenHandler.WriteToken(token),
                user.Email,
                user.Role
            });
        }
    }
}
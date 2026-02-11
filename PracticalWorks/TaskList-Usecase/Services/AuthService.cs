using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskList_Usecase.Interfaces;
using TaskList_Usecase.Request;
using TaskList_Usecase.Response;

namespace TaskList_Usecase.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            this._context = context;
            this._configuration = configuration;
            this._passwordHasher = new PasswordHasher<User>();
        }

        public async Task<UserResponse> SignUpAsync(SignUpRequest signUp)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == signUp.Email);

            if (existingUser != null)
            {
                throw new Exception("user already exists");
            }
            var newUser = new User
            {
                Name = signUp.Name,
                Email = signUp.Email,
                
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(
                newUser,
                signUp.Password);
            var userAdded = (await _context.Users.AddAsync(newUser)).Entity;
            await _context.SaveChangesAsync();

            return new UserResponse
            {
                UserName = newUser.Name,
                UserEmail = newUser.Email,
            };
        }

        public async Task<UserResponse> SignInAsync(SignInRequest signIn)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == signIn.Email);
            if (existingUser == null)
            {
                throw new Exception("email not found.signup please");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                existingUser,
                existingUser.PasswordHash,
                signIn.Password
                );
            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid email or password");

            var token = GenerateJwtToken(existingUser);

            return new UserResponse
            {
                UserName = existingUser.Name,
                UserEmail = existingUser.Email,
                Token = token
            };
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])
                ),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}


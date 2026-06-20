using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using R1_Task_Mypcot.Featers.Interfaces;
using R1_Task_Mypcot.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace R1_Task_Mypcot.Featers.Repositers
{
    public class LoginRepository : ILogin
    {
        private readonly IConfiguration _configuration;

        private AppDbContext _db;
        public LoginRepository(IConfiguration configuration, AppDbContext appDbContext)
        {
            _configuration = configuration;
            _db = appDbContext;
        }
        public async Task<string> Login(LoginModel loginModel)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x =>
          x.UserName == loginModel.UserName);

            if (user == null)
            {
                return "Invalid Email";
            }

            var passwordHasher = new PasswordHasher<IdentityUser>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginModel.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return "Invalid Password";
            }

            return GenerateToken(user);
        }

        private string GenerateToken(IdentityUser user)
        {
            var claims = new[]
            {
                      new Claim(ClaimTypes.NameIdentifier, user.Id),
                      new Claim(ClaimTypes.Name, user.UserName),
                      new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

               var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

               var expiry = DateTime.Now.AddHours(1);

            var token = new JwtSecurityToken
                (
                   issuer: _configuration["Jwt:Issuer"],
                   audience: _configuration["Jwt:Audience"],
                   claims: claims,
                   expires: expiry,
                   signingCredentials: creds
                 );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

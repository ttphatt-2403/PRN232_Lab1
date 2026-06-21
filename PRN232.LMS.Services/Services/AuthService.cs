using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.UnitOfWork;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;

namespace PRN232.LMS.Services.Services
{
    public class AuthService : IAuthService
    {
        private const int AccessTokenExpiryMinutes = 60;
        private const int RefreshTokenExpiryDays = 7;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<AuthResultModel?> LoginAsync(string username, string password)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(username);
            if (user == null || !await IsValidPasswordAsync(user, password))
            {
                return null;
            }

            return await CreateTokenPairAsync(user);
        }

        public async Task<AuthResultModel?> RefreshTokenAsync(string refreshToken)
        {
            var token = await _unitOfWork.RefreshTokens.GetActiveTokenAsync(refreshToken);
            if (token == null)
            {
                return null;
            }

            token.IsRevoked = true;
            _unitOfWork.RefreshTokens.Update(token);

            return await CreateTokenPairAsync(token.User);
        }

        private Task<bool> IsValidPasswordAsync(User user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return Task.FromResult(result != PasswordVerificationResult.Failed);
        }

        private async Task<AuthResultModel> CreateTokenPairAsync(User user)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(AccessTokenExpiryMinutes);
            var accessToken = GenerateAccessToken(user, expiresAt);
            var refreshTokenValue = GenerateRefreshToken();

            await _unitOfWork.RefreshTokens.InsertAsync(new RefreshToken
            {
                UserId = user.UserId,
                Token = refreshTokenValue,
                ExpiryDate = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            });

            await _unitOfWork.SaveChangesAsync();

            return new AuthResultModel
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                ExpiresIn = AccessTokenExpiryMinutes * 60
            };
        }

        private string GenerateAccessToken(User user, DateTime expiresAt)
        {
            var secret = _configuration["Jwt:Secret"]
                ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
            var issuer = _configuration["Jwt:Issuer"] ?? "PRN232.LMS";
            var audience = _configuration["Jwt:Audience"] ?? "PRN232.LMS.Client";

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.Username),
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }
    }
}

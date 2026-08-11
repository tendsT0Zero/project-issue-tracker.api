using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ProjectIssueTracker.api.DTOs.Auth;
using ProjectIssueTracker.api.Models;

namespace ProjectIssueTracker.api.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;

        public AuthService(UserManager<AppUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            try
            {
                var userExists = await _userManager.FindByEmailAsync(dto.Email);
                if (userExists != null)
                {
                    return new AuthResponseDto { IsSuccess = false, Message = "User already exists with this email." };
                }

                var user = new AppUser
                {
                    UserName = dto.Username,
                    FullName = dto.FullName,
                    Email = dto.Email,
                    EmployeeId = dto.EmployeeId,
                    TelegramUsername = dto.TelegramUsername
                };

                var result = await _userManager.CreateAsync(user, dto.Password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return new AuthResponseDto { IsSuccess = false, Message = $"Registration failed: {errors}" };
                }

                return new AuthResponseDto { IsSuccess = true, Message = "User registered successfully." };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto { IsSuccess = false, Message = $"An error occurred during registration: {ex.Message}" };
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(dto.UsernameOrEmail) 
                           ?? await _userManager.FindByEmailAsync(dto.UsernameOrEmail);

                if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                {
                    return new AuthResponseDto { IsSuccess = false, Message = "Invalid credentials." };
                }

                var token = await GenerateJwtTokenAsync(user);
                var refreshToken = GenerateRefreshToken();

                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                await _userManager.UpdateAsync(user);

                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Token = token,
                    RefreshToken = refreshToken,
                    Message = "Login successful."
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto { IsSuccess = false, Message = $"An error occurred during login: {ex.Message}" };
            }
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            try
            {
                var principal = GetPrincipalFromExpiredToken(dto.Token);
                if (principal == null)
                {
                    return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token or refresh token." };
                }

                var username = principal.Identity?.Name;
                var user = await _userManager.FindByNameAsync(username!);

                if (user == null || user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                {
                    return new AuthResponseDto { IsSuccess = false, Message = "Invalid access token or refresh token." };
                }

                var newAccessToken = await GenerateJwtTokenAsync(user);
                var newRefreshToken = GenerateRefreshToken();

                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                await _userManager.UpdateAsync(user);

                return new AuthResponseDto
                {
                    IsSuccess = true,
                    Token = newAccessToken,
                    RefreshToken = newRefreshToken,
                    Message = "Token refreshed successfully."
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDto { IsSuccess = false, Message = $"An error occurred while refreshing token: {ex.Message}" };
            }
        }

        private async Task<string> GenerateJwtTokenAsync(AppUser user)
        {
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var userRoles = await _userManager.GetRolesAsync(user);
            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                expires: DateTime.UtcNow.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidAudience = _config["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken || 
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }
    }
}

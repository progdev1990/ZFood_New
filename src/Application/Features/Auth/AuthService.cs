using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace Application.Features.Auth
{
    public class AuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly string _ssoSecretKey; // from Jamkaran
        private readonly string _appSecretKey; // for our own internal token

        public AuthService(IUnitOfWork uow, string ssoSecretKey, string appSecretKey)
        {
            _uow = uow;
            _ssoSecretKey = ssoSecretKey;
            _appSecretKey = appSecretKey;
        }

        public async Task<AuthResultDto> ProcessSsoLoginAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
                return new AuthResultDto { IsSuccess = false, Message = "Token missing" };

            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_ssoSecretKey);

            try
            {
                // SECURE VALIDATION! No more bypass.
                handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwt = (JwtSecurityToken)validatedToken;
                var phone = jwt.Claims.FirstOrDefault(c => c.Type == "phone_number")?.Value;

                if (string.IsNullOrEmpty(phone))
                    return new AuthResultDto { IsSuccess = false, Message = "Invalid token payload" };

                // Fix phone format if needed (e.g. adding 0)
                if (!phone.StartsWith("0")) phone = "0" + phone;

                var user = await _uow.Users.GetByMobileAsync(phone);
                bool requiresProfileCompletion = false;

                if (user == null)
                {
                    // SSO User does not exist in our DB.
                    // Instead of failing, we create an initial record.
                    user = new User
                    {
                        Mobile = phone,
                        Role = "Zaer",
                        CreatedAt = DateTime.UtcNow
                    };
                    await _uow.Users.AddAsync(user);
                    await _uow.SaveChangesAsync();
                    requiresProfileCompletion = true;
                }
                else if (user.Profile == null || string.IsNullOrEmpty(user.Profile.NationalCode))
                {
                    requiresProfileCompletion = true;
                }

                // Generate our OWN internal JWT token for the App (stateless, fast, scalable)
                var internalToken = GenerateInternalAppToken(user);

                return new AuthResultDto
                {
                    IsSuccess = true,
                    Mobile = phone,
                    RequiresProfileCompletion = requiresProfileCompletion,
                    AppToken = internalToken
                };
            }
            catch (Exception)
            {
                return new AuthResultDto { IsSuccess = false, Message = "Unauthorized or Token Expired" };
            }
        }

        private string GenerateInternalAppToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_appSecretKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.MobilePhone, user.Mobile),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

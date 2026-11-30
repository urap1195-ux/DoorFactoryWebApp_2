using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DoorFactoryWebApp.Configuration;
using DoorFactoryWebApp.Models.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DoorFactoryWebApp.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;

        public JwtTokenService(IOptions<JwtSettings> options)
        {
            _settings = options.Value;

            if (string.IsNullOrWhiteSpace(_settings.Secret) || _settings.Secret.Length < 32)
                throw new InvalidOperationException(
                    "JWT Secret не настроен или короче 32 символов. Проверь секцию 'Jwt' в appsettings.json.");
        }

        public (string Token, DateTime ExpiresAt) GenerateToken(Account account)
        {
            if (account.Role == null)
                throw new InvalidOperationException("У аккаунта не загружена роль (нужен Include).");
            if (account.Employee == null)
                throw new InvalidOperationException("У аккаунта не загружен сотрудник (нужен Include).");

            var expiresAt = DateTime.UtcNow.AddHours(_settings.ExpirationHours);

            var claims = new List<Claim>
            {
                // Стандартные JWT-claims
                new(JwtRegisteredClaimNames.Sub, account.AccountId.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                // Claims, понятные ASP.NET Core (для [Authorize(Roles="...")] и User.Identity.Name)
                new(ClaimTypes.NameIdentifier, account.AccountId.ToString()),
                new(ClaimTypes.Name, account.Username),
                new(ClaimTypes.Role, account.Role.Name),

                // Кастомные claims — пригодятся Android-клиенту и логам
                new("employeeId", account.EmployeeId.ToString()),
                new("employeeName", account.Employee.FullName),
                new("roleName", account.Role.Name)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expiresAt);
        }
    }
}
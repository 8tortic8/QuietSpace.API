using CyberCafe.API.Data;
using CyberCafe.API.DTOs;
using CyberCafe.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CyberCafe.API.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(AppDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            try
            {
                _logger.LogInformation(" Проверка существующего email: {Email}", dto.Email);

                if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                {
                    _logger.LogWarning(" Email уже зарегистрирован: {Email}", dto.Email);
                    throw new Exception("Email already registered");
                }

                _logger.LogInformation(" Проверка существующего username: {Username}", dto.Username);

                if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                {
                    _logger.LogWarning(" Username уже занят: {Username}", dto.Username);
                    throw new Exception("Username already taken");
                }

                _logger.LogInformation(" Хэширование пароля...");
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

                _logger.LogInformation(" Создание пользователя...");
                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    PasswordHash = passwordHash,
                    Role = "User",
                    Balance = 0
                };

                _logger.LogInformation(" Сохранение в базу данных...");
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation(" Пользователь создан: Id={Id}, Username={Username}", user.Id, user.Username);

                _logger.LogInformation(" Генерация JWT токена...");
                string token = GenerateJwtToken(user);

                return new AuthResponseDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Token = token,
                    Role = user.Role
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Ошибка при регистрации");
                throw;
            }
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            try
            {
                _logger.LogInformation(" Поиск пользователя по email: {Email}", dto.Email);

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (user == null)
                {
                    _logger.LogWarning(" Пользователь не найден: {Email}", dto.Email);
                    throw new Exception("Invalid email or password");
                }

                _logger.LogInformation(" Проверка пароля для пользователя: {Username}", user.Username);

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    _logger.LogWarning(" Неверный пароль для: {Email}", dto.Email);
                    throw new Exception("Invalid email or password");
                }

                _logger.LogInformation(" Пароль верный");

                _logger.LogInformation(" Генерация JWT токена...");
                string token = GenerateJwtToken(user);

                _logger.LogInformation(" Вход успешен для: {Username}", user.Username);

                return new AuthResponseDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Token = token,
                    Role = user.Role
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Ошибка при входе");
                throw;
            }
        }

        private string GenerateJwtToken(User user)
        {
            try
            {
                var jwtSecret = _configuration["Jwt:Secret"] ?? throw new Exception("JWT Secret not configured");

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(24),
                    signingCredentials: credentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                _logger.LogInformation(" JWT токен создан");

                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Ошибка генерации JWT токена");
                throw;
            }
        }
    }
}

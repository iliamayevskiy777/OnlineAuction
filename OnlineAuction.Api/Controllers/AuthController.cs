using Microsoft.AspNetCore.Mvc;
using OnlineAuction.Api.Dtos;
using OnlineAuction.Api.Models;
using OnlineAuction.Api.Services;
using OnlineAuction.Api.Storage;

namespace OnlineAuction.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IRepository<User> userRepository,
    ITokenService tokenService) : ControllerBase
{
    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var allUsers = await userRepository.GetAllAsync();
        if (allUsers.Any(u => string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new { error = "Користувач із таким Email вже існує" });
        }

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = PasswordHelper.HashPassword(dto.Password),
            Role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role
        };

        await userRepository.AddAsync(user);

        return Ok(new { message = "Користувача успішно зареєстровано", role = user.Role });
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var allUsers = await userRepository.GetAllAsync();
        var user = allUsers.FirstOrDefault(u => string.Equals(u.Email, dto.Email, StringComparison.OrdinalIgnoreCase));

        if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
        {
            return Unauthorized(new { error = "Невірний email або пароль" });
        }

        // Генерація пари access і refresh токенів
        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();

        // Збереження refresh токена у користувача на 7 днів
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await userRepository.UpdateAsync(user);

        return Ok(new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Email = user.Email,
            Role = user.Role
        });
    }

    // POST: api/auth/refresh
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshTokenRequestDto dto)
    {
        var user = await userRepository.GetByIdAsync(dto.UserId);
        if (user == null)
        {
            return Unauthorized(new { error = "Користувача не знайдено" });
        }

        // Перевірка відповідності та строку дії refresh токена
        if (user.RefreshToken != dto.RefreshToken ||
            user.RefreshTokenExpiryTime == null ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return Unauthorized(new { error = "Недійсний або прострочений refresh token" });
        }

        // Оновлення (ротація) токенів
        var newAccessToken = tokenService.GenerateAccessToken(user);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await userRepository.UpdateAsync(user);

        return Ok(new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            Email = user.Email,
            Role = user.Role
        });
    }
}

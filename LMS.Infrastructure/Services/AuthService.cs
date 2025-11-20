using LMS.Application.Interfaces.Auth;
using LMS.Application.DTOs.Auth;
using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace LMS.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _config;

    public AuthService(ApplicationDbContext db,
                       ITokenService tokenService,
                       IPasswordHasher<User> passwordHasher,
                       IConfiguration config)
    {
        _db = db;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(x => x.Email == request.Email))
            throw new Exception("User already exists");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email
        };

        // Hash password
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Assign default role: Student
        var studentRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Student");

        if (studentRole == null)
        {
            studentRole = new Role { Name = "Student" };
            _db.Roles.Add(studentRole);
            await _db.SaveChangesAsync();
        }

        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = studentRole.Id });
        await _db.SaveChangesAsync();

        return await GenerateTokens(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user == null)
            throw new Exception("Invalid credentials");

        var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
            throw new Exception("Invalid credentials");

        return await GenerateTokens(user);
    }

    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        var token = await _db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == refreshToken && !x.IsRevoked);

        if (token == null || token.ExpiresAt < DateTime.UtcNow)
            throw new Exception("Invalid refresh token");

        // Revoke old token
        token.IsRevoked = true;
        await _db.SaveChangesAsync();

        return await GenerateTokens(token.User!);
    }

    private async Task<AuthResponse> GenerateTokens(User user)
    {
        var roles = await _db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Include(ur => ur.Role)
            .Select(ur => ur.Role!.Name)
            .ToListAsync();

        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(int.Parse(_config["JwtSettings:RefreshTokenExpirationDays"]))
        };

        _db.RefreshTokens.Add(refreshTokenEntity);
        await _db.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpires = DateTime.UtcNow.AddMinutes(
        int.Parse(_config["JwtSettings:AccessTokenExpirationMinutes"])
    ),
            Role = roles.FirstOrDefault() ?? "Student"   
        };



    }
}

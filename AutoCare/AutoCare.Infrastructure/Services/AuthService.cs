using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AutoCare.Application;
using AutoCare.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
namespace AutoCare.Infrastructure;
public class AuthService(Db db, SymmetricSecurityKey key) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest r)
    {
        if (await db.Users.AnyAsync(u => u.Email == r.Email)) throw new BusinessException("That email is already registered.");
        var user = new User { Name = r.Name, Email = r.Email, Hash = BCrypt.Net.BCrypt.HashPassword(r.Password), Role = await db.Users.AnyAsync() ? Role.Mechanic : Role.Admin };
        db.Add(user);
        await db.SaveChangesAsync();
        return Token(user);
    }
    public async Task<AuthResponse> LoginAsync(LoginRequest r)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == r.Email);
        return user != null && BCrypt.Net.BCrypt.Verify(r.Password, user.Hash) ? Token(user) : throw new BusinessException("Wrong email or password.");
    }
    AuthResponse Token(User u) => new(u.Name, u.Role.ToString(), new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        claims: [new Claim(ClaimTypes.Name, u.Name), new Claim(ClaimTypes.Role, u.Role.ToString())], expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: new(key, SecurityAlgorithms.HmacSha256))));
}

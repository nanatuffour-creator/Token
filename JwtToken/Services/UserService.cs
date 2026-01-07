using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JwtToken.Data;
using JwtToken.Dtos;
using JwtToken.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JwtToken.Services;

public class UserService(DataContext context, IConfiguration configuration)
{
    private readonly DataContext _context = context;

    private static readonly User user = new();
    public async Task AddUser(UserDto dto)
    {
        var hashPassword = new PasswordHasher<User>().HashPassword(user, dto.Password!);
        // dto.Password = hashPassword;
        var newUser = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = hashPassword
        };
        _context.Add(newUser);
        await _context.SaveChangesAsync();
    }

    public async Task<string>? VerifyUser(LoginDto dto)
    {
        var loginName = await _context.Users.FirstOrDefaultAsync(u => u.Name == dto.Name);

        if (loginName == null)
            return "User not Found";

        if (new PasswordHasher<User>().VerifyHashedPassword(loginName, loginName.Password!, dto.Password!) == PasswordVerificationResult.Failed)
            return "Wrong Password";


        var claim = new List<Claim>
        {
            new Claim(ClaimTypes.Name, loginName.Name!)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("AppSettings:Issuer"),
            audience: configuration.GetValue<string>("AppSettings:Audience"),
            claims: claim,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }

    
}

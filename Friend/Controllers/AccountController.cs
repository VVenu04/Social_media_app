using System;
using System.Security.Cryptography;
using System.Text;
using Friend.Data;
using Friend.DTOs;
using Friend.Entities;
using Friend.Extensions;
using Friend.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Friend.Controllers;

public class AccountController(AppDbContext context, ITokenService tokenService) : BaseApiController
{
    [HttpPost("register")] // http://localhost:5170/api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterUserDto registerUserDto)
    {
        if(await UserExists(registerUserDto.Email)) return BadRequest("Email is already taken");
        using var hmac = new HMACSHA512();
        var user = new AppUser
        {
            DisplayName = registerUserDto.DisplayName,
            Email = registerUserDto.Email,
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerUserDto.Password)),
            PasswordSalt = hmac.Key
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user.ToDto(tokenService);
    }

    [HttpPost("login")] // http://localhost:5170/api/account/login
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await context.Users.SingleOrDefaultAsync(x => x.Email == loginDto.Email);
        if (user == null) return Unauthorized("Invalid email address");

        using var hmac = new HMACSHA512(user.PasswordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password)); // compute the hash of the password provided during login

        for (int i = 0; i < computedHash.Length; i++)
        {
            if (computedHash[i] != user.PasswordHash[i]) return Unauthorized("Invalid password");
        }

        return user.ToDto(tokenService);
    }

    private async Task<bool> UserExists(string email)
    {
        return await context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
    }
}

// http://localhost:5170/api/account/register?email=kathir@example.com&displayName=Kathir&password=P@ssw0rd123!


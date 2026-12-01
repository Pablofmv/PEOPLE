using Data;
using DTOs;
using Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthController(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher
    )
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request
    )
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users
            .AnyAsync(u => u.Email == email);
        
        if (exists)
        {
            return Conflict("Email already registered.");
        }

        var user = new User
        {
            Email = email
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password
        );

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if(ex.InnerException is PostgresException pgExpcetion &&
            pgExpcetion.SqlState == PostgresErrorCodes.UniqueViolation &&
            pgExpcetion.ConstraintName == "IX_Users_Email"
            )
            {
                return Conflict("Email already registered.");
            }

            throw;
        }

        return StatusCode(201, new {
            user.Id,
            user.Email
        });

    }
}
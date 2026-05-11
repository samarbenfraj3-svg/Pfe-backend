using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using STB_API.Data;
using STB_API.Models;
using STB_API.DTOs;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Mdp == dto.Mdp);
        if (user == null)
            return Unauthorized(new { message = "Email ou mot de passe incorrect" });
        var token = GenererToken(user);
        return Ok(new { token, cin = user.Cin, nom = user.Nom, prenom = user.Prenom, email = user.Email });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user)
    {
        var existe = await _db.Users.AnyAsync(u => u.Cin == user.Cin || u.Email == user.Email);
        if (existe) return BadRequest(new { message = "Utilisateur déjà existant" });
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Compte créé avec succès" });
    }

    private string GenererToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim("cin", user.Cin.ToString()),
            new Claim("email", user.Email),
            new Claim("nom", $"{user.Prenom} {user.Nom}")
        };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
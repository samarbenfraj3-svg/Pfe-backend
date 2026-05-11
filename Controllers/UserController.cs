using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.DTOs;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;
    public UserController(AppDbContext db) { _db = db; }

    // GET api/user/{cin}
    [HttpGet("{cin}")]
    public async Task<IActionResult> GetUser(int cin)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Cin == cin);

        if (user == null) return NotFound();

        return Ok(new {
            cin = user.Cin,
            nom = user.Nom,
            prenom = user.Prenom,
            email = user.Email,
            telephone = user.Telephone,
            adresse = user.Adresse,
            dateNaissance = user.DateNaissance
                .ToString("dd/MM/yyyy")
        });
    }

    // PUT api/user/{cin}
    [HttpPut("{cin}")]
    public async Task<IActionResult> UpdateUser(
        int cin, [FromBody] UpdateUserDTO dto)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Cin == cin);

        if (user == null) return NotFound();

        if (!string.IsNullOrEmpty(dto.Telephone))
            user.Telephone = dto.Telephone;
        if (!string.IsNullOrEmpty(dto.Adresse))
            user.Adresse = dto.Adresse;
        if (!string.IsNullOrEmpty(dto.Email))
            user.Email = dto.Email;

        _db.Users.Update(user);
        await _db.SaveChangesAsync();

        return Ok(new {
            success = true,
            message = "Informations mises à jour avec succès"
        });
    }

    // ✅ PUT api/user/{cin}/changer-mdp
    [HttpPut("{cin}/changer-mdp")]
    public async Task<IActionResult> ChangerMdp(
        int cin, [FromBody] ChangerMdpDTO dto)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Cin == cin);

        if (user == null)
            return NotFound(new { message = "Utilisateur introuvable" });

        // Vérifier ancien mot de passe
        if (user.Mdp != dto.AncienMdp)
            return BadRequest(new {
                message = "Ancien mot de passe incorrect"
            });

        // Vérifier confirmation
        if (dto.NouveauMdp != dto.ConfirmationMdp)
            return BadRequest(new {
                message = "Les mots de passe ne correspondent pas"
            });

        // Vérifier longueur minimum
        if (dto.NouveauMdp.Length < 6)
            return BadRequest(new {
                message = "Le mot de passe doit contenir au moins 6 caractères"
            });

        // Sauvegarder
        user.Mdp = dto.NouveauMdp;
        _db.Users.Update(user);
        await _db.SaveChangesAsync();

        Console.WriteLine($"MDP changé → CIN:{cin}");

        return Ok(new {
            success = true,
            message = "Mot de passe modifié avec succès"
        });
    }
}
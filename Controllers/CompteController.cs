using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.DTOs;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompteController : ControllerBase
{
    private readonly AppDbContext _db;
    public CompteController(AppDbContext db) { _db = db; }

    // GET api/compte/{cin}
    [HttpGet("{cin}")]
    public async Task<IActionResult> GetCompte(int cin)
    {
        var compte = await _db.Comptes
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CinUser == cin);

        if (compte == null) return NotFound();

        return Ok(new {
            numeroCompte = compte.NumeroCompte,
            rib = compte.RIB,
            solde = compte.Solde,
            plafond = compte.Plafond,
            retraitBloque = compte.RetraitBloque,
            proprietaire =
                $"{compte.User?.Prenom} {compte.User?.Nom}",
            cin = compte.CinUser
        });
    }

    // GET api/compte/{cin}/transactions
    [HttpGet("{cin}/transactions")]
    public async Task<IActionResult> GetTransactions(int cin)
    {
        var compte = await _db.Comptes
            .FirstOrDefaultAsync(c => c.CinUser == cin);
        if (compte == null) return NotFound();

        var transactions = await _db.Transactions
            .Where(t => t.NumeroCompte == compte.NumeroCompte)
            .OrderByDescending(t => t.DateTransaction)
            .Select(t => new {
                id = t.IdTransaction,
                type = t.TypeTransaction,
                montant = t.Montant,
                date = t.DateTransaction,
                beneficiaire = t.Beneficiaire
            })
            .ToListAsync();

        return Ok(transactions);
    }

    // ✅ PUT api/compte/{cin}/bloquer-retrait
    [HttpPut("{cin}/bloquer-retrait")]
    public async Task<IActionResult> BloquerRetrait(int cin)
    {
        // Chercher directement avec tracking EF
        var compte = await _db.Comptes
            .Where(c => c.CinUser == cin)
            .FirstOrDefaultAsync();

        if (compte == null)
            return NotFound(new { message = "Compte introuvable" });

        // Modifier et sauvegarder
        compte.RetraitBloque = true;
        _db.Comptes.Update(compte);
        var saved = await _db.SaveChangesAsync();

        Console.WriteLine($"BloquerRetrait → CIN:{cin} → saved:{saved}");

        return Ok(new {
            success = true,
            message = "Retrait bloqué avec succès",
            retraitBloque = true,
            date = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        });
    }

    // ✅ PUT api/compte/{cin}/debloquer-retrait
    [HttpPut("{cin}/debloquer-retrait")]
    public async Task<IActionResult> DebloquerRetrait(int cin)
    {
        var compte = await _db.Comptes
            .Where(c => c.CinUser == cin)
            .FirstOrDefaultAsync();

        if (compte == null)
            return NotFound(new { message = "Compte introuvable" });

        compte.RetraitBloque = false;
        _db.Comptes.Update(compte);
        var saved = await _db.SaveChangesAsync();

        Console.WriteLine($"DebloquerRetrait → CIN:{cin} → saved:{saved}");

        return Ok(new {
            success = true,
            message = "Retrait débloqué avec succès",
            retraitBloque = false,
            date = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        });
    }
}
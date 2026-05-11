using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;
using STB_API.DTOs;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FactureController : ControllerBase
{
    private readonly AppDbContext _db;
    public FactureController(AppDbContext db) { _db = db; }

    // 1. Verifier la facture avant le paiement
    [HttpGet("verifier/{codeBarre}")]
    public async Task<IActionResult> VerifierFacture(string codeBarre)
    {
        // Hna n-thabtou f el base ken el facture mawjouda
        var facture = await _db.Factures.FirstOrDefaultAsync(f => f.CodeBarre == codeBarre);
        
        if (facture == null) 
        {
            // Ken ma l9inehach, n-rajjou error message
            return NotFound(new { message = "Facture introuvable. Veuillez vérifier le code." });
        }

        return Ok(facture);
    }

    // 2. Get all factures by CIN (li inti 3amaltha deja)
    [HttpGet("{cin}")]
    public async Task<IActionResult> GetFactures(int cin)
    {
        var compte = await _db.Comptes.FirstOrDefaultAsync(c => c.CinUser == cin);
        if (compte == null) return NotFound();
        var factures = await _db.Factures.Where(f => f.NumeroCompte == compte.NumeroCompte).ToListAsync();
        return Ok(factures);
    }

    // 3. Payer la facture (Redirection vers STEG f Flutter, ama n-khallouh ken t7eb t-garde trace f el base)
    [HttpPost("payer")]
    public async Task<IActionResult> PayerFacture([FromBody] PayerFactureDTO dto)
    {
        var compte = await _db.Comptes.FirstOrDefaultAsync(c => c.CinUser == dto.CinUser);
        if (compte == null) return NotFound();
        if (compte.Solde < dto.Montant) return BadRequest(new { message = "Solde insuffisant" });

        compte.Solde -= dto.Montant;
        
        // On enregistre la transaction
        _db.Transactions.Add(new Transaction { 
            TypeTransaction = "Paiement Facture " + dto.Fournisseur, 
            Montant = dto.Montant, 
            DateTransaction = DateTime.Now, 
            Beneficiaire = 0, 
            NumeroCompte = compte.NumeroCompte 
        });

        await _db.SaveChangesAsync();
        return Ok(new { message = "Paiement validé", nouveauSolde = compte.Solde });
    }
}
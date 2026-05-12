using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;
using STB_API.DTOs;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransferController : ControllerBase
{
    private readonly AppDbContext _db;
    public TransferController(AppDbContext db) { _db = db; }

    [HttpPost("flash")]
    public async Task<IActionResult> TransferFlash(
        [FromBody] TransferFlashDTO dto)
    {
        // Vérifier compte source
        var compteSource = await _db.Comptes
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CinUser == dto.CinSource);

        if (compteSource == null)
            return NotFound(new {
                message = "Compte source introuvable"
            });

        // Vérifier solde
        if (compteSource.Solde < dto.Montant)
            return BadRequest(new {
                message = "Solde insuffisant",
                soldeActuel = compteSource.Solde
            });

        // Vérifier compte bénéficiaire
        var compteDest = await _db.Comptes
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.RIB == dto.RIBBeneficiaire);

        if (compteDest == null)
            return NotFound(new {
                message = "Bénéficiaire introuvable. " +
                    "Vérifiez le RIB saisi."
            });

        // Débit source
        compteSource.Solde -= dto.Montant;
        // Crédit destination
        compteDest.Solde += dto.Montant;

        // Créer transaction débit
        var transactionDebit = new Transaction {
            TypeTransaction = "transfer flash",
            Montant = dto.Montant,
            DateTransaction = DateTime.Now,
            Beneficiaire = compteDest.NumeroCompte,
            NumeroCompte = compteSource.NumeroCompte
        };
        _db.Transactions.Add(transactionDebit);

        // Créer transaction crédit pour le bénéficiaire
        var transactionCredit = new Transaction {
            TypeTransaction = "virement",
            Montant = dto.Montant,
            DateTransaction = DateTime.Now,
            Beneficiaire = compteSource.NumeroCompte,
            NumeroCompte = compteDest.NumeroCompte
        };
        _db.Transactions.Add(transactionCredit);

        // Sauvegarder
        _db.Comptes.Update(compteSource);
        _db.Comptes.Update(compteDest);
        await _db.SaveChangesAsync();

        // Créer TransferFlash
        var transferFlash = new TransferFlash {
            ModeTransfer = dto.Mode,
            RIBBeneficier = dto.RIBBeneficiaire,
            Montant = dto.Montant,
            FaceIDValide = dto.FaceIDValide,
            IdTransaction = transactionDebit.IdTransaction
        };
        _db.TransfersFlash.Add(transferFlash);
        await _db.SaveChangesAsync();

        Console.WriteLine(
            $"Transfer → {dto.CinSource} → RIB:{dto.RIBBeneficiaire} " +
            $"→ {dto.Montant} TND → saved");

        return Ok(new {
            success = true,
            message = "Transfert effectué avec succès",
            nouveauSolde = compteSource.Solde,
            idTransaction = transactionDebit.IdTransaction,
            reference = $"TRF-{DateTime.Now:yyyyMMdd}-" +
                $"{transactionDebit.IdTransaction}",
            beneficiaire =
                $"{compteDest.User?.Prenom} {compteDest.User?.Nom}",
            montant = dto.Montant,
            date = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        });
    }
}
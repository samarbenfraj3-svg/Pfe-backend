using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;

namespace STB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("virement")]
        public async Task<IActionResult> EffectuerTransfert([FromBody] TransferRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Source par CIN
                var compteSource = await _context.Comptes
                    .FirstOrDefaultAsync(c => c.CinUser == request.SenderCin);

                // 2. Destination par RIB (Ena tawa badaltha RIB majuscule kima fel image)
                var compteDest = await _context.Comptes
                    .FirstOrDefaultAsync(c => c.RIB == request.BeneficiaireRib); 

                if (compteSource == null || compteDest == null)
                    return BadRequest(new { message = "Compte introuvable (Vérifiez le RIB)." });

                float montantReq = (float)request.Montant;
                if (compteSource.Solde < montantReq)
                    return BadRequest(new { message = "Solde insuffisant." });

                // 3. Mise à jour
                compteSource.Solde -= montantReq;
                compteDest.Solde += montantReq;

                // 4. Historique
                var newTrans = new Transaction
                {
                    NumeroCompte = compteSource.NumeroCompte,
                    Montant = montantReq,
                    TypeTransaction = "Virement Flash",
                    DateTransaction = DateTime.Now
                };

                _context.Transactions.Add(newTrans);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Transfert effectué avec succès !" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Erreur: " + ex.Message });
            }
        }
    }

    public class TransferRequest
    {
        public int SenderCin { get; set; }
        public int BeneficiaireRib { get; set; } // Badaltha int khater fel image el RIB mte3ek int(11)
        public decimal Montant { get; set; }
        public string? Motif { get; set; }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;

namespace STB_API.Controllers
{
    public class TransferFlashDTO
    {
        public string ModeTransfer { get; set; } = "";
        public int QrCode { get; set; }
        public int RIBBeneficier { get; set; } 
        public int RIBBeneficiaire { get; set; } 
        public float Montant { get; set; }
        public bool FaceIDValide { get; set; }
        public string NomBeneficier { get; set; } = "";
        public string? CinSource { get; set; } // Hna el CIN mta3 el user
    }

    [Route("api/[controller]")]
    [ApiController]
    public class TransferController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TransferController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("enregistrer")]
        public async Task<IActionResult> EnregistrerTransfer([FromBody] TransferFlashDTO dto)
        {
            if (dto == null) return BadRequest();

            var transfer = new TransferFlash
            {
                ModeTransfer = dto.ModeTransfer,
                QrCode = dto.QrCode,
                RIBBeneficier = dto.RIBBeneficier,
                Montant = dto.Montant,
                FaceIDValide = dto.FaceIDValide,
                NomBeneficier = dto.NomBeneficier
            };

            _db.TransfersFlash.Add(transfer);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Transfert enregistré avec succès", id = transfer.IdTransfer });
        }

        [HttpPost("flash")]
        public async Task<IActionResult> TransferFlash([FromBody] TransferFlashDTO dto)
        {
            // 1. Verif Compte Source (N-7awlou el CIN l-string bech el == ma ta3melch mouchkla)
            var compteSource = await _db.Comptes.FirstOrDefaultAsync(c => c.CinUser.ToString() == dto.CinSource);
            if (compteSource == null) return NotFound(new { message = "Compte source introuvable" });
            
            // 2. Verif Solde
            if (compteSource.Solde < dto.Montant) return BadRequest(new { message = "Solde insuffisant" });

            // 3. Verif Bénéficiaire (Types mriglin hna)
            var compteDest = await _db.Comptes.FirstOrDefaultAsync(c => c.RIB == dto.RIBBeneficiaire);
            if (compteDest == null) return NotFound(new { message = "Bénéficiaire introuvable" });

            // 4. Update des soldes
            compteSource.Solde -= dto.Montant;
            compteDest.Solde += dto.Montant;

            // 5. Création de la transaction
            var transaction = new Transaction {
                TypeTransaction = "transfer flash",
                Montant = dto.Montant,
                DateTransaction = DateTime.Now,
                Beneficiaire = compteDest.NumeroCompte,
                NumeroCompte = compteSource.NumeroCompte
            };
            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            // 6. Enregistrement TransferFlash
            var transferFlash = new TransferFlash {
                ModeTransfer = dto.ModeTransfer,
                RIBBeneficier = dto.RIBBeneficiaire,
                Montant = dto.Montant,
                FaceIDValide = dto.FaceIDValide,
                IdTransaction = transaction.IdTransaction,
                NomBeneficier = dto.NomBeneficier
            };
            
            _db.TransfersFlash.Add(transferFlash);
            await _db.SaveChangesAsync();

            return Ok(new { 
                message = "Transfert effectué avec succès", 
                nouveauSolde = compteSource.Solde,
                idTransaction = transaction.IdTransaction
            });
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;

namespace STB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarteController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET : Récupérer les cartes d'un utilisateur
        // ============================================
        [HttpGet("user/{cin}")]
        public async Task<ActionResult<IEnumerable<CarteBancaire>>> GetCartesByUser(int cin)
        {
            var compte = await _context.Comptes
                .Include(c => c.Cartes)
                .FirstOrDefaultAsync(c => c.CinUser == cin);

            if (compte == null)
            {
                return NotFound(new { message = "Aucun compte trouvé pour cet utilisateur." });
            }

            return Ok(compte.Cartes);
        }

        // ============================================
        // POST : Bloquer une carte
        // ============================================
        [HttpPost("bloquer/{numeroCarte}")]
        public async Task<IActionResult> BloquerCarte(int numeroCarte)
        {
            return await EffectuerOperation(numeroCarte, "BLOCAGE");
        }

        // ============================================
        // POST : Débloquer une carte
        // ============================================
        [HttpPost("debloquer/{numeroCarte}")]
        public async Task<IActionResult> DebloquerCarte(int numeroCarte)
        {
            return await EffectuerOperation(numeroCarte, "DEBLOCAGE");
        }

        // ============================================
        // POST : Opposition sur une carte
        // ============================================
        [HttpPost("opposition/{numeroCarte}")]
        public async Task<IActionResult> OppositionCarte(int numeroCarte)
        {
            return await EffectuerOperation(numeroCarte, "OPPOSITION");
        }

        // ============================================
        // POST : Annuler une carte
        // ============================================
        [HttpPost("annuler/{numeroCarte}")]
        public async Task<IActionResult> AnnulerCarte(int numeroCarte)
        {
            return await EffectuerOperation(numeroCarte, "ANNULATION");
        }

        // ============================================
        // Méthode privée : Effectuer l'opération
        // ============================================
        private async Task<IActionResult> EffectuerOperation(int numeroCarte, string typeOperation)
        {
            // Vérifier si la carte existe
            var carte = await _context.Cartes.FindAsync(numeroCarte);
            if (carte == null)
            {
                return NotFound(new { message = $"Carte {numeroCarte} introuvable." });
            }

            // Vérifier si l'opération est déjà effectuée (ex: carte déjà bloquée)
            var derniereOperation = await _context.OperationCartes
                .Where(o => o.NumeroCarte == numeroCarte)
                .OrderByDescending(o => o.DateOperation)
                .FirstOrDefaultAsync();

            if (derniereOperation != null && derniereOperation.TypeOperation == typeOperation && derniereOperation.Statut == "SUCCESS")
            {
                return BadRequest(new { message = $"Cette carte est déjà en statut {typeOperation.ToLower()}." });
            }

            // Enregistrer l'opération dans la base
            var operation = new OperationCarte
            {
                NumeroCarte = numeroCarte,
                TypeOperation = typeOperation,
                DateOperation = DateTime.Now,
                Statut = "SUCCESS"
            };

            _context.OperationCartes.Add(operation);
            await _context.SaveChangesAsync();

            // Message de confirmation selon le type d'opération
            string messageConfirmation = typeOperation switch
            {
                "BLOCAGE" => $"Votre carte {numeroCarte} a été bloquée avec succès. Aucune transaction ne pourra être effectuée.",
                "DEBLOCAGE" => $"Votre carte {numeroCarte} a été débloquée avec succès. Vous pouvez à nouveau l'utiliser.",
                "OPPOSITION" => $"Une opposition a été enregistrée sur votre carte {numeroCarte}. Contactez votre agence pour une nouvelle carte.",
                "ANNULATION" => $"Votre carte {numeroCarte} a été annulée définitivement.",
                _ => $"Opération {typeOperation} effectuée avec succès sur la carte {numeroCarte}."
            };

            return Ok(new
            {
                success = true,
                message = messageConfirmation,
                operation = new
                {
                    id = operation.Id,
                    type = operation.TypeOperation,
                    date = operation.DateOperation,
                    statut = operation.Statut
                }
            });
        }

        // ============================================
        // GET : Historique des opérations d'une carte
        // ============================================
        [HttpGet("historique/{numeroCarte}")]
        public async Task<ActionResult<IEnumerable<OperationCarte>>> GetHistorique(int numeroCarte)
        {
            var operations = await _context.OperationCartes
                .Where(o => o.NumeroCarte == numeroCarte)
                .OrderByDescending(o => o.DateOperation)
                .ToListAsync();

            if (!operations.Any())
            {
                return NotFound(new { message = "Aucune opération trouvée pour cette carte." });
            }

            return Ok(operations);
        }
    }
}
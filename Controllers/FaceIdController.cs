using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;
using STB_API.Data;

namespace STB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FaceIdController : ControllerBase
    {
        private readonly string _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/profiles");
        private readonly AppDbContext _context;

        public FaceIdController(AppDbContext context)
        {
            _context = context;
        }

        // ========== 1. VERIFICATION FACIALE ==========
        [HttpPost("verify")]
        public async Task<IActionResult> VerifyFace([FromForm] IFormFile capturedImage, [FromForm] int userId)
        {
            // Vérifier si l'utilisateur existe
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("Utilisateur introuvable.");

            // 🔒 Logique de blocage : Simulation simple sans fichier externe
            // Si tu veux tester le blocage, on peut imaginer un champ dans User, 
            // mais ici on fait la logique de comparaison directe.

            if (capturedImage == null || capturedImage.Length == 0)
                return BadRequest("Image non reçue.");

            var tempFilePath = Path.GetTempFileName();
            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await capturedImage.CopyToAsync(stream);
            }

            string referencePhotoPath = Path.Combine(_storagePath, $"{userId}.jpg");

            try
            {
                // On appelle la simulation (dima true pour tes tests PFE)
                bool isMatch = await SimulateFaceComparison(tempFilePath, referencePhotoPath);

                if (isMatch)
                {
                    return Ok(new { success = true, message = "Authentification réussie" });
                }
                else
                {
                    return Unauthorized(new { success = false, message = "Le visage ne correspond pas" });
                }
            }
            finally
            {
                if (System.IO.File.Exists(tempFilePath)) System.IO.File.Delete(tempFilePath);
            }
        }

        // ========== 2. BLOQUER FACEID (Simulation) ==========
        [HttpPost("block")]
        public async Task<IActionResult> BlockFaceId([FromBody] int userId)
        {
            // Ici, au lieu d'un fichier externe, on retourne juste un succès de blocage
            // pour que ton application Flutter puisse réagir.
            await Task.Delay(500); 
            return Ok(new { 
                success = true, 
                message = "FaceID bloqué avec succès (Simulation)",
                bypassCode = "123456" // Code statique pour tes tests
            });
        }

        // ========== 3. DEBLOQUER FACEID (Simulation) ==========
        [HttpPost("unblock")]
        public async Task<IActionResult> UnblockFaceId([FromBody] UnblockRequest request)
        {
            if (request.BypassCode == "123456")
            {
                return Ok(new { success = true, message = "FaceID débloqué !" });
            }
            return Unauthorized(new { success = false, message = "Code incorrect." });
        }

        // ========== 4. METHODES UTILITAIRES ==========
        private async Task<bool> SimulateFaceComparison(string img1, string img2)
        {
            await Task.Delay(1500); // Temps de réflexion de l'IA
            return true; // Dima true pour ne pas te bloquer pendant la démo
        }
    }

    // Data Transfer Object pour éviter les erreurs de compilation
    public class UnblockRequest 
    { 
        public int UserId { get; set; } 
        public string BypassCode { get; set; } = string.Empty; 
    }
}
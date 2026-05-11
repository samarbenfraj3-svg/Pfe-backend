using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BeneficiaireController : ControllerBase
{
    private readonly AppDbContext _db;
    public BeneficiaireController(AppDbContext db) { _db = db; }

    // GET api/beneficiaire/{cin}
    [HttpGet("{cin}")]
    public async Task<IActionResult> GetBeneficiaires(int cin)
    {
        var beneficiaires = await _db.Beneficiaires
            .Where(b => b.CinUser == cin)
            .OrderBy(b => b.Nom)
            .ToListAsync();
        return Ok(beneficiaires);
    }

    // POST api/beneficiaire
    [HttpPost]
    public async Task<IActionResult> AjouterBeneficiaire(
        [FromBody] Beneficiaire beneficiaire)
    {
        var existe = await _db.Beneficiaires.AnyAsync(b =>
            b.CinUser == beneficiaire.CinUser &&
            b.RIB == beneficiaire.RIB);

        if (existe) return BadRequest(new {
            message = "Ce bénéficiaire existe déjà"
        });

        _db.Beneficiaires.Add(beneficiaire);
        await _db.SaveChangesAsync();

        return Ok(new {
            message = "Bénéficiaire ajouté avec succès",
            id = beneficiaire.Id
        });
    }

    // DELETE api/beneficiaire/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> SupprimerBeneficiaire(int id)
    {
        var b = await _db.Beneficiaires.FindAsync(id);
        if (b == null) return NotFound();
        _db.Beneficiaires.Remove(b);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Bénéficiaire supprimé" });
    }
}
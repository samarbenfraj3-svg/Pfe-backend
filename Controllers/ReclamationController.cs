using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.DTOs;
using STB_API.Services;

namespace STB_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReclamationController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly OpenRouterService _openRouter;

    public ReclamationController(
        AppDbContext db,
        OpenRouterService openRouter)
    {
        _db = db;
        _openRouter = openRouter;
    }

    // GET api/reclamation/{cin}
    [HttpGet("{cin}")]
    public async Task<IActionResult> GetReclamations(int cin)
    {
        var reclamations = await _db.Reclamations
            .Where(r => r.CinUser == cin)
            .OrderByDescending(r => r.DateSoumission)
            .ToListAsync();
        return Ok(reclamations);
    }

    // POST api/reclamation/chat
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatDTO dto)
    {
        try
        {
            var reponse = await _openRouter
                .GetChatResponseAsync(dto.Message);

            return Ok(new {
                reponse = reponse,
                success = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
            return Ok(new {
                reponse = "Je suis temporairement indisponible. " +
                    "Veuillez réessayer ou appelez le 71 141 000.",
                success = false,
                error = ex.Message
            });
        }
    }
}
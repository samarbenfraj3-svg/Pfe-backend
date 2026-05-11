using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STB_API.Data;
using STB_API.Models;
using STB_API.Services;

namespace STB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly OpenRouterService _openRouter;

        public ChatController(AppDbContext context, OpenRouterService openRouter)
        {
            _context = context;
            _openRouter = openRouter;
        }

        [HttpGet("questions/{categorie}")]
        public async Task<ActionResult<IEnumerable<SystemeAi>>> GetQuestions(string categorie)
        {
            if (string.IsNullOrEmpty(categorie))
            {
                return BadRequest(new { message = "La catégorie ne peut pas être vide." });
            }

            var questions = await _context.SystemeAis
                .Where(q => q.categorie != null && q.categorie.ToLower() == categorie.ToLower())
                .OrderBy(q => q.ordre)
                .ToListAsync();

            if (questions == null || !questions.Any())
            {
                return NotFound(new { message = $"Aucune question trouvée pour : {categorie}" });
            }

            return Ok(questions);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { message = "Le message ne peut pas être vide." });
            }

            var response = await _openRouter.GetChatResponseAsync(request.Message);
            
            return Ok(new { reply = response });
        }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}
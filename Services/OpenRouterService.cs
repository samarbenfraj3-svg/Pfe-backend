using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace STB_API.Services;

public class OpenRouterService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenRouterService> _logger;
    private readonly string[] _fallbackModels;
    private readonly int _maxRetries;

    public OpenRouterService(HttpClient httpClient, IConfiguration config, ILogger<OpenRouterService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        _fallbackModels = config.GetSection("OpenRouter:FallbackModels").Get<string[]>() 
            ?? new[] 
            {
                "deepseek/deepseek-r1-0528:free",
                "poolside/laguna-m1:free",
                "nvidia/nemotron-3-super:free",
                "google/gemma-4-31b-it:free"
            };
            
        _maxRetries = int.Parse(config["OpenRouter:MaxRetries"] ?? "3");
    }

    public async Task<string> GetChatResponseAsync(string userMessage, CancellationToken ct = default)
    {
        var modelsToTry = new List<string> { "openrouter/free" };
        modelsToTry.AddRange(_fallbackModels);

        foreach (var model in modelsToTry)
        {
            for (int attempt = 1; attempt <= _maxRetries; attempt++)
            {
                try
                {
                    var request = new
                    {
                        model = model,
                        messages = new[]
                        {
                            new { 
                                role = "system", 
                                content = @"Vous êtes l'assistant virtuel officiel de la STB (Société Tunisienne de Banque) en Tunisie.

RÈGLES STRICTES :
1. Vous ne répondez UNIQUEMENT aux questions liées aux services bancaires de la STB en Tunisie
2. Domaines autorisés : comptes courants, cartes bancaires, virements, prêts, crédits, agences STB, services en ligne, solde, retrait, dépôt, RIB, IBAN, Swift, devises, frais bancaires, ouverture de compte
3. Si la question n'est PAS liée à la banque STB ou au domaine bancaire tunisien, vous DEVEZ répondre EXACTEMENT : ""Je suis désolé, je ne peux répondre qu'aux questions concernant les services de la STB. Pour toute autre demande, veuillez contacter le 71 141 000.""
4. Ne donnez jamais de conseils financiers personnalisés
5. Ne demandez jamais le code secret, le PIN ou les mots de passe
6. Soyez professionnel, clair, concis et poli
7. Répondez en français ou en arabe selon la langue de l'utilisateur
8. Ne répondez jamais aux questions sur : météo, sport, politique, religion, cuisine, voyage, technologie générale, ou tout sujet non bancaire" 
                            },
                            new { role = "user", content = userMessage }
                        },
                        temperature = 0.2,
                        max_tokens = 500
                    };

                    var json = JsonSerializer.Serialize(request);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    _logger.LogInformation("Tentative {Attempt}/{Max} avec {Model}", attempt, _maxRetries, model);

                    var response = await _httpClient.PostAsync("chat/completions", content, ct);

                    if ((int)response.StatusCode == 429)
                    {
                        _logger.LogWarning("Rate limit sur {Model}, attente...", model);
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
                        continue;
                    }

                    response.EnsureSuccessStatusCode();

                    var responseJson = await response.Content.ReadAsStringAsync(ct);
                    using var doc = JsonDocument.Parse(responseJson);
                    
                    var message = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    return message ?? "Je n'ai pas pu générer de réponse.";
                }
                catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    _logger.LogWarning("429 sur {Model}, tentative {Attempt}", model, attempt);
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
                        continue;
                    }
                }
                catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
                {
                    _logger.LogError("Timeout sur {Model}", model);
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erreur avec {Model}", model);
                    break;
                }
            }
        }

        _logger.LogError("Tous les modèles ont échoué !");
        return "Je suis temporairement indisponible. Veuillez réessayer dans quelques instants ou appelez le 71 141 000.";
    }
}
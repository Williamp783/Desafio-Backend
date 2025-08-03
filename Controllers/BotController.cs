using BackChatHT.Modelos;
using BackChatHT.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BotController : ControllerBase {
    private readonly BotRepositorio _repo;

    public BotController(BotRepositorio repo) {
        _repo = repo;
    }


    [HttpGet]
    public IActionResult GetBots() {
        var bots = _repo.ListarBots();
        return Ok(bots);
    }

    [HttpPost]
    public IActionResult CreateBot([FromBody] BotCreateRequest request) {
        var bot = new Bot {
            Nome = request.Nome,
            Personalidade = request.Personalidade
        };

        _repo.CriarBot(bot);
        return CreatedAtAction(nameof(GetBotById), new { id = bot.Id }, bot);
    }

    [HttpGet("{id}")]
    public IActionResult GetBotById(string id) {
        int idConvertido = int.Parse(id);
        var bot = _repo.BuscarPorId(idConvertido);
        return bot == null ? NotFound() : Ok(bot);
    }
}
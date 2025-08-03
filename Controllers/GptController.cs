using BackChatHT.Modelos;
using BackChatHT.Services;
using Microsoft.AspNetCore.Mvc;
using BackChatHT.Data;

namespace BackChatHT.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class GptController : ControllerBase {
        private readonly GptService _gptService;
        private readonly BotRepositorio _botRepositorio;

        public GptController(BotRepositorio botRepositorio) {
            _gptService = new GptService(); 
            _botRepositorio = botRepositorio;
        }

        [HttpPost("perguntar")]
        public async Task<IActionResult> Perguntar([FromBody] PerguntaRequest request) {
            int idConvertido = int.Parse(request.BotId);
            var bot = _botRepositorio.BuscarPorId(idConvertido);

            if (bot == null)
                return NotFound("Bot não encontrado.");

            var resposta = await _gptService.PerguntarAsync(request.Pergunta, bot.Personalidade);
            return Ok(resposta);
        }
    }
}
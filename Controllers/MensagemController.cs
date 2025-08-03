using BackChatHT.Modelos;
using BackChatHT.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackChatHT.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class MensagemController : ControllerBase {
        private readonly MensagemService _mensagemService;

        public MensagemController(MensagemService mensagemService) {
            _mensagemService = mensagemService;
        }

        [HttpGet("{botId}")]
        public async Task<IActionResult> GetMensagensDoBot(string botId) {
            int botIdInt = int.Parse(botId);
            //Console.WriteLine("cheguei até {GetMensagensDoBot}");
            var mensagens = await _mensagemService.GetMensagensPorBotAsync(botIdInt);
            return Ok(mensagens);
        }

        [HttpPost]
        public async Task<IActionResult> EnviarMensagem([FromBody] Mensagem mensagem) {
            Console.WriteLine($"BOT {mensagem.BotId} enviou: {mensagem.Conteudo}");
            await _mensagemService.EnviarMensagemAsync(mensagem);
            return Ok(mensagem);
        }
    }
}
using BackChatHT.Data;
using BackChatHT.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BackChatHT.Services {
    public class MensagemService {
        private readonly DatabaseContext _context;

        public MensagemService(DatabaseContext context) {
            _context = context;
        }

        /// <param name="botId">ID do bot cujas mensagens serão buscadas.</param>
        public async Task<List<Mensagem>> GetMensagensPorBotAsync(int botId) {
         // Console.WriteLine("cheguei até {GetMensagensPorBotAsync}");
            var consulta = _context.Mensagens
                                 .Where(m => m.BotId == botId)
                                 .OrderBy(m => m.DataHora);
            var query = consulta.ToQueryString();
            return await consulta.ToListAsync();
        }


        public async Task EnviarMensagemAsync(Mensagem mensagem) {
            _context.Mensagens.Add(mensagem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMensage() {

        }
    }
}
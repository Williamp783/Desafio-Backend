using BackChatHT.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BackChatHT.Data {
    public class MensagemRepositorio {
        private readonly DatabaseContext _context;

        public MensagemRepositorio(DatabaseContext context) {
            _context = context;
        }

        public void CriarMensagem(Mensagem msg) {
            _context.Mensagens.Add(msg);
            _context.SaveChanges();
        }

        public List<Mensagem> ListarPorBot(string botId) {
            int id = int.Parse(botId);
            var consulta = _context.Mensagens
                .Where(m => m.BotId == id)
                .OrderByDescending(m => m.DataHora);
            var query = consulta.ToQueryString();
            return consulta.ToList();

        }
    }
}
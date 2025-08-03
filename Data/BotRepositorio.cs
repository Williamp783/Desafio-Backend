using BackChatHT.Modelos;


namespace BackChatHT.Data {
    public class BotRepositorio {
        private readonly DatabaseContext _context;


        public BotRepositorio(DatabaseContext context) {
            _context = context;
        }

        public void CriarBot(Bot bot) {
            _context.Bots.Add(bot);
            _context.SaveChanges();
        }

        public List<Bot> ListarBots() => _context.Bots.ToList();

        public Bot BuscarPorId(int id) => _context.Bots.Find(id);
    }

}



namespace BackChatHT.Modelos {
    public class Mensagem {
        public int Id { get; set; }
        public int BotId { get; set; }
        public string? Conteudo { get; set; }
        public DateTime DataHora { get; set; }
        public string? Autor { get; set; }

    }
}
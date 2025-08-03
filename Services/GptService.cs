using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DotNetEnv;
using BackChatHT.Modelos;


namespace BackChatHT.Services {

    public class GptService {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GptService() {
            Env.Load();
            _httpClient = new HttpClient();
            _apiKey = Environment.GetEnvironmentVariable("API_KEY_GPT");
        }

        public async Task<string> PerguntarAsync(string pergunta, string Personalidade) {
            var requestBody = new {
                model = "gpt-4.1",
                messages = new[]
                {
                    new { role = "system", content = Personalidade },
                    new { role = "user", content = pergunta }
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseBody);
            var resposta = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return resposta;
        }
    }
}
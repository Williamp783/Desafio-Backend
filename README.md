# BackChatHT - API de ChatBots com Personalidade

Este projeto é uma **API RESTful** desenvolvida com **ASP.NET Core**, que permite:

- Criar bots com personalidades distintas;
- Enviar perguntas para os bots (simulando integração com o GPT);
- Armazenar e listar o histórico de mensagens por bot.

---

## Tecnologias Utilizadas

- C#
- Entity Framework Core
- SQL Server (LocalDB)
- Swagger (documentação da API)
- OpenAI API (GPT-4.1)
- DotNetEnv (para variáveis de ambiente)

---

## Como Executar o Projeto

### 1. Clone o repositório

```bash
git clone https://github.com/Williamp783/Desafio-Backend.git
cd BackChatHT
```

### 2. Configure o banco de dados

Abra o arquivo `Program.cs` e confirme que a string de conexão está apontando para o LocalDB:

```csharp
options.UseSqlServer("Server=(localdb)\MSSQLLocalDB;Database=BackChatDB;Trusted_Connection=True;");
```

### 3. Rode as migrações do banco de dados

```bash
dotnet ef database update
```

### 4. Crie o arquivo `.env` com sua chave da OpenAI

Com a seguinte variável:

```env
API_KEY_GPT=sk-proj-RESTANTE_DA_SUA_CHAVE
```

### 5. Execute o projeto

```bash
dotnet run
```

---

Feito por um Dev Jr em evolução.

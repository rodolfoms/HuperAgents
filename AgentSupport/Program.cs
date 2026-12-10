using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

const string agentYamlPath = "Agents/triage_agent.yaml";
const string ollamaUrl = "http://localhost:11434";
const string model = "llama3.1:latest";

var handler = new HttpClientHandler();
var httpClient = new HttpClient(handler)
{
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(3)
};

var ollama = new OllamaApiClient(httpClient);

var instructions = File.ReadAllText(agentYamlPath);

var triageAgent = ollama.AsAIAgent(new ChatClientAgentOptions
{
    Name = "TriageSentinelV1",
    Description = "Agente de triagem de chamados de suporte técnico",
    ChatOptions = new ChatOptions
    {
        ModelId = model,
        Temperature = 0.3f, 
        Instructions = instructions
    }
});

var ticket = """
    Desde as 14h de hoje o endpoint /api/pagamentos está retornando 500
    para todos os clientes. O time de negócio reportou que nenhuma transação
    está sendo processada. Logs mostram NullReferenceException no serviço
    de integração com o gateway de pagamento.
    """;

Console.WriteLine("=== Triagem de Suporte ===\n");
Console.WriteLine($"Chamado recebido:\n{ticket}\n");
Console.WriteLine("Analisando...\n");

await foreach (var token in triageAgent.RunStreamingAsync(ticket))
    Console.Write(token);

Console.WriteLine("\n\n=== Fim da triagem ===");
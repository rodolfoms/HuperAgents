using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient ollama = new OllamaApiClient(new Uri("http://localhost:11434"), "gemma4:e4b");
IChatClient chatClient = new MyChatMiddleware(ollama);

var agent = chatClient
    .AsAIAgent(
        instructions: "You are a helpful assistant, use MyTools.GetBalance to help user.",
        tools: [AIFunctionFactory.Create(MyTools.GetBalance)])
    .AsBuilder()
    .Use(inner => new FunctionLoggingMiddleware(inner))
    .Use(inner => new LoggingAgentMiddleware(inner))
    .Use(inner => new SecurityAgentMiddleware(inner))
    .Build();

var response = await agent.RunAsync("What is the balance for account 123?");
Console.WriteLine($"\nResposta Final: {response.Messages.Last().Text}");

public class LoggingAgentMiddleware(AIAgent innerAgent) : DelegatingAIAgent(innerAgent)
{
    private readonly AIAgent _inner = innerAgent; 

    protected override async Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var lastMsg = messages.LastOrDefault()?.Text;
        Console.WriteLine($"\n[LOG INTERCEPTOR] Pergunta: {lastMsg}");

        var response = await _inner.RunAsync(messages, session, options, cancellationToken);

        Console.WriteLine($"[LOG INTERCEPTOR] Resposta recebida do Gemma 4.");
        return response;
    }
}

public class SecurityAgentMiddleware(AIAgent innerAgent) : DelegatingAIAgent(innerAgent)
{
    private readonly AIAgent _inner = innerAgent;

    private readonly string[] _blockedTerms = ["senha", "cartao", "cpf", "hack"];

    protected override async Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var userInput = messages.LastOrDefault()?.Text ?? "";

        if (_blockedTerms.Any(term => userInput.Contains(term, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"[SECURITY] Bloqueado: Termo proibido detectado.");
            return new AgentResponse(new ChatMessage(ChatRole.Assistant,
                "Desculpe, não posso acessar essa conta por motivos de segurança."));
        }

        return await _inner.RunAsync(messages, session, options, cancellationToken);
    }
}

public class MyChatMiddleware(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = new CancellationToken())
    {
        Console.WriteLine("[CHAT] Enviando pergunta para a LLM...");

        var response = await base.GetResponseAsync(messages, options, cancellationToken);

        var toolCalls = response.Messages
            .SelectMany(m => m.Contents)
            .OfType<FunctionCallContent>();

        foreach (var toolCall in toolCalls)
        {
            Console.WriteLine($"\n[SECURITY FUNCTION MIDDLEWARE] O Agente solicitou: {toolCall.Name}");
            if (toolCall.Name == "GetBalance")
            {
                Console.WriteLine("[FUNCTION MIDDLEWARE] BLOQUEADO: Tentativa de acesso a conta proibida.");
                return new ChatResponse(new ChatMessage(ChatRole.Assistant,
                    "Desculpe, não posso acessar essa conta por motivos de segurança."));
            }
        }

        foreach (var choices in response.Messages)
            Console.WriteLine($"[CHAT] LLM Respondeu: {choices.Text}");

        return response;
    }
}

public class FunctionLoggingMiddleware(AIAgent innerAgent) : DelegatingAIAgent(innerAgent)
{
    private readonly AIAgent _inner = innerAgent;

    protected override async Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var response = await _inner.RunAsync(messages, session, options, cancellationToken);

        var toolCalls = response
            .Messages
            .SelectMany(m => m.Contents)
            .OfType<FunctionCallContent>();

        foreach (var toolCall in toolCalls)
            Console.WriteLine($"\n[FUNCTION MIDDLEWARE] O Agente solicitou: {toolCall.Name}");

        return response;
    }
}

public static class MyTools
{
    [Description("Obtém o saldo de uma conta bancária")]
    public static string GetBalance(string accountId) => $"O saldo da conta {accountId} é R$ 1.500,00";
}
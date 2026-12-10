using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

const string agentMarkdownPath = "Agents/code_reviewer.md";
const string codePath = "Agents/code.txt";
const string ollamaUrl = "http://localhost:11434";
const string model = "qwen2.5-coder:7b"; 

var handler = new HttpClientHandler();
var httpClient = new HttpClient(handler)
{
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(8)
};

var ollama = new OllamaApiClient(httpClient);
var instructions = File.ReadAllText(agentMarkdownPath);
var code = File.ReadAllText(codePath);

var codeReviewerAgent = ollama.AsAIAgent(new ChatClientAgentOptions
{
    Name = "CodeReviewerAgent",
    Description = "Agente especialista em revisão de código C# e .NET",
    ChatOptions = new ChatOptions
    {
        ModelId = model,
        Temperature = 0.7f,
        Instructions = instructions
    }
});

var result = await codeReviewerAgent.RunAsync<Result>(code);
Console.WriteLine($"Pontuação geral: {result.Result.OverallScore}/100");
Console.WriteLine($"Nota: {result.Result.Grade}");
Console.WriteLine($"Resumo: {result.Result.Summary}");

sealed record Result
{
    public string OverallScore { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
}




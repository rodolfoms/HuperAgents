using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

var systemPromptPath = Path.Combine(AppContext.BaseDirectory, "Agents", "schema_reviewer.md");
var schemaPath = Path.Combine(AppContext.BaseDirectory, "Agents", "schema.sql");

const string ollamaUrl = "http://localhost:11434";
const string model = "llama3.1:latest"; // 

var httpClient = new HttpClient(new HttpClientHandler())
{
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(3)
};

var instructions = File.ReadAllText(systemPromptPath);
var schema = File.ReadAllText(schemaPath);

var ollama = new OllamaApiClient(httpClient);

var agent = ollama.AsAIAgent(new ChatClientAgentOptions
{
    Name = "SchemaReviewerAgent",
    Description = "Agente especialista em revisão de schemas de banco de dados relacionais",
    ChatOptions = new ChatOptions
    {
        ModelId = model,
        Temperature = 0.3f, 
        Instructions = instructions
    }
});

Console.WriteLine("Analisando schema...\n");
var result = await agent.RunAsync<SchemaReviewResult>(schema);
var review = result.Result;

Console.WriteLine($"Score geral:  {review.OverallScore}/100");
Console.WriteLine($"Conceito:     {review.Grade}");
Console.WriteLine($"\nResumo:\n{review.Summary}");

Console.WriteLine("\nProblemas de normalização:");
foreach (var issue in review.NormalizationIssues)
    Console.WriteLine($"  - {issue}");

Console.WriteLine("\nÍndices recomendados:");
foreach (var index in review.RecommendedIndexes)
    Console.WriteLine($"  - {index}");

Console.WriteLine("\nSugestões estruturais:");
foreach (var suggestion in review.StructuralSuggestions)
    Console.WriteLine($"  - {suggestion}");

Console.WriteLine("\nPróximos passos:");
foreach (var step in review.NextSteps)
    Console.WriteLine($"  - {step}");
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

const string ollamaUrl = "http://localhost:11434";
const string model = "gemma4:e4b";

var handler = new HttpClientHandler();
var httpClient = new HttpClient(handler)
{
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(8)
};

var ollama = new OllamaApiClient(httpClient);

var imageBytes = await File.ReadAllBytesAsync("Images/image.png");

var agent = ollama
    .AsAIAgent(new ChatClientAgentOptions
    {
        Name = "ImageReviewerAgente",
        Description = "Agente especialista em revisão imagens",
        ChatOptions = new ChatOptions
        {
            ModelId = model,
            Temperature = 0.7f,
            Instructions = "Você vai receber uma imagem ou URL e vai dizer o que tem nela"
        }
    });

ChatMessage message = new(ChatRole.User, [
    new TextContent("What do you see in this image?"),
    new DataContent(imageBytes, "image/png")
]);

Console.WriteLine(await agent.RunAsync(message));
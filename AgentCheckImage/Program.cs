using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

const string ollamaUrl = "http://localhost:11434";
const string model = "llama3.2-vision:11b";

var handler = new HttpClientHandler();
var httpClient = new HttpClient(handler)
{
    BaseAddress = new Uri(ollamaUrl),
    Timeout = TimeSpan.FromMinutes(2)
};

var ollama = new OllamaApiClient(httpClient);

var imageBytes = await File.ReadAllBytesAsync("Images/image.png");
var base64Image = Convert.ToBase64String(imageBytes);
var dataUri = $"data:image/png;base64,{base64Image}";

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
    new UriContent(dataUri, "image/jpeg")
]);

Console.WriteLine(await agent.RunAsync(message));
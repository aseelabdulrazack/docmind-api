using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace DocMind.Api.Services;

public class GroqService
{
    private readonly ChatClient _client;

    public GroqService()
    {
        var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY")
           ?? throw new Exception("GROQ_API_KEY not set");
        
        var options = new OpenAIClientOptions
        {
           Endpoint= new Uri("https://api.groq.com/openai/v1")
        };

        var credential = new ApiKeyCredential(apiKey);
        var openAIClient = new OpenAIClient(credential, options);
        _client = openAIClient.GetChatClient("llama-3.3-70b-versatile");

    }

    public async Task<string> AskAsync(string prompt)
    {
        var response = await _client.CompleteChatAsync(prompt);
        return response.Value.Content[0].Text ?? "No response";
    }
}
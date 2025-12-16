using OpenAI;
using OpenAI.Chat;
using DotNetEnv;

class Program
{
    static async Task Main()
    {
        // Load environment variables from .env file
        Env.Load();

        string? apiKey = GetEnvironmentVariable("OPENAI_API_KEY", "ERROR: OPENAI_API_KEY environment variable not set.");
        if (apiKey == null) return;

        string model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o";

        var chatClient = InitializeChatClient(apiKey, model);

        Console.WriteLine("Interactive chat with context (type 'exit' or 'quit' to stop)");

        var conversationHistory = new List<ChatMessage>();
        await RunChatLoop(chatClient, conversationHistory);
    }

    private static string? GetEnvironmentVariable(string key, string errorMessage)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(value))
        {
            Console.WriteLine(errorMessage);
            Console.WriteLine("Set the environment variable and re-run.");
            return null;
        }
        return value;
    }

    private static ChatClient InitializeChatClient(string apiKey, string model)
    {
        var client = new OpenAIClient(apiKey);
        return client.GetChatClient(model: model);
    }

    private static async Task RunChatLoop(ChatClient chatClient, List<ChatMessage> conversationHistory)
    {
        while (true)
        {
            Console.Write("\nYou: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(input)) continue;
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) || input.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;

            conversationHistory.Add(new UserChatMessage(input));
            Console.WriteLine("Bot is thinking...");

            await GenerateResponse(chatClient, conversationHistory);
        }
    }

    private static async Task GenerateResponse(ChatClient chatClient, List<ChatMessage> conversationHistory)
    {
        try
        {
            var response = await chatClient.CompleteChatAsync(conversationHistory);
            var txtResponse = response.Value.Content[0].Text;

            if (!string.IsNullOrEmpty(txtResponse))
            {
                Console.WriteLine($"\nBot: {txtResponse}");
                conversationHistory.Add(new AssistantChatMessage(txtResponse));
            }
            else
            {
                Console.WriteLine("\nBot: (no response)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }
}

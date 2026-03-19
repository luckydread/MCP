using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Reflection;

namespace McpServer.Tools;

[McpServerToolType]
public class ApiAdvisorTool
{
    private static readonly string SpecPath = Path.Combine(
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!,
        "Utils", "pets-openapi.json");

    private static string? _cachedSpec;

    [McpServerTool, Description("Ask a natural language question about how the Pets API works. Returns a detailed answer based on the API specification.")]
    public static async Task<string> AskApiQuestion(
        [Description("The question to ask about the Pets API (e.g. 'How do I create a dog?', 'What fields does a cat have?', 'How do I filter pets by breed?')")] string question)
    {
        _cachedSpec ??= await File.ReadAllTextAsync(SpecPath);

        var client = new AnthropicClient();

        var messages = new List<Message>
        {
            new()
            {
                Role = RoleType.User,
                Content =
                [
                    new TextContent
                    {
                        Text = $"""
                                You are a helpful API documentation assistant. Answer questions about the Pets API
                                based strictly on the OpenAPI specification below. Be concise and include relevant
                                details such as HTTP methods, paths, request bodies, and response schemas.

                                <openapi_spec>
                                {_cachedSpec}
                                </openapi_spec>

                                Question: {question}
                                """
                    }
                ]
            }
        };

        var request = new MessageParameters
        {
            Model = AnthropicModels.Claude46Sonnet,
            MaxTokens = 1024,
            Messages = messages
        };

        var response = await client.Messages.GetClaudeMessageAsync(request);
        return response.Content.OfType<TextContent>().LastOrDefault()?.Text
               ?? "No response received.";
    }
}

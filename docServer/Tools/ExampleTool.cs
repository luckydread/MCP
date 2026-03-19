using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServer.Tools;

[McpServerToolType]
public class ExampleTool
{
    [McpServerTool, Description("Echoes the provided message back to the caller.")]
    public static string Echo([Description("The message to echo")] string message)
        => $"Echo: {message}";

    [McpServerTool, Description("Returns the current server date and time.")]
    public static string GetCurrentTime()
        => DateTime.UtcNow.ToString("o");
}

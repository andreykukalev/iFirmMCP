using ModelContextProtocol.Protocol;

namespace IFirmGlobalMcp.Utils;

public static class McpResponseHelpers
{
    public static CallToolResult CreateTextContentBlock(string text, bool isError = false)
    {
        return new CallToolResult
        {
            IsError = isError,
            Content =
            [
                new TextContentBlock
                {
                    Type = "text",
                    Text = text
                }
            ]
        };
    }
}
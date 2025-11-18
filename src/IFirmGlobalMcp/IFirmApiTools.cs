using IFirmGlobalMcp.Attributes;
using IFirmGlobalMcp.Configuration;
using IFirmGlobalMcp.Utils;
using IFirmGlobalMcp.Utils.Models;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace IFirmGlobalMcp;

[McpServerToolType]
public class IFirmApiTools
{
    private readonly IIFirmApi _iFirmApiClient;
    private readonly IFirmApiSettings _iFirmApiSettings;
    private readonly ILogger<IFirmApiTools> _logger;

    public IFirmApiTools(
        IIFirmApi iFirmApiClient,
        IFirmApiSettings iFirmApiSettings,
        ILogger<IFirmApiTools> logger)
    {
        _iFirmApiClient = iFirmApiClient;
        _iFirmApiSettings = iFirmApiSettings;
        _logger = logger;
    }

    [McpServerTool]
    [LocalizedDescription("ContactsSearch_Tool_Description", typeof(ToolsResources), typeof(Contact))]
    public async Task<CallToolResult> ContactsSearch(
        [LocalizedDescription("ContactsSearch_Select_Description", typeof(ToolsResources))] string? select = null,
        [LocalizedDescription("ContactsSearch_Filter_Description", typeof(ToolsResources))] string? filter = null,
        [LocalizedDescription("ContactsSearch_Page_Description", typeof(ToolsResources))] int? page = null,
        [LocalizedDescription("ContactsSearch_UserId_Description", typeof(ToolsResources))] int? userid= null,
        [LocalizedDescription("ContactsSearch_UserGuid_Description", typeof(ToolsResources))] string? userGuidId = null)
    {
        _logger.LogInformation($"Tool invoked: {nameof(ContactsSearch)}(" +
                               $"{nameof(select)}={select ?? "null"}, " +
                               $"{nameof(filter)}={filter ?? "null"}, " +
                               $"{nameof(page)}={page}, " +
                               $"{nameof(userid)}={userid}, " +
                               $"{nameof(userGuidId)}={userGuidId ?? "null"})");
        
        using var httpClient = new HttpClient 
        {
            BaseAddress = new Uri(_iFirmApiSettings.BaseUrl ?? throw new InvalidOperationException("BaseUrl is not configured."))
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/copilotplugin/data/fe/api/contact/search");
        request.Headers.Add("X-CSRF-TOKEN", _iFirmApiSettings.XCsrfToken ?? throw new InvalidOperationException("XCsrfToken is not configured."));
        request.Headers.Add("Cookie", _iFirmApiSettings.Cookie ?? throw new InvalidOperationException("Cookie is not configured."));

        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(select)) 
            queryParams.Add($"$select={Uri.EscapeDataString(select)}");
        
        if (!string.IsNullOrEmpty(filter)) 
            queryParams.Add($"$filter={Uri.EscapeDataString(filter)}");
        
        if (page.HasValue) 
            queryParams.Add($"$page={page.Value}");
        
        if (userid.HasValue) 
            queryParams.Add($"$userid={userid.Value}");
        
        if (!string.IsNullOrEmpty(userGuidId)) 
            queryParams.Add($"$userGuidId={Uri.EscapeDataString(userGuidId)}");

        if (queryParams.Any())
        {
            request.RequestUri = new Uri($"{request.RequestUri}?{string.Join("&", queryParams)}", UriKind.Relative);
        }

        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var contacts = await response.Content.ReadAsStringAsync();

        if(contacts.StartsWith("<html"))
        {
            throw new HttpRequestException("$MCP Tool Invocation Failed:\nReason: Received HTML response instead of expected JSON.\n" +
                                           $"Details:\n" +
                                           $"- Endpoint: {httpClient.BaseAddress}/{request.RequestUri}\n  " +
                                           $"- Parameters: {queryParams}\n" +
                                           $"Possible Cause: Invalid or malformed OData filter.\n" +
                                           $"Action: Verify the filter syntax and retry the request.");
        }
        
        var result = McpResponseHelpers.CreateTextContentBlock(contacts);
        
        _logger.LogInformation("Result: {Result}", response);
        
        return result;
    }
}

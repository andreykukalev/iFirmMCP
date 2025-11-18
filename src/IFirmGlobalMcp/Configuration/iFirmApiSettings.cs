using System.Text.Json.Serialization;

namespace IFirmGlobalMcp.Configuration;

public class IFirmApiSettings
{
    public static string SectionName = "IFirmApiSettings";
        
    [JsonPropertyName("baseUrl")]
    public string BaseUrl { get; set; } = string.Empty;
    
    [JsonPropertyName("cookie")]
    public string Cookie { get; set; } = string.Empty;
    
    [JsonPropertyName("xcsrftoken")]
    public string XCsrfToken { get; set; } = string.Empty;
}
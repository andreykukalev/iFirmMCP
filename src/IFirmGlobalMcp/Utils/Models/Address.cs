using System.Text.Json.Serialization;

namespace IFirmGlobalMcp.Utils.Models;

public class Address
{
    [JsonPropertyName("Name")]
    public string Name { get; set; }
    
    [JsonPropertyName("Format")]
    public string Format { get; set; }
    
    [JsonPropertyName("AddressKind")]
    public string AddressKind { get; set; }
    
    [JsonPropertyName("Items")]
    public AddressItems Items { get; set; }
}
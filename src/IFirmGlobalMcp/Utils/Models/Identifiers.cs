using System.Text.Json.Serialization;

namespace IFirmGlobalMcp.Utils.Models;

public class Identifiers
{
    [JsonPropertyName("BillingEntityId")]
    public string BillingEntityId { get; set; }
    
    [JsonPropertyName("SIN")]
    public string SIN { get; set; }
    
    [JsonPropertyName("ContactCreatedByUserGuid")]
    public string ContactCreatedByUserGuid { get; set; }
    
    [JsonPropertyName("ContactCreationDateTime")]
    public string ContactCreationDateTime { get; set; }
    
    [JsonPropertyName("LastUpdatedDatetime")]
    public string LastUpdatedDatetime { get; set; }
    
    [JsonPropertyName("ContactUpdatedByUserGuid")]
    public string ContactUpdatedByUserGuid { get; set; }
    
    [JsonPropertyName("InvoiceTemplateName")]
    public string InvoiceTemplateName { get; set; }
    
    [JsonPropertyName("OverdueInvoiceEmail")]
    public string OverdueInvoiceEmail { get; set; }
}
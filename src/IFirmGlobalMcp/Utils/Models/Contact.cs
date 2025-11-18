using System.Text.Json.Serialization;

namespace IFirmGlobalMcp.Utils.Models;

public class Contact
{
    [JsonPropertyName("Id")]
    public string Id { get; set; }
    
    [JsonPropertyName("ClientGuid")]
    public string ClientGuid { get; set; }
    
    [JsonPropertyName("ClientCode")]
    public string ClientCode { get; set; }
    
    [JsonPropertyName("EntityType")]
    public string EntityType { get; set; }
    
    [JsonPropertyName("EntityTypeName")]
    public string EntityTypeName { get; set; }
    
    [JsonPropertyName("Title")]
    public string Title { get; set; }
    
    [JsonPropertyName("Salutation")]
    public string Salutation { get; set; }
    
    [JsonPropertyName("Name")]
    public string Name { get; set; }
    
    [JsonPropertyName("FirstName")]
    public string FirstName { get; set; }
    
    [JsonPropertyName("LastName")]
    public string LastName { get; set; }
    
    [JsonPropertyName("MailingName")]
    public string MailingName { get; set; }
    
    [JsonPropertyName("Sex")]
    public string Sex { get; set; }
    
    [JsonPropertyName("BirthCountryCode")]
    public string BirthCountryCode { get; set; }
    
    [JsonPropertyName("Identifiers")]
    public Identifiers Identifiers { get; set; }
    
    [JsonPropertyName("Communications")]
    public Communications Communications { get; set; }
    
    [JsonPropertyName("Addresses")]
    public IEnumerable<Address> Addresses { get; set; }
}
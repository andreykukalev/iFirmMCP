using System.Text.Json.Serialization;

namespace IFirmGlobalMcp.Utils.Models;

public class AddressItems
{
     [JsonPropertyName("addressee")]
     public string Addressee { get; set; }
     
     [JsonPropertyName("appartment")]
     public string Appartment { get; set; }
     
     [JsonPropertyName("city")]
     public string City { get; set; }
     
     [JsonPropertyName("countrycode")]
     public string CountryCode { get; set; }
     
     [JsonPropertyName("iscountryforlocaladdress")]
     public string IsCountryForLocalAddress { get; set; }
     
     [JsonPropertyName("iscrmsingaporeaddresses")]
     public string IsCrmSingaporeAddresses { get; set; }
     
     [JsonPropertyName("statename")]
     public string StateName { get; set; }
     
     [JsonPropertyName("street")]
     public string Street { get; set; }
}
using System.ComponentModel;
using System.Reflection;
using System.Resources;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace IFirmGlobalMcp.Attributes;


[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Parameter)]
public class LocalizedDescriptionAttribute(string resourceKey, Type resourceType, Type? modelType = null)
    : DescriptionAttribute(GetResourceValue(resourceKey, resourceType, modelType))
{
    private static string GetResourceValue(string resourceKey, Type resourceType, Type? modelType = null)
    {
        var resourceManager = new ResourceManager(resourceType);
        var result = resourceManager.GetString(resourceKey) ?? string.Empty;

        if (modelType != null)
        {
            result += "\nAvailable properties (fields): " + string.Join(", ", GetModelPropertyNames(modelType));
        }
        
        return Regex.Replace(result, @" +", " "); // Normalize text with replacing multiple spaces with a single space.
    }
    
    private static string[] GetModelPropertyNames(Type? modelType)
    {
        if (modelType == null)
        {
            return Array.Empty<string>();
        }

        return modelType.GetProperties()
            .Select(p => p.GetCustomAttribute<JsonPropertyNameAttribute>())
            .Where(attr => attr != null)
            .Select(attr => attr.Name)
            .ToArray();
    }
}

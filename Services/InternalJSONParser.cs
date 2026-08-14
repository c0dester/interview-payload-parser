using System.Text.Json;
using InterviewPayloadParser.Models;

namespace InterviewPayloadParser.Services;

public class InternalJsonParser : IContentParser
{
    public ContentType SupportedType => ContentType.INTERNAL_JSON;

    public ParseResponse Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("Content cannot be empty.");
        }

        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Array && root.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException("Internal JSON payload must be an object or array.");
        }

        var rows = new List<Dictionary<string, object?>>();

        if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in root.EnumerateArray())
            {
                rows.Add(FlattenJson(item));
            }
        }
        else
        {
            rows.Add(FlattenJson(root));
        }

        return new ParseResponse("success", rows.Count, rows);
    }

    private static Dictionary<string, object?> FlattenJson(JsonElement element)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                result[property.Name] = ConvertJsonValue(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            result["items"] = element.EnumerateArray().Select(ConvertJsonValue).ToList();
        }
        else
        {
            result["value"] = element.ToString();
        }

        return result;
    }

    private static object? ConvertJsonValue(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var intValue) ? intValue : element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Object => element.EnumerateObject()
                .ToDictionary(p => p.Name, p => ConvertJsonValue(p.Value), StringComparer.OrdinalIgnoreCase),
            JsonValueKind.Array => element.EnumerateArray().Select(ConvertJsonValue).ToList(),
            _ => element.ToString()
        };
    }
}

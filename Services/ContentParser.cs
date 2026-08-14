using InterviewPayloadParser.Models;

namespace InterviewPayloadParser.Services;

public class ContentParser
{
    private readonly Dictionary<ContentType, IContentParser> _parsers;

    public ContentParser(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers.ToDictionary(p => p.SupportedType);
    }

    public ParseResponse Parse(ContentType type, string base64Content)
    {
        if (!_parsers.TryGetValue(type, out var parser))
        {
            throw new NotSupportedException($"Unsupported content type: {type}");
        }

        if (string.IsNullOrWhiteSpace(base64Content))
        {
            throw new ArgumentException("Content field cannot be empty.");
        }

        byte[] decodedBytes;
        try
        {
            decodedBytes = Convert.FromBase64String(base64Content);
        }
        catch (FormatException)
        {
            throw new FormatException("Content is not valid Base64.");
        }

        var decodedText = System.Text.Encoding.UTF8.GetString(decodedBytes);

        return parser.Parse(decodedText);
    }
}

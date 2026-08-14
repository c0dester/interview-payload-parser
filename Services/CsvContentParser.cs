using System.Globalization;
using CsvHelper;
using InterviewPayloadParser.Models;

namespace InterviewPayloadParser.Services;

public class CsvContentParser : IContentParser
{
    public ContentType SupportedType => ContentType.CSV;

    public ParseResponse Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("CSV content cannot be empty.");
        }

        using var reader = new StringReader(content);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        csv.Read();
        csv.ReadHeader();

        var headers = csv.HeaderRecord ?? Array.Empty<string>();
        var rows = new List<Dictionary<string, object?>>();

        while (csv.Read())
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            var record = csv.Parser.Record ?? Array.Empty<string>();

            if (record.Length < headers.Length)
            {
                throw new InvalidOperationException(
                    $"CSV row has fewer columns than the header. Missing value for column '{headers[record.Length]}'.");
            }

            for (var i = 0; i < headers.Length; i++)
            {
                var header = headers[i];
                var value = csv.GetField(i);
                row[header] = value;
            }

            rows.Add(row);
        }

        if (rows.Count == 0)
        {
            throw new InvalidOperationException("CSV content must contain at least one record.");
        }

        return new ParseResponse("success", rows.Count, rows);
    }
}

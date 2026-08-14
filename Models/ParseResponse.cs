namespace InterviewPayloadParser.Models;

public record ParseResponse(
    string Status,
    int Count,
    List<Dictionary<string, object?>> Data
);

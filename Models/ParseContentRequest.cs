namespace InterviewPayloadParser.Models;

public record ParseContentRequest
{
    public required ContentType Type { get; init; }
    public required string Content { get; init; }
}
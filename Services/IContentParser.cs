using InterviewPayloadParser.Models;

namespace InterviewPayloadParser.Services;

public interface IContentParser
{
    ContentType SupportedType { get; }
    ParseResponse Parse(string content);
}
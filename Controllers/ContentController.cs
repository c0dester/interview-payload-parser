using InterviewPayloadParser.Models;
using InterviewPayloadParser.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewPayloadParser.Controllers;

[ApiController]
[Route("api/v1")]
public class ContentController : ControllerBase
{
    private readonly ContentParser _contentParser;

    public ContentController(ContentParser contentParser)
    {
        _contentParser = contentParser;
    }

    [HttpPost("parse-content")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ParseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult ParseContent([FromBody] ParseContentRequest request)
    {
        try
        {
            var result = _contentParser.Parse(request.Type, request.Content);
            return Ok(result);
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (FormatException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

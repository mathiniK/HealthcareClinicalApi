using HealthcareApi.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using HealthcareApi.Web.Models.DTOs;

namespace HealthcareApi.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/hl7")]
public class Hl7Controller : ControllerBase
{
    private readonly IHL7Service _hl7Service;

    public Hl7Controller(IHL7Service hl7Service)
    {
        _hl7Service = hl7Service;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Consumes("text/plain")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> IngestHl7([FromBody] string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return BadRequest(new ErrorResponse("error", "Bad Request", StatusCodes.Status400BadRequest, "HL7 message cannot be empty."));

        try
        {
            await _hl7Service.ProcessHl7MessageAsync(message);
            return Accepted();
        }
        catch (Exception ex)
        {
            return BadRequest(new ErrorResponse("error", "Parsing Error", StatusCodes.Status400BadRequest, $"Error parsing HL7 message: {ex.Message}"));
        }
    }
}

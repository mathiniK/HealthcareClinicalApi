using HealthcareApi.Web.Models.DTOs;
using HealthcareApi.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HealthcareApi.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/observations")]
public class ObservationsController : ControllerBase
{
    private readonly IHealthcareService _healthcareService;

    public ObservationsController(IHealthcareService healthcareService)
    {
        _healthcareService = healthcareService;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ObservationResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateObservation([FromBody] ObservationDto observationDto)
    {
        if (observationDto.EncounterId == Guid.Empty)
            return BadRequest("Encounter ID is required.");

        var response = await _healthcareService.CreateObservationAsync(observationDto);
        return CreatedAtAction(null, new { id = response.Id }, response);
    }
}

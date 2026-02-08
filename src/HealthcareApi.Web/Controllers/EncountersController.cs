using HealthcareApi.Web.Models.DTOs;
using HealthcareApi.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HealthcareApi.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/encounters")]
public class EncountersController : ControllerBase
{
    private readonly IHealthcareService _healthcareService;

    public EncountersController(IHealthcareService healthcareService)
    {
        _healthcareService = healthcareService;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(EncounterResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateEncounter([FromBody] EncounterDto encounterDto)
    {
        if (encounterDto.PatientId == Guid.Empty)
            return BadRequest("Patient ID is required.");

        var patient = await _healthcareService.GetPatientByIdAsync(encounterDto.PatientId);
        if (patient == null) return BadRequest("Referenced patient does not exist.");

        var response = await _healthcareService.CreateEncounterAsync(encounterDto);
        return CreatedAtAction(null, new { id = response.Id }, response);
    }
}

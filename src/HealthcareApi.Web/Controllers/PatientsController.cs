using HealthcareApi.Web.Models.DTOs;
using HealthcareApi.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HealthcareApi.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/patients")]
public class PatientsController : ControllerBase
{
    private readonly IHealthcareService _healthcareService;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(IHealthcareService healthcareService, ILogger<PatientsController> logger)
    {
        _healthcareService = healthcareService;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreatePatient([FromBody] PatientDto patientDto)
    {
        var response = await _healthcareService.CreatePatientAsync(patientDto);
        return CreatedAtAction(nameof(GetPatient), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatient(Guid id)
    {
        var patient = await _healthcareService.GetPatientByIdAsync(id);
        if (patient == null)
        {
            _logger.LogWarning("Search failed: Patient with ID {PatientId} not found.", id);
            return NotFound();
        }
        return Ok(patient);
    }

    [HttpGet("{id}/observations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatientObservations(Guid id)
    {
        // First check if patient exists
        var patient = await _healthcareService.GetPatientByIdAsync(id);
        if (patient == null)
        {
            _logger.LogWarning("Observation search failed: Patient with ID {PatientId} not found.", id);
            return NotFound("Patient not found.");
        }

        var observations = await _healthcareService.GetObservationsByPatientIdAsync(id);
        return Ok(observations);
    }
}

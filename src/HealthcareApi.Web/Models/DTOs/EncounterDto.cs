using System.ComponentModel.DataAnnotations;
using HealthcareApi.Web.Validation;

namespace HealthcareApi.Web.Models.DTOs;

public record EncounterDto(
    [Required] Guid PatientId,
    [Required][RegularExpression("^(OPD|IPD|Emergency)$", ErrorMessage = "EncounterType must be 'OPD', 'IPD', or 'Emergency'.")] string EncounterType,
    [Required][NotFutureDate] DateTime StartDateTime,
    [NotFutureDate] DateTime? EndDateTime);

public record EncounterResponseDto(
    Guid Id,
    string Status,
    Guid PatientId,
    string EncounterType,
    DateTime StartDateTime,
    DateTime? EndDateTime);

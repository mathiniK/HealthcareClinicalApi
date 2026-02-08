using System.ComponentModel.DataAnnotations;
using HealthcareApi.Web.Validation;

namespace HealthcareApi.Web.Models.DTOs;

public record ObservationDto(
    [Required] Guid EncounterId,
    [Required][StringLength(10, ErrorMessage = "Code cannot exceed 10 characters.")] string Code,
    [Required] string Value,
    [Required][StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")] string Unit,
    [Required][NotFutureDate] DateTime RecordedAt);

public record ObservationResponseDto(
    Guid Id,
    string Status,
    Guid EncounterId,
    string Code,
    string Value,
    string Unit,
    DateTime RecordedAt);

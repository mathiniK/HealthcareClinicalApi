using System.ComponentModel.DataAnnotations;
using HealthcareApi.Web.Validation;

namespace HealthcareApi.Web.Models.DTOs;

public record PatientNameDto(
    [Required] string Family, 
    [Required] string Given);

public record PatientDto(
    [Required] string Identifier, 
    [Required] PatientNameDto Name, 
    [Required][RegularExpression("^(male|female|other)$", ErrorMessage = "Gender must be 'male', 'female', or 'other'.")] string Gender, 
    [Required][NotFutureDate] DateOnly BirthDate);

public record PatientResponseDto(
    Guid Id,
    string Status,
    string Identifier, 
    PatientNameDto Name, 
    string Gender, 
    DateOnly BirthDate);

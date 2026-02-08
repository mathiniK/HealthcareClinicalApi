using System.ComponentModel.DataAnnotations;

namespace HealthcareApi.Web.Models.DTOs;

public record LoginDto(
    [Required] string Username, 
    [Required] string Password);

public record LoginResponseDto(
    string Token,
    string Status = "success");

namespace HealthcareApi.Web.Models.DTOs;

public record ErrorResponse(
    string Status,
    string Title,
    int Code,
    string Detail);
using HealthcareApi.Web.Models.DTOs;

namespace HealthcareApi.Web.Services;

public interface IHealthcareService
{
    Task<PatientResponseDto> CreatePatientAsync(PatientDto patientDto);
    Task<PatientResponseDto?> GetPatientByIdAsync(Guid id);
    Task<EncounterResponseDto> CreateEncounterAsync(EncounterDto encounterDto);
    Task<ObservationResponseDto> CreateObservationAsync(ObservationDto observationDto);
    Task<IEnumerable<ObservationResponseDto>> GetObservationsByPatientIdAsync(Guid patientId);
}

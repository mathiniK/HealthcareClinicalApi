using HealthcareApi.Web.Models.DTOs;
using HealthcareApi.Web.Models.Entities;
using HealthcareApi.Web.Repositories;

namespace HealthcareApi.Web.Services;

public class HealthcareService : IHealthcareService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IEncounterRepository _encounterRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly ILogger<HealthcareService> _logger;

    public HealthcareService(
        IPatientRepository patientRepository,
        IEncounterRepository encounterRepository,
        IObservationRepository observationRepository,
        ILogger<HealthcareService> logger)
    {
        _patientRepository = patientRepository;
        _encounterRepository = encounterRepository;
        _observationRepository = observationRepository;
        _logger = logger;
    }

    public async Task<PatientResponseDto> CreatePatientAsync(PatientDto patientDto)
    {
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            Identifier = patientDto.Identifier,
            FamilyName = patientDto.Name.Family,
            GivenName = patientDto.Name.Given,
            Gender = patientDto.Gender,
            BirthDate = patientDto.BirthDate
        };

        await _patientRepository.AddAsync(patient);
        _logger.LogInformation("Successfully created patient with ID: {PatientId} and Identifier: {Identifier}", patient.Id, patient.Identifier);

        return MapToResponse(patient);
    }

    public async Task<PatientResponseDto?> GetPatientByIdAsync(Guid id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);
        if (patient == null)
        {
            _logger.LogWarning("Patient with ID: {PatientId} was not found during service lookup.", id);
            return null;
        }
        return MapToResponse(patient);
    }

    public async Task<EncounterResponseDto> CreateEncounterAsync(EncounterDto encounterDto)
    {
        var encounter = new Encounter
        {
            Id = Guid.NewGuid(),
            PatientId = encounterDto.PatientId,
            EncounterType = encounterDto.EncounterType,
            StartDateTime = encounterDto.StartDateTime,
            EndDateTime = encounterDto.EndDateTime
        };

        await _encounterRepository.AddAsync(encounter);

        return new EncounterResponseDto(
            encounter.Id,
            "success",
            encounter.PatientId,
            encounter.EncounterType,
            encounter.StartDateTime,
            encounter.EndDateTime);
    }

    public async Task<ObservationResponseDto> CreateObservationAsync(ObservationDto observationDto)
    {
        var observation = new Observation
        {
            Id = Guid.NewGuid(),
            EncounterId = observationDto.EncounterId,
            Code = observationDto.Code,
            Value = observationDto.Value,
            Unit = observationDto.Unit,
            RecordedAt = observationDto.RecordedAt
        };

        await _observationRepository.AddAsync(observation);

        return new ObservationResponseDto(
            observation.Id,
            "success",
            observation.EncounterId,
            observation.Code,
            observation.Value,
            observation.Unit,
            observation.RecordedAt);
    }

    public async Task<IEnumerable<ObservationResponseDto>> GetObservationsByPatientIdAsync(Guid patientId)
    {
        var observations = await _observationRepository.GetByPatientIdAsync(patientId);
        return observations.Select(o => new ObservationResponseDto(
            o.Id,
            "success",
            o.EncounterId,
            o.Code,
            o.Value,
            o.Unit,
            o.RecordedAt));
    }

    private static PatientResponseDto MapToResponse(Patient patient)
    {
        return new PatientResponseDto(
            patient.Id,
            "success",
            patient.Identifier,
            new PatientNameDto(patient.FamilyName, patient.GivenName),
            patient.Gender,
            patient.BirthDate);
    }
}

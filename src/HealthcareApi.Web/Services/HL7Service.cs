using System.Globalization;
using HealthcareApi.Web.Models.Entities;
using HealthcareApi.Web.Repositories;

namespace HealthcareApi.Web.Services;

public class HL7Service : IHL7Service
{
    private readonly IPatientRepository _patientRepository;
    private readonly IEncounterRepository _encounterRepository;
    private readonly IObservationRepository _observationRepository;
    private readonly ILogger<HL7Service> _logger;

    public HL7Service(
        IPatientRepository patientRepository,
        IEncounterRepository encounterRepository,
        IObservationRepository observationRepository,
        ILogger<HL7Service> logger)
    {
        _patientRepository = patientRepository;
        _encounterRepository = encounterRepository;
        _observationRepository = observationRepository;
        _logger = logger;
    }

    public async Task ProcessHl7MessageAsync(string message)
    {
        _logger.LogInformation("Processing HL7 message of length {Length}", message.Length);
        var lines = message.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        Patient? currentPatient = null;
        Encounter? currentEncounter = null;

        foreach (var line in lines)
        {
            var fields = line.Split('|');
            var segmentType = fields[0];

            if (segmentType == "PID")
            {
                currentPatient = await ParsePidSegment(fields);
                
                // Create a default encounter for HL7 ingestion if we have a patient
                if (currentPatient != null)
                {
                    currentEncounter = new Encounter
                    {
                        Id = Guid.NewGuid(),
                        PatientId = currentPatient.Id,
                        EncounterType = "HL7_Ingestion",
                        StartDateTime = DateTime.UtcNow
                    };
                    await _encounterRepository.AddAsync(currentEncounter);
                    _logger.LogInformation("Created automatic encounter {EncounterId} for HL7 ingestion", currentEncounter.Id);
                }
            }
            else if (segmentType == "OBX" && currentEncounter != null)
            {
                var observation = ParseObxSegment(fields, currentEncounter.Id);
                if (observation != null)
                {
                    await _observationRepository.AddAsync(observation);
                    _logger.LogInformation("Ingested observation {Code} for patient {PatientId}", observation.Code, currentPatient?.Id);
                }
            }
        }
    }

    private async Task<Patient?> ParsePidSegment(string[] fields)
    {
        if (fields.Length < 9)
        {
            _logger.LogWarning("HL7 PID segment has insufficient fields (found {Count})", fields.Length);
            return null;
        }

        var identifier = fields[3];
        var nameField = fields[5];
        var nameParts = nameField.Split('^');
        var familyName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
        var givenName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
        
        var dobStr = fields[7];
        DateOnly.TryParseExact(dobStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate);
        
        var genderStr = fields[8];
        var gender = genderStr == "M" ? "male" : (genderStr == "F" ? "female" : "other");

        // Check if patient exists
        var existingPatient = await _patientRepository.GetByIdentifierAsync(identifier);
        if (existingPatient != null)
        {
            _logger.LogInformation("HL7 PID refers to existing patient {PatientId}", existingPatient.Id);
            return existingPatient;
        }

        var newPatient = new Patient
        {
            Id = Guid.NewGuid(),
            Identifier = identifier,
            FamilyName = familyName,
            GivenName = givenName,
            BirthDate = birthDate,
            Gender = gender
        };

        await _patientRepository.AddAsync(newPatient);
        _logger.LogInformation("Created new patient {PatientId} from HL7 PID segment", newPatient.Id);
        return newPatient;
    }

    private Observation? ParseObxSegment(string[] fields, Guid encounterId)
    {
        if (fields.Length < 7) return null;

        var observationCode = fields[3];
        var value = fields[5];
        var unit = fields[6];

        return new Observation
        {
            Id = Guid.NewGuid(),
            EncounterId = encounterId,
            Code = observationCode,
            Value = value,
            Unit = unit,
            RecordedAt = DateTime.UtcNow
        };
    }
}

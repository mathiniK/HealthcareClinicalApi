using HealthcareApi.Web.Models.Entities;

namespace HealthcareApi.Web.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id);
    Task<Patient?> GetByIdentifierAsync(string identifier);
    Task<IEnumerable<Patient>> GetAllAsync();
    Task AddAsync(Patient patient);
}

public interface IEncounterRepository
{
    Task<Encounter?> GetByIdAsync(Guid id);
    Task<IEnumerable<Encounter>> GetByPatientIdAsync(Guid patientId);
    Task AddAsync(Encounter encounter);
}

public interface IObservationRepository
{
    Task<IEnumerable<Observation>> GetByEncounterIdAsync(Guid encounterId);
    Task<IEnumerable<Observation>> GetByPatientIdAsync(Guid patientId);
    Task AddAsync(Observation observation);
}

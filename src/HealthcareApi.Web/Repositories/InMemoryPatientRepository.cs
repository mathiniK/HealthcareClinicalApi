using System.Collections.Concurrent;
using HealthcareApi.Web.Models.Entities;

namespace HealthcareApi.Web.Repositories;

public class InMemoryPatientRepository : IPatientRepository
{
    private readonly ConcurrentDictionary<Guid, Patient> _patients = new();

    public Task<Patient?> GetByIdAsync(Guid id)
    {
        _patients.TryGetValue(id, out var patient);
        return Task.FromResult(patient);
    }

    public Task<Patient?> GetByIdentifierAsync(string identifier)
    {
        var patient = _patients.Values.FirstOrDefault(p => p.Identifier == identifier);
        return Task.FromResult(patient);
    }

    public Task<IEnumerable<Patient>> GetAllAsync()
    {
        return Task.FromResult(_patients.Values.AsEnumerable());
    }

    public Task AddAsync(Patient patient)
    {
        if (patient.Id == Guid.Empty) patient.Id = Guid.NewGuid();
        _patients[patient.Id] = patient;
        return Task.CompletedTask;
    }
}

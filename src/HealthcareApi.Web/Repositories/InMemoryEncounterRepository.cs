using System.Collections.Concurrent;
using HealthcareApi.Web.Models.Entities;

namespace HealthcareApi.Web.Repositories;

public class InMemoryEncounterRepository : IEncounterRepository
{
    private readonly ConcurrentDictionary<Guid, Encounter> _encounters = new();

    public Task<Encounter?> GetByIdAsync(Guid id)
    {
        _encounters.TryGetValue(id, out var encounter);
        return Task.FromResult(encounter);
    }

    public Task<IEnumerable<Encounter>> GetByPatientIdAsync(Guid patientId)
    {
        return Task.FromResult(_encounters.Values.Where(e => e.PatientId == patientId));
    }

    public Task AddAsync(Encounter encounter)
    {
        if (encounter.Id == Guid.Empty) encounter.Id = Guid.NewGuid();
        _encounters[encounter.Id] = encounter;
        return Task.CompletedTask;
    }
}

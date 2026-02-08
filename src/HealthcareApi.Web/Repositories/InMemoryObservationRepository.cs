using System.Collections.Concurrent;
using HealthcareApi.Web.Models.Entities;

namespace HealthcareApi.Web.Repositories;

public class InMemoryObservationRepository : IObservationRepository
{
    private readonly ConcurrentDictionary<Guid, Observation> _observations = new();
    private readonly IEncounterRepository _encounterRepository;

    public InMemoryObservationRepository(IEncounterRepository encounterRepository)
    {
        _encounterRepository = encounterRepository;
    }

    public Task<IEnumerable<Observation>> GetByEncounterIdAsync(Guid encounterId)
    {
        return Task.FromResult(_observations.Values.Where(o => o.EncounterId == encounterId));
    }

    public async Task<IEnumerable<Observation>> GetByPatientIdAsync(Guid patientId)
    {
        var encounters = await _encounterRepository.GetByPatientIdAsync(patientId);
        var encounterIds = encounters.Select(e => e.Id).ToHashSet();
        
        return _observations.Values.Where(o => encounterIds.Contains(o.EncounterId));
    }

    public Task AddAsync(Observation observation)
    {
        if (observation.Id == Guid.Empty) observation.Id = Guid.NewGuid();
        _observations[observation.Id] = observation;
        return Task.CompletedTask;
    }
}

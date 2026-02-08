namespace HealthcareApi.Web.Models.Entities;

public class Encounter
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string EncounterType { get; set; } = string.Empty; // OPD / IPD / Emergency
    public DateTime StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
}

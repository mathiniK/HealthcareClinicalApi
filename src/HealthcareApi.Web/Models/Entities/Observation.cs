namespace HealthcareApi.Web.Models.Entities;

public class Observation
{
    public Guid Id { get; set; }
    public Guid EncounterId { get; set; }
    public string Code { get; set; } = string.Empty; // BP, HR, TEMP
    public string Value { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
}

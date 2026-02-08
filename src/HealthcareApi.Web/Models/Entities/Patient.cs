namespace HealthcareApi.Web.Models.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public string Identifier { get; set; } = string.Empty;
    public string FamilyName { get; set; } = string.Empty;
    public string GivenName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
}

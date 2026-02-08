namespace HealthcareApi.Web.Services;

public interface IHL7Service
{
    Task ProcessHl7MessageAsync(string message);
}

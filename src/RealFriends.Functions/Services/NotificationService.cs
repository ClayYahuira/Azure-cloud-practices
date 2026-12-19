using Microsoft.Extensions.Logging;

namespace RealFriends.Functions.Services;

public class NotificationService
{
    private readonly ILogger<NotificationService> _logger;
    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public void Notify(EncounterLogged encounterLogged)
    {
        if (encounterLogged.Participants.Length == 0)
        {
            _logger.LogError("No participants found");
            throw new Exception("No participants found");
        }
        foreach (var participant in encounterLogged.Participants)
        {
            _logger.LogInformation("Notifying {participant} on the city {encounterLogged.City}", participant, encounterLogged);
        }
    }
}
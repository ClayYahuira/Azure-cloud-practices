using Microsoft.Azure.Functions.Worker;
using RealFriends.Functions.Services;

namespace RealFriends.Functions;

public class NotifyEncounter
{
    private readonly NotificationService _notifications;
    public  NotifyEncounter(NotificationService notifications)
    {
        _notifications = notifications;
    }

    [Function("NotifyEncounter")]
    public void Run([QueueTrigger("encounters")] EncounterLogged message)
    {
        _notifications.Notify(message);
    }
}
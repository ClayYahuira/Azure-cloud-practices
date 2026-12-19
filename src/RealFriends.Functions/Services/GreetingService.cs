using Microsoft.Extensions.Logging;

namespace RealFriends.Functions.Services;

public class GreetingService
{
    private readonly ILogger<GreetingService> _logger;
    public GreetingService(ILogger<GreetingService> logger)
    {
        _logger = logger;
    }

    public void SayHello()
    {
        _logger.LogInformation("Hello from greeting service!");
    }
}
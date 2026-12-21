using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace RealFriends.Functions;

public class SendCode
{
    private readonly ILogger<SendCode> _logger;
    public  SendCode(ILogger<SendCode> logger)
    {
        _logger = logger;
    }

    [Function("SendCode")]
    public void Run([QueueTrigger("send-code")] SendCodeMessage message)
    {
        _logger.LogInformation("Sending code {Code} to email {Email}", message.Code, message.Email);
    }
}
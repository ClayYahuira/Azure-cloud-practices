using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealFriends.Functions.Services;

namespace RealFriends.Functions;

public class Hello
{
    private readonly GreetingService _greetingService;

    public Hello(GreetingService greetingService)
    {
        _greetingService = greetingService;
    }

    [Function("Hello")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _greetingService.SayHello();
        return new OkObjectResult("Ok");
    }
}

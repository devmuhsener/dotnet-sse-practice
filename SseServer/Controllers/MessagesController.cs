using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace SseServer.Controllers;

[ApiController]
[Route("[controller]")]
public class MessagesController : ControllerBase
{
    private const string Message = """
                                   Nazar etme buralıyım.
                                   Felek ile aralıyım.
                                   O sebepten yaralıyım.
                                   Var git yoluna. 
                                   """;

    private static async IAsyncEnumerable<SseItem<string>> GenerateMessagesAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        for (var i = 0; i < 10; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            yield return new SseItem<string>(Message,
                "message")
            {
                EventId = i.ToString()
            };

            Console.WriteLine($" Message sent: {i}");
            await Task.Delay(1000, cancellationToken);
        }
    }

    [HttpGet()]
    public IResult GetStream(
        CancellationToken cancellationToken = default)
    {
        return Results.ServerSentEvents(GenerateMessagesAsync(cancellationToken));
    }
}
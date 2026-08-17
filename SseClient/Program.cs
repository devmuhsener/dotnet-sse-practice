using System.Net.Http.Headers;
using System.Text;

using var httpClient = new HttpClient();


var cancellationTokenSource = new CancellationTokenSource();


Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cancellationTokenSource.Cancel();
    Console.WriteLine("Canceling...");
};


var requestUrl = "http://localhost:8080/messages/stream";

Console.WriteLine($"SSE connection is establishing...");


try
{
    using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));


    using var response = await httpClient.SendAsync(
        request,
        HttpCompletionOption.ResponseHeadersRead,
        cancellationTokenSource.Token);


    response.EnsureSuccessStatusCode();

    await using var stream = await response.Content.ReadAsStreamAsync(cancellationTokenSource.Token);
    using var reader = new StreamReader(stream, Encoding.UTF8);

    string? lastEventId = null;
    var dataBuffer = new StringBuilder();

    while (!cancellationTokenSource.Token.IsCancellationRequested)
    {
        var line = await reader.ReadLineAsync(cancellationTokenSource.Token);

        if (line == null) break;

        if (line.StartsWith("id:"))
        {
            lastEventId = line.Substring(3).Trim();
        }
        else if (line.StartsWith("data:"))
        {
            dataBuffer.AppendLine(line.Substring(5).Trim());
        }
        else if (string.IsNullOrWhiteSpace(line) && dataBuffer.Length > 0)
        {
            var completeData = dataBuffer.ToString().TrimEnd();

            Console.WriteLine($"[Incoming Event] ID: {lastEventId} | Data: {completeData}");

            dataBuffer.Clear();
        }
    }
}
catch (OperationCanceledException e)
{
    Console.WriteLine($"Connection is cancelled by the user!");
}
catch (Exception e)
{
    Console.WriteLine($"[ERROR]: {e.Message}");
}


Console.WriteLine("Program finished.");
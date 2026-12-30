using Microsoft.AspNetCore.Http;
using SPTarkov.DI.Annotations;

namespace BetterFlea.Selling;

// How the game talks to the routes the client plugin (and other plugins) call: plain JSON both ways on SPT 4.1.
[Injectable(InjectionType.Singleton)]
public class ClientWire
{
    public async Task WriteJsonAsync(HttpContext context, string? json, CancellationToken cancellationToken)
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(json ?? "{}", cancellationToken);
    }

    public async Task<string> ReadBodyAsync(HttpContext context, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(context.Request.Body);
        return await reader.ReadToEndAsync(cancellationToken);
    }
}

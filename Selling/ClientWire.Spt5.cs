using System.IO.Compression;
using System.Text;
using Microsoft.AspNetCore.Http;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Utils;

namespace BetterFlea.Selling;

// How the game talks to the routes the client plugin (and other plugins) call. SPT 5.0's game client shuffles every
// request body and unshuffles every reply, except under /launcher, /singleplayer and /files. SPT does that for its
// own routes, but not for a mod's own IHttpListener. So these routes frame their replies the way SPT frames its own:
// zlib JSON behind a 4-byte length, padded, then shuffled. A request with "responsecompressed: 0" (curl, tests) gets
// plain JSON, as SPT's own routes do. Request bodies are read whether plain, zlib or shuffled.
[Injectable(InjectionType.Singleton)]
public class ClientWire(RequestEncryptionUtil encryption)
{
    public async Task WriteJsonAsync(HttpContext context, string? json, CancellationToken cancellationToken)
    {
        var text = Encoding.UTF8.GetBytes(json ?? "{}");
        context.Response.ContentType = "application/json";
        if (context.Request.Headers.TryGetValue("responsecompressed", out var compressed) && compressed == "0")
        {
            await context.Response.Body.WriteAsync(text, cancellationToken);
            return;
        }

        byte[] payload;
        using (var body = new MemoryStream())
        {
            using (var zlib = new ZLibStream(body, CompressionLevel.Optimal, leaveOpen: true))
            {
                zlib.Write(text);
            }

            payload = body.ToArray();
        }

        var frame = new byte[4 + payload.Length + encryption.NextPadding()];
        payload.CopyTo(frame, 4);
        encryption.ShuffleInPlace(frame, payload.Length);
        await context.Response.Body.WriteAsync(frame, cancellationToken);
    }

    public async Task<string> ReadBodyAsync(HttpContext context, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await context.Request.Body.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();

        if (!LooksLikeJson(bytes) && !IsZlib(bytes))
        {
            try
            {
                await using var unshuffled = await encryption.DeShuffleAsync(new MemoryStream(bytes), true, cancellationToken);
                using var copy = new MemoryStream();
                await unshuffled.CopyToAsync(copy, cancellationToken);
                bytes = copy.ToArray();
            }
            catch (InvalidOperationException)
            {
                // Not shuffled after all: read it as it came.
            }
        }

        if (IsZlib(bytes))
        {
            using var zlib = new ZLibStream(new MemoryStream(bytes), CompressionMode.Decompress);
            using var inflated = new MemoryStream();
            await zlib.CopyToAsync(inflated, cancellationToken);
            bytes = inflated.ToArray();
        }

        return Encoding.UTF8.GetString(bytes);
    }

    private static bool LooksLikeJson(byte[] bytes)
    {
        foreach (var b in bytes)
        {
            if (b is (byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n' or 0xEF or 0xBB or 0xBF)
            {
                continue;
            }

            return b is (byte)'[' or (byte)'{';
        }

        return false;
    }

    // The zlib header check the game client uses.
    private static bool IsZlib(byte[] bytes) =>
        bytes.Length >= 2 && (bytes[0] & 0x0F) == 8 && ((bytes[0] << 8) | bytes[1]) % 31 == 0;
}

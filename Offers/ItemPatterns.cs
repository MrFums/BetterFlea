using System.Text.Json;
using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Common;

namespace BetterFlea.Offers;

// What the live PvE flea does with each item (Research/tools/item_patterns.py): how listed it is, how often it is
// used, how much is left on a used one and how often several go up together. The generator rolls from these; items
// the captures didn't cover go by the settings. Off with listings.itemPatterns.
internal static class ItemPatterns
{
    internal sealed record Pattern
    {
        [JsonPropertyName("p")] public double? Popularity { get; init; }
        [JsonPropertyName("m")] public double? Several { get; init; }
        [JsonPropertyName("u")] public double? Used { get; init; }
        [JsonPropertyName("um")] public double? UsedSeveral { get; init; }
        [JsonPropertyName("l")] public double[]? Left { get; init; }
        // Searched for live and not one offer: hardly anyone sells it.
        [JsonPropertyName("z")] public int? NoneLive { get; init; }
        // A gun part: how often live players fit it against other parts of its kind (1 = average).
        [JsonPropertyName("w")] public double? PartWeight { get; init; }
    }

    private sealed record File
    {
        public Dictionary<string, Pattern> Items { get; init; } = new();
    }

    private static readonly Lazy<Dictionary<MongoId, Pattern>> All = new(Read);
    internal static Func<bool> Enabled { get; set; } = () => true;

    private static Dictionary<MongoId, Pattern> Read()
    {
        try
        {
            using var stream = typeof(ItemPatterns).Assembly.GetManifestResourceStream("BetterFlea.data.item-patterns.json");
            var file = stream is null ? null : JsonSerializer.Deserialize<File>(stream);
            return file?.Items.ToDictionary(entry => new MongoId(entry.Key), entry => entry.Value) ?? new();
        }
        catch (Exception)
        {
            return new();
        }
    }

    internal static Pattern? For(MongoId tpl) => Enabled() && All.Value.TryGetValue(tpl, out var pattern) ? pattern : null;

    // A share of full for a used one: anywhere along the live spread (p10 to p90), now and then past either end.
    internal static double RollLeft(double[] left)
    {
        var roll = Random.Shared.NextDouble();
        if (roll < 0.1)
        {
            return left[0] * (0.5 + Random.Shared.NextDouble() * 0.5);
        }

        // Past the top only as far as the spread itself reaches: an item nearly always sold empty stays near empty.
        if (roll >= 0.9)
        {
            var reach = Math.Max(0.05, left[^1] - left[0]);
            return Math.Min(0.999, left[^1] + Random.Shared.NextDouble() * reach);
        }

        var at = (roll - 0.1) / 0.8 * (left.Length - 1);
        var i = Math.Min(left.Length - 2, (int)at);
        return left[i] + (left[i + 1] - left[i]) * (at - i);
    }
}

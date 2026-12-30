using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Web;

namespace BetterFlea;

public record ModMetadata : IModMetadata, IModBlazorMetadata
{
    public string ModGuid { get; init; } = "com.fums.betterflea";
    public string Name { get; init; } = "BetterFlea";
    public string Author { get; init; } = "Fums";
    public List<string>? Contributors { get; init; }
#if SPT5
    public SemanticVersioning.Version Version { get; init; } = new("3.1.0");
    // the -0 lets SPT 5.0's pre-releases (5.0.0-BLEEDINGEDGEMODS) in too, plain ~5.0.0 would refuse them
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0-0");
#else
    public SemanticVersioning.Version Version { get; init; } = new("3.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
#endif
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/MrFums/BetterFlea";
#if SPT41
    public bool? IsBundleMod { get; init; } = false;
#endif
    public string License { get; init; } = "MIT";

    // Lists the settings page under Mod Pages in the launcher and on SPT's web page.
    public string? WWWRootUrl { get; init; }
    public string? HomePage { get; init; } = "/betterflea";
    public string? HomePageDescription { get; init; } = "Change the flea market settings.";
}

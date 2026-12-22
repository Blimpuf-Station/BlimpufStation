using Robust.Shared.Configuration;

namespace Content.Shared._Blimpuf.CCVar;

public sealed partial class BlimpufCCVars
{
    public static readonly CVarDef<bool> PostRoundExtensionEnabled =
        CVarDef.Create("vote.post_round_extension_enabled", false, CVar.SERVERONLY);

    /// <summary>Seconds after round end before the vote opens.</summary>
    public static readonly CVarDef<int> PostRoundExtensionDelay =
        CVarDef.Create("vote.post_round_extension_delay", 300, CVar.SERVERONLY);

    /// <summary>Seconds the vote stays open.</summary>
    public static readonly CVarDef<int> PostRoundExtensionDuration =
        CVarDef.Create("vote.post_round_extension_duration", 60, CVar.SERVERONLY);

    /// <summary>Seconds added to the original restart deadline if the vote passes.</summary>
    public static readonly CVarDef<int> PostRoundExtensionTime =
        CVarDef.Create("vote.post_round_extension_time", 300, CVar.SERVERONLY);
}

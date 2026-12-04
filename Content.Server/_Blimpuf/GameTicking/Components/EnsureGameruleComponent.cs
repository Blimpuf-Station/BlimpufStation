using Robust.Shared.Prototypes;

namespace Content.Server._Blimpuf.GameTicking;

/// <summary>
/// Ensures another gamerule is running, and starts it if it is not.
/// </summary>
[RegisterComponent, Access(typeof(EnsureGameruleSystem))]

public sealed partial class EnsureGameruleComponent : Component
{
    /// <summary>
    /// The rules to ensure is running.
    /// </summary>
    [DataField(required: true)]
    public List<EntProtoId> Rules = new();
}

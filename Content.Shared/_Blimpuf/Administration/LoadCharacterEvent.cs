using Robust.Shared.Serialization;

namespace Content.Shared._Blimpuf.Administration;

/// <summary>
/// Carries the character profile YAML selected by the admin.
/// </summary>
[Serializable, NetSerializable]
public sealed class LoadCharacterEvent(string yaml, bool control, Guid? requestId) : EntityEventArgs
{
    public string Yaml { get; } = yaml;
    public bool Control { get; } = control;
    public Guid? RequestId { get; } = requestId;
}

[Serializable, NetSerializable]
public sealed class LoadCharacterResultEvent(Guid requestId, bool success) : EntityEventArgs
{
    public Guid RequestId { get; } = requestId;
    public bool Success { get; } = success;
}

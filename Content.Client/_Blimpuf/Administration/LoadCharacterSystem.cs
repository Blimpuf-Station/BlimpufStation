using Content.Shared._Blimpuf.Administration;
using Robust.Shared.Console;
using Robust.Shared.Network;
using Robust.Shared.Utility;

namespace Content.Client._Blimpuf.Administration;

/// <summary>
/// Runs the requested local setup script after the server confirms the character load succeeded.
/// </summary>
public sealed class LoadCharacterSystem : EntitySystem
{
    [Dependency] private IClientNetManager _net = default!;

    private (Guid RequestId, IConsoleShell Shell, ResPath Script)? _pending;

    public override void Initialize()
    {
        SubscribeNetworkEvent<LoadCharacterResultEvent>(OnResult);
        _net.Disconnect += OnDisconnect;
    }

    public override void Shutdown()
    {
        _net.Disconnect -= OnDisconnect;
        _pending = null;
    }

    public void Load(IConsoleShell shell, string yaml, bool control, ResPath? script)
    {
        if (_pending != null)
        {
            shell.WriteError("Wait for the pending character load to finish.");
            return;
        }

        Guid? requestId = null;
        if (script is { } scriptPath)
        {
            requestId = Guid.NewGuid();
            _pending = (requestId.Value, shell, scriptPath);
        }

        try
        {
            RaiseNetworkEvent(new LoadCharacterEvent(yaml, control, requestId));
        }
        catch
        {
            _pending = null;
            throw;
        }
    }

    private void OnResult(LoadCharacterResultEvent args)
    {
        if (_pending is not { } pending || pending.RequestId != args.RequestId)
            return;

        _pending = null;
        if (args.Success)
            pending.Shell.ExecuteCommand(CommandParsing.EscapeCommand("exec", pending.Script.ToString()));
        else
            pending.Shell.WriteError("Setup script skipped because the character load did not complete.");
    }

    private void OnDisconnect(object? sender, NetDisconnectedArgs args)
    {
        _pending = null;
    }
}

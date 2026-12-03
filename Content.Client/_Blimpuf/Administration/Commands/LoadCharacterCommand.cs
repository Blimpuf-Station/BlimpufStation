using System.IO;
using System.Linq;
using Robust.Client.UserInterface;
using Robust.Shared.Console;
using Robust.Shared.ContentPack;
using Robust.Shared.Network;
using Robust.Shared.Utility;

namespace Content.Client._Blimpuf.Administration.Commands;

/// <summary>
/// Loads a character profile from the file picker or client user data.
/// </summary>
public sealed class LoadCharacterCommand : IConsoleCommand
{
    public string Command => "loadcharacter";
    public string Description => "Spawn a character from a profile YAML file at your current location.";
    public string Help => "loadcharacter [profile.yml] [--control] [--then script.txt]";

    public async void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        try
        {
            var index = 0;
            ResPath? path = null;
            if (args.Length > 0 && !args[0].StartsWith("--", StringComparison.Ordinal))
                path = new ResPath(args[index++]).ToRootedPath();

            var control = false;
            ResPath? script = null;
            for (; index < args.Length; index++)
            {
                switch (args[index])
                {
                    case "--control" when !control:
                        control = true;
                        break;
                    case "--then" when script == null && index + 1 < args.Length &&
                                       !string.IsNullOrWhiteSpace(args[index + 1]) &&
                                       !args[index + 1].StartsWith("--", StringComparison.Ordinal):
                        script = new ResPath(args[++index]).ToRootedPath();
                        break;
                    default:
                        shell.WriteError(Help);
                        return;
                }
            }

            if (path is { } profilePath && !profilePath.Extension.Equals("yml", StringComparison.OrdinalIgnoreCase))
            {
                shell.WriteError("Select a .yml character profile.");
                return;
            }

            var net = IoCManager.Resolve<IClientNetManager>();
            var channel = net.ServerChannel;
            if (channel == null)
            {
                shell.WriteError("You must be connected to a server to load a character.");
                return;
            }

            var userData = IoCManager.Resolve<IResourceManager>().UserData;
            if (script is { } scriptPath && (!userData.Exists(scriptPath) || userData.IsDir(scriptPath)))
            {
                shell.WriteError($"Setup script not found: {scriptPath}");
                return;
            }

            await using var file = path is { } userPath
                ? userData.OpenRead(userPath)
                : await IoCManager.Resolve<IFileDialogManager>().OpenFile(
                    new FileDialogFilters(new FileDialogFilters.Group("yml")), FileAccess.Read);
            if (file == null)
                return;

            using var reader = new StreamReader(file, leaveOpen: true);
            var yaml = await reader.ReadToEndAsync();
            if (net.ServerChannel != channel)
            {
                shell.WriteError("The server connection changed while reading the character file.");
                return;
            }

            IoCManager.Resolve<IEntityManager>().System<LoadCharacterSystem>().Load(shell, yaml, control, script);
        }
        catch (Exception ex)
        {
            shell.WriteError($"Could not load the character file: {ex.Message}");
        }
    }

    public CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        if (args.Length >= 2 && args[^2] == "--then")
        {
            var scriptPath = new ResPath(args[^1]).ToRootedPath();
            var scripts = CompletionHelper.UserFilePath(scriptPath.ToString(), IoCManager.Resolve<IResourceManager>().UserData);
            return CompletionResult.FromHintOptions(scripts, "Setup script");
        }

        if (args.Length != 1)
            return CompletionResult.Empty;

        var userData = IoCManager.Resolve<IResourceManager>().UserData;
        var prefix = args[0].Length == 0 ? args[0] : new ResPath(args[0]).ToRootedPath().ToString();
        var options = CompletionHelper.UserFilePath(prefix, userData)
            .Where(option => option.Flags.HasFlag(CompletionOptionFlags.PartialCompletion)
                || option.Value.EndsWith(".yml", StringComparison.OrdinalIgnoreCase));
        return CompletionResult.FromHintOptions(options, "Character profile (.yml)");
    }
}

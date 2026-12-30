using Robust.Shared.Configuration;

namespace Content.Shared._Blimpuf.CCVar;

[CVarDefs]
public sealed partial class BlimpufCCVars
{
    public static readonly CVarDef<string> DiscordBanWebhookName =
        CVarDef.Create("discord.ban_webhook_name", "Smile", CVar.SERVERONLY);

    public static readonly CVarDef<string> DiscordBanWebhookAvatarUrl =
        CVarDef.Create("discord.ban_webhook_avatar_url", "https://blimpuf.space/images/3/39/Smile-avatar-1024.png", CVar.SERVERONLY);

    public static readonly CVarDef<string> DiscordBanWebhookFooterIconUrl =
        CVarDef.Create("discord.ban_webhook_footer_icon_url", "https://blimpuf.space/favicon.png", CVar.SERVERONLY);

    public static readonly CVarDef<string> DiscordRolesApiUrl =
        CVarDef.Create("blimpuf.discord_roles.api_url", "", CVar.SERVERONLY | CVar.CONFIDENTIAL);

    public static readonly CVarDef<string> DiscordRolesApiToken =
        CVarDef.Create("blimpuf.discord_roles.api_token", "", CVar.SERVERONLY | CVar.CONFIDENTIAL);

    public static readonly CVarDef<int> DiscordRolesApiTimeout =
        CVarDef.Create("blimpuf.discord_roles.api_timeout", 5, CVar.SERVERONLY);

    public static readonly CVarDef<string> DiscordWhitelistRoles =
        CVarDef.Create("blimpuf.discord_roles.whitelist_roles", string.Empty, CVar.SERVERONLY);
}

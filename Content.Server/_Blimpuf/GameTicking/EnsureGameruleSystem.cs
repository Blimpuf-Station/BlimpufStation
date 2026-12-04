using Content.Server.GameTicking.Rules;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Blimpuf.GameTicking;

public sealed partial class EnsureGameruleSystem : GameRuleSystem<EnsureGameruleComponent>
{
    public override void Initialize()
    {
        base.Initialize();
    }

    protected override void Started(EntityUid uid, EnsureGameruleComponent component, GameRuleComponent gamerule, GameRuleStartedEvent args)
    {

        foreach (var rule in component.Rules)
        {
            if (!GameTicker.IsGameRuleActive(rule.Id))
            {
                GameTicker.StartGameRule(rule.Id);
            }
        }
    }
}

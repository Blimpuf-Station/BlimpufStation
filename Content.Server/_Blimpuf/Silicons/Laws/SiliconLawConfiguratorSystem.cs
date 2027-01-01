using System.Linq;
using Content.Server.Silicons.Laws;
using Content.Shared._Blimpuf.Silicons.Laws;
using Content.Shared._Blimpuf.Silicons.Laws.Components;
using Content.Shared._Starlight.Silicons.Borgs;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.IdentityManagement;
using Content.Shared.Popups;
using Content.Shared.Silicons.Laws;
using Content.Shared.Silicons.Laws.Components;
using Content.Shared.Wires;
using Robust.Shared.Prototypes;

namespace Content.Server._Blimpuf.Silicons.Laws;

public sealed class SiliconLawConfiguratorSystem : EntitySystem
{
    [Dependency] private SiliconLawSystem _siliconLaw = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private ItemSlotsSystem _itemSlots = default!;
    [Dependency] private IPrototypeManager _prototype = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SiliconLawConfiguratorComponent, LawConfiguratorDoAfterEvent>(OnDoAfter);
    }

    private void OnDoAfter(Entity<SiliconLawConfiguratorComponent> ent, ref LawConfiguratorDoAfterEvent args)
    {
        ent.Comp.ActiveDoAfter = null;
        ent.Comp.ActiveTarget = null;

        if (args.Cancelled || args.Handled || args.Args.Target is not { } target)
            return;

        if (_itemSlots.GetItemOrNull(ent, "circuit_holder") is not { } board ||
            !TryComp<SiliconLawProviderComponent>(board, out var provider))
            return;

        if (!TryComp<WiresPanelComponent>(target, out var panel) || !panel.Open)
            return;

        List<SiliconLaw> laws;

        if (!TryComp<StationAIShuntComponent>(target, out var shunt) || shunt.Return is null )
        {
            laws = BuildLaws(provider);
        }
        else
        {
            var lawset = provider.Lawset ?? _siliconLaw.GetLawset(provider.Laws);
            laws = [.. lawset.Laws];
        }

        _siliconLaw.SetLaws(laws, target, provider.LawUploadSound);
        _popup.PopupEntity(
            Loc.GetString("laws-configurator-success", ("user", Identity.Entity(args.User, EntityManager)),
                ("target", Identity.Entity(target, EntityManager))), target, PopupType.Medium);
        args.Handled = true;
    }

    private List<SiliconLaw> BuildLaws(SiliconLawProviderComponent provider)
    {
        // Handles combining the regular laws and the cyborg only laws
        var baseLawset = provider.Lawset ?? _siliconLaw.GetLawset(provider.Laws);
        var laws = baseLawset.Laws.Select(l => l.ShallowClone()).ToList();
        var proto = _prototype.Index(provider.Laws);
        foreach (var lawId in proto.CyborgOnlyLaws)
            laws.Add(_prototype.Index(lawId).ShallowClone());

        return laws.OrderBy(l => l.Order).ToList();
    }
}

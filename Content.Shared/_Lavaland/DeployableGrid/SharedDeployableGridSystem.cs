// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Erida.DeployableGrid;
using Content.Shared.DoAfter;
using Content.Shared.Interaction.Events;
using Content.Shared.Popups;

namespace Content.Shared._Lavaland.DeployableGrid;

public abstract partial class SharedDeployableGridSystem : EntitySystem // Erida: placement validation partial.
{
    [Dependency] private readonly SharedDoAfterSystem _doAfterSystem = default!;
    [Dependency] private readonly SharedMapSystem _mapSystem = default!;
    [Dependency] private readonly DeployableGridClearanceSystem _clearance = default!; // Erida edit
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<DeployableGridComponent, UseInHandEvent>(OnAfterInteract);
    }

    private void OnAfterInteract(EntityUid uid, DeployableGridComponent component, UseInHandEvent args)
    {
        if (args.Handled)
            return;

        if (!CheckCanDeploy((uid, component), args.User, predicted: true)) // Erida: report the obstruction to the user.
        {
            args.Handled = true;
            return;
        }

        // Erida: allocate the do-after only after placement validation succeeds.
        var doAfterEventArgs = new DoAfterArgs(EntityManager, args.User, component.DeployTime, new DeployableGridDoAfterEvent(), uid, used: uid)
        {
            BreakOnMove = true,
            NeedHand = true,
        };

        _doAfterSystem.TryStartDoAfter(doAfterEventArgs);
        args.Handled = true;
    }

    // Erida: placement validation is implemented in _Erida/DeployableGrid.
}

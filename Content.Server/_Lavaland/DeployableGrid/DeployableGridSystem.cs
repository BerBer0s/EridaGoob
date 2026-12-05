// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Server.Fluids.EntitySystems;
using Content.Server.GridPreloader;
using Content.Shared._Lavaland.DeployableGrid;
using Robust.Server.GameObjects;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Prototypes;

namespace Content.Server._Lavaland.DeployableGrid;

public sealed partial class DeployableGridSystem : SharedDeployableGridSystem // Erida: vegetation clearance partial.
{
    [Dependency] private readonly GridPreloaderSystem _preloader = default!;
    [Dependency] private readonly MapLoaderSystem _mapLoader = default!;
    [Dependency] private readonly MapSystem _mapSystem = default!;
    [Dependency] private readonly SmokeSystem _smoke = default!;
    [Dependency] private readonly TransformSystem _transform = default!;
    [Dependency] private readonly IPrototypeManager _protoMan = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DeployableGridComponent, DeployableGridDoAfterEvent>(OnDoAfter);
    }

    private void OnDoAfter(Entity<DeployableGridComponent> ent, ref DeployableGridDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled)
            return;

        args.Handled = TryDeployShelterCapsule(ent, args.User); // Erida: report failures after the do-after as well.

        if (args.Handled)
            QueueDel(ent);
    }

    public bool TryDeployShelterCapsule(Entity<DeployableGridComponent> ent, EntityUid? user = null) // Erida edit
    {
        return TryDeployShelter(ent, user); // Erida: keep deployment and cleanup in _Erida.
    }
}

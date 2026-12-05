// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Lavaland.DeployableGrid;
using Content.Shared.Chemistry.Components;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;

namespace Content.Server._Lavaland.DeployableGrid;

public sealed partial class DeployableGridSystem
{
    private bool TryDeployShelter(Entity<DeployableGridComponent> capsule, EntityUid? user)
    {
        if (TerminatingOrDeleted(capsule))
            return false;

        var xform = Transform(capsule);
        if (!CheckCanDeploy(capsule, user) || xform.MapUid is not { } mapUid)
            return false;

        var position = GetDeploymentCoordinates(capsule, xform);
        var coords = new EntityCoordinates(mapUid, position.Position);
        var worldPos = _transform.GetMapCoordinates(capsule, xform);
        // Loading or moving a grid can change the spatial lookup. Collect first, delete only after success.
        var clearables = GetShelterClearables(capsule);

        var deployed = _preloader.TryGetPreloadedGrid(capsule.Comp.PreloadedGrid, out var preloaded) &&
            TryPositionShelter(preloaded.Value, coords);
        if (!deployed)
            deployed = TryLoadShelter(capsule, coords);

        if (!deployed)
        {
            ShowDeploymentFailure(Loc.GetString("erida-shelter-capsule-fail-load"), capsule, user);
            return false;
        }

        ClearShelterDecor(clearables);

        var smoke = Spawn("Smoke", worldPos);
        var spreadAmount = (int) Math.Round(capsule.Comp.BoxSize.Length() * 2);
        _smoke.StartSmoke(smoke, new Solution(), capsule.Comp.DeployTime + 2f, spreadAmount);
        return true;
    }

    private bool TryLoadShelter(Entity<DeployableGridComponent> capsule, EntityCoordinates coords)
    {
        var prototype = _protoMan.Index(capsule.Comp.PreloadedGrid);
        _mapSystem.CreateMap(out var temporaryMapId);
        try
        {
            if (!_mapLoader.TryLoadGrid(temporaryMapId, prototype.Path, out var shelter))
            {
                Log.Error($"Failed to load shelter {capsule.Comp.PreloadedGrid} from {prototype.Path} for {ToPrettyString(capsule)}.");
                return false;
            }

            return TryPositionShelter(shelter.Value.Owner, coords);
        }
        finally
        {
            // A successfully placed grid has already left this map. Failed or partial loads are cleaned up here.
            _mapSystem.DeleteMap(temporaryMapId);
        }
    }

    private bool TryPositionShelter(Entity<TransformComponent?> shelter, EntityCoordinates coords)
    {
        if (TerminatingOrDeleted(shelter) || !HasComp<MapGridComponent>(shelter) ||
            !Resolve(shelter, ref shelter.Comp, logMissing: false))
            return false;

        _transform.SetCoordinates(shelter, shelter.Comp, coords, Angle.Zero);
        return true;
    }
}

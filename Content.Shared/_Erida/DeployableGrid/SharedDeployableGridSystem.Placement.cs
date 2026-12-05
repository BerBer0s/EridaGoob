// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.IdentityManagement;
using Content.Shared.Physics;
using Content.Shared.Popups;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Collision.Shapes;

namespace Content.Shared._Lavaland.DeployableGrid;

public abstract partial class SharedDeployableGridSystem
{
    protected bool CheckCanDeploy(Entity<DeployableGridComponent> ent, EntityUid? user = null, bool predicted = false)
    {
        var xform = Transform(ent);

        // Works only on planets!
        if (xform.GridUid == null || xform.MapUid == null || xform.GridUid != xform.MapUid ||
            !TryComp<MapGridComponent>(xform.GridUid.Value, out var grid))
        {
            ShowDeploymentFailure(Loc.GetString("shelter-capsule-fail-no-planet"), ent, user, predicted);
            return false;
        }

        // Use the rounded origin used by the server, rather than rounding the capsule's centre separately.
        var bounds = GetDeploymentBounds(ent, xform);
        var center = bounds.Center;
        var radius = ent.Comp.GridClearance ?? ent.Comp.BoxSize.Length();
        var hasNearbyGrid = false;
        _mapSystem.FindGridsIntersecting(xform.MapUid.Value,
            new PhysShapeCircle(radius, center),
            Robust.Shared.Physics.Transform.Empty,
            ref hasNearbyGrid,
            static (EntityUid gridUid, MapGridComponent gridComp, ref bool found) =>
            {
                found = true;
                return false;
            },
            approx: false,
            includeMap: false);

        if (hasNearbyGrid)
        {
            ShowDeploymentFailure(Loc.GetString("erida-shelter-capsule-fail-near-grid", ("radius", radius)),
                ent, user, predicted);
            return false;
        }

        foreach (var obstacle in _mapSystem.GetAnchoredEntities(xform.GridUid.Value, grid, bounds))
        {
            // Plants, cables and non-blocking decoration must not reserve the entire tile.
            if (!TryComp<FixturesComponent>(obstacle, out var fixtures))
                continue;

            foreach (var fixture in fixtures.Fixtures.Values)
            {
                if (!fixture.Hard || (fixture.CollisionLayer & (int) CollisionGroup.MobMask) == 0)
                    continue;

                ShowDeploymentFailure(Loc.GetString("erida-shelter-capsule-fail-blocked",
                    ("blocker", Identity.Entity(obstacle, EntityManager))), obstacle, user, predicted);
                return false;
            }
        }

        return true;
    }

    protected MapCoordinates GetDeploymentCoordinates(Entity<DeployableGridComponent> ent, TransformComponent xform)
    {
        var coords = _transform.GetMapCoordinates(ent, xform);
        return new MapCoordinates((coords.Position + ent.Comp.Offset).Rounded(), coords.MapId);
    }

    protected Box2 GetDeploymentBounds(Entity<DeployableGridComponent> ent, TransformComponent xform)
    {
        var origin = GetDeploymentCoordinates(ent, xform);
        return Box2.CenteredAround(origin.Position + ent.Comp.BoxSize / 2f, ent.Comp.BoxSize);
    }

    protected void ShowDeploymentFailure(string message, EntityUid target, EntityUid? user, bool predicted = false)
    {
        if (predicted)
            _popup.PopupPredicted(message, null, target, user, PopupType.SmallCaution);
        else if (user is { } recipient)
            _popup.PopupEntity(message, target, recipient, PopupType.SmallCaution);
        else
            _popup.PopupEntity(message, target, PopupType.SmallCaution);
    }
}

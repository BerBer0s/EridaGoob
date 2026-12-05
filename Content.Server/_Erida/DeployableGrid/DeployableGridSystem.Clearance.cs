// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Erida.DeployableGrid;
using Content.Shared._Lavaland.DeployableGrid;
using Robust.Shared.Map.Components;

namespace Content.Server._Lavaland.DeployableGrid;

public sealed partial class DeployableGridSystem
{
    private HashSet<EntityUid> GetShelterClearables(Entity<DeployableGridComponent> capsule)
    {
        var clearables = new HashSet<EntityUid>();
        var xform = Transform(capsule);
        if (xform.GridUid is not { } gridUid || !TryComp<MapGridComponent>(gridUid, out var grid))
            return clearables;

        var bounds = GetDeploymentBounds(capsule, xform);
        foreach (var entity in _mapSystem.GetAnchoredEntities(gridUid, grid, bounds))
        {
            if (HasComp<DeployableGridClearableComponent>(entity))
                clearables.Add(entity);
        }

        return clearables;
    }

    private void ClearShelterDecor(IReadOnlyCollection<EntityUid> clearables)
    {
        foreach (var entity in clearables)
        {
            if (!TerminatingOrDeleted(entity))
                QueueDel(entity);
        }
    }
}

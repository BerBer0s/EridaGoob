// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Erida.DeployableGrid;
using Content.Shared._Lavaland.DeployableGrid;
using Robust.Shared.Map.Components;

namespace Content.Server._Lavaland.DeployableGrid;

public sealed partial class DeployableGridSystem
{
    private HashSet<EntityUid> GetShelterPlants(Entity<DeployableGridComponent> capsule)
    {
        var plants = new HashSet<EntityUid>();
        var xform = Transform(capsule);
        if (xform.GridUid is not { } gridUid || !TryComp<MapGridComponent>(gridUid, out var grid))
            return plants;

        var bounds = GetDeploymentBounds(capsule, xform);
        foreach (var plant in _mapSystem.GetAnchoredEntities(gridUid, grid, bounds))
        {
            if (HasComp<ShelterClearableComponent>(plant))
                plants.Add(plant);
        }

        return plants;
    }

    private void ClearShelterPlants(IReadOnlyCollection<EntityUid> plants)
    {
        foreach (var plant in plants)
        {
            if (!TerminatingOrDeleted(plant))
                QueueDel(plant);
        }
    }
}

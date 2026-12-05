// SPDX-FileCopyrightText: 2026 Lytheriia
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Numerics;
using Content.Shared._Lavaland.DeployableGrid;
using Robust.Shared.Map.Components;

namespace Content.Shared._Erida.DeployableGrid;

/// <summary>
/// Lets deployable grids ignore marked decor and removes it under the deployed grid.
/// </summary>
public sealed class DeployableGridClearanceSystem : EntitySystem
{
    [Dependency] private readonly SharedMapSystem _map = default!;

    /// <summary>
    /// Area the grid will occupy when deployed from the given world position.
    /// </summary>
    public Box2 GetDeployBox(DeployableGridComponent comp, Vector2 worldPos)
    {
        var origin = (worldPos + comp.Offset).Rounded();
        return new Box2(origin, origin + comp.BoxSize);
    }

    /// <summary>
    /// First anchored entity that blocks placement, or null if the area is clear.
    /// </summary>
    public EntityUid? GetBlocker(Entity<MapGridComponent> planet, Box2 box)
    {
        foreach (var uid in _map.GetAnchoredEntities(planet, planet.Comp, box))
        {
            if (!HasComp<DeployableGridClearableComponent>(uid))
                return uid;
        }

        return null;
    }

    /// <summary>
    /// Captures clearable decor before grid placement changes the spatial lookup.
    /// </summary>
    public HashSet<EntityUid> GetClearableDecor(EntityUid planet, Box2 box)
    {
        var decor = new HashSet<EntityUid>();
        if (!TryComp<MapGridComponent>(planet, out var grid))
            return decor;

        foreach (var uid in _map.GetAnchoredEntities(planet, grid, box))
        {
            if (HasComp<DeployableGridClearableComponent>(uid))
                decor.Add(uid);
        }

        return decor;
    }

    /// <summary>
    /// Removes previously captured decor after successful placement.
    /// </summary>
    public void ClearDecor(IReadOnlyCollection<EntityUid> decor)
    {
        foreach (var uid in decor)
        {
            if (!TerminatingOrDeleted(uid))
                QueueDel(uid);
        }
    }
}

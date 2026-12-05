// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared._Lavaland.DeployableGrid;

public sealed partial class DeployableGridComponent
{
    /// <summary>
    /// Minimum distance in metres from the deployed footprint's centre to other grids.
    /// Uses the footprint diagonal when unset.
    /// </summary>
    [DataField]
    public float? GridClearance;
}

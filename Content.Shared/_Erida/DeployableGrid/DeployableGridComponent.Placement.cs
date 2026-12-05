// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Shared._Lavaland.DeployableGrid;

public sealed partial class DeployableGridComponent
{
    /// <summary>
    /// Distance from other grids required to deploy. Defaults to the original size-based clearance.
    /// </summary>
    [DataField]
    public float? GridClearance;
}

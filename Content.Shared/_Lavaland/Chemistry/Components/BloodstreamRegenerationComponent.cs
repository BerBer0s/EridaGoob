using Content.Shared._Lavaland.Chemistry.Systems;
using Content.Shared.Chemistry.Components;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Lavaland.Chemistry.Components;

[RegisterComponent, AutoGenerateComponentPause, NetworkedComponent]
[AutoGenerateComponentState(fieldDeltas: true)] // Erida: regeneration normally changes only the deadline.
[Access(typeof(BloodstreamRegenerationSystem))]
public sealed partial class BloodstreamRegenerationComponent : Component
{
    // Erida: equipment grants this component dynamically, so clients need its configuration in the state.
    [DataField(required: true), AutoNetworkedField]
    public Solution Generated = new();

    [DataField, AutoNetworkedField] // Erida edit
    public TimeSpan Duration = TimeSpan.FromSeconds(1);

    [DataField("nextChargeTime", customTypeSerializer: typeof(TimeOffsetSerializer))]
    [AutoPausedField, AutoNetworkedField]
    public TimeSpan NextRegenTime;
}

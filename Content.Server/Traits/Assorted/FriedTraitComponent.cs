using System.Numerics;
using Content.Server.Traits.Assorted;
using Content.Shared.Kitchen.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype;

namespace Content.Server.Traits.Assorted;

/// <summary>
/// This is used for the fried trait.
/// </summary>
[RegisterComponent, Access(typeof(FriedTraitSystem))]
public sealed partial class FriedTraitComponent : Component
{
    // Which crispiness type to use for visualization
    [DataField(customTypeSerializer: typeof(PrototypeIdSerializer<CrispinessLevelSetPrototype>))]
    public string CrispinessLevelSet = "Crispy";
}

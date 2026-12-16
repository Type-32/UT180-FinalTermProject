using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableSpecifications;

namespace FinalTermProject.Content.Scripts.Items;

public sealed record PickupSpec(PickupKind Kind, int Amount = 1) : INeoSpec
{
    public void Apply(NeoObject target) => target.AddComponent(new PickupComponent { Kind = Kind, Amount = Amount });
}

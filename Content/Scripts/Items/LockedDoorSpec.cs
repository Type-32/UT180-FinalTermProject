using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableSpecifications;

namespace FinalTermProject.Content.Scripts.Items;

public sealed record LockedDoorSpec : INeoSpec
{
    public void Apply(NeoObject target) => target.AddComponent(new LockedDoorComponent());
}

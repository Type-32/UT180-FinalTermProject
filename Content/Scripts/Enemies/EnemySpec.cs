using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableSpecifications;

namespace FinalTermProject.Content.Scripts.Enemies;

// put on an enemy prefab
public sealed record EnemySpec(EnemyKind Kind) : INeoSpec
{
    public void Apply(NeoObject target) => target.AddComponent(new EnemyComponent(Kind));
}

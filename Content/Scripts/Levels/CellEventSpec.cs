using System.Collections.Generic;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableSpecifications;

namespace FinalTermProject.Content.Scripts.Levels;

public sealed record CellEventSpec(List<INeoAction> OnEnter = null) : INeoSpec
{
    public void Apply(NeoObject target) => target.AddComponent(new CellEventComponent { OnEnter = OnEnter ?? new() });
}

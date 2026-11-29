using System.Collections.Generic;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableActions;

namespace FinalTermProject.Content.Scripts.Levels;

public class CellEventComponent : NeoComponent
{
    public List<INeoAction> OnEnter { get; set; } = new();
}

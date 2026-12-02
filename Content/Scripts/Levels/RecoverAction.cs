using FinalTermProject.Content.Scripts.GameManagers;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableActions.Context;

namespace FinalTermProject.Content.Scripts.Levels;

// if ammount is default null then recover all energy
public sealed record RecoverAction(int? Amount = null) : INeoAction
{
    public void Invoke(NeoActionContext ctx) => RunGameMan.Singleton.RecoverEnergy(Amount);
}

using FinalTermProject.Content.Scripts.GameManagers;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableActions.Context;

namespace FinalTermProject.Content.Scripts.Levels;

// the exit.
public sealed record NextFloorAction(int? Floor = null) : INeoAction
{
    public void Invoke(NeoActionContext ctx)
    {
        FinalProject game = FinalProject.Singleton;
        AudioGameMan.Singleton.Play("next_floor", pitchJitter: 0f);
        if (Floor is { } floor) game.EnterFloor(floor);
        else game.AdvanceFloor();
    }
}

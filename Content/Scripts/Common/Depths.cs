namespace FinalTermProject.Content.Scripts.Common;

// higher = drawn earlier = further back.
//
// the values are intentionally tiny because I completely forgot about the camera clipping small-scale stuff.
// in 0.4.5 the camera's view matrix builds with the give zoom param, which is scaled with Z as well, therefore the sprite's depth is multiplied by camera zoom and that causes everything whose `depth * zoom` values > 1 falls off the clip plane and gets unrendered.
// MaxZoom is 4 so each depth needs to be manually set to stay at <=0.25. I completely forgot about camera clipping small scale stuff and now it's shooting myself in the foot
public static class Depths
{
    public const float MaxZoom = 4f;

    public const float Floor = 0.20f;
    public const float FloorOverlay = 0.18f;
    public const float Decor = 0.16f;
    public const float Wall = 0.12f;
    public const float Item = 0.08f;
    public const float Actor = 0.04f;
    public const float Effect = 0f;
}

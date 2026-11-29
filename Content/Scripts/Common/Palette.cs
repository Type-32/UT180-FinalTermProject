using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Common;

// catppuccin frappe, the flavor the sprites are drawn in. every color in code/ui comes from here so nothing drifts off-palette
public static class Palette
{
    public static readonly Color Rosewater = new(0xf2, 0xd5, 0xcf);
    public static readonly Color Flamingo = new(0xee, 0xbe, 0xbe);
    public static readonly Color Pink = new(0xf4, 0xb8, 0xe4);
    public static readonly Color Mauve = new(0xca, 0x9e, 0xe6);
    public static readonly Color Red = new(0xe7, 0x82, 0x84);
    public static readonly Color Maroon = new(0xea, 0x99, 0x9c);
    public static readonly Color Peach = new(0xef, 0x9f, 0x76);
    public static readonly Color Yellow = new(0xe5, 0xc8, 0x90);
    public static readonly Color Green = new(0xa6, 0xd1, 0x89);
    public static readonly Color Teal = new(0x81, 0xc8, 0xbe);
    public static readonly Color Sky = new(0x99, 0xd1, 0xdb);
    public static readonly Color Sapphire = new(0x85, 0xc1, 0xdc);
    public static readonly Color Blue = new(0x8c, 0xaa, 0xee);
    public static readonly Color Lavender = new(0xba, 0xbb, 0xf1);

    public static readonly Color Text = new(0xc6, 0xd0, 0xf5);
    public static readonly Color Subtext1 = new(0xb5, 0xbf, 0xe2);
    public static readonly Color Subtext0 = new(0xa5, 0xad, 0xce);
    public static readonly Color Overlay2 = new(0x94, 0x9c, 0xbb);
    public static readonly Color Overlay1 = new(0x83, 0x8b, 0xa7);
    public static readonly Color Overlay0 = new(0x73, 0x79, 0x94);
    public static readonly Color Surface2 = new(0x62, 0x68, 0x80);
    public static readonly Color Surface1 = new(0x51, 0x57, 0x6d);
    public static readonly Color Surface0 = new(0x41, 0x45, 0x59);
    public static readonly Color Base = new(0x30, 0x34, 0x46);
    public static readonly Color Mantle = new(0x29, 0x2c, 0x3c);
    public static readonly Color Crust = new(0x23, 0x26, 0x34);
}

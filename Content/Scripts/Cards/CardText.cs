using System;
using System.Collections.Generic;
using System.Reflection;
using FinalTermProject.Content.Scripts.Common;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Cards;

// now I know why minecraft needs text components classes.
public static class CardText
{
    // one list of segments per line
    public static List<List<CardTextSegment>> Parse(string text)
    {
        List<List<CardTextSegment>> lines = new();
        foreach (string line in (text ?? "").Split('\n'))
        {
            if (line.Trim().Length > 0) 
                lines.Add(ParseLine(line.Trim()));
        }
        return lines;
    }

    private static List<CardTextSegment> ParseLine(string line)
    {
        List<CardTextSegment> segments = new();
        int i = 0;
        while (i < line.Length)
        {
            int open = line.IndexOf('{', i);
            if (open < 0)
            {
                segments.Add(new CardTextSegment(line[i..], null));
                break;
            }

            if (open > i) 
                segments.Add(new CardTextSegment(line[i..open], null));

            int bar = line.IndexOf('|', open);
            int close = line.IndexOf('}', open);
            
            if (bar < 0 || close < 0 || bar > close)
                throw new FormatException($"'{line}': a '{{' needs to look like {{colour|text}}");

            string colour = line[(open + 1)..bar];
            segments.Add(new CardTextSegment(line[(bar + 1)..close], ColourOf(colour)));
            i = close + 1;
        }
        return segments;
    }

    private static Color ColourOf(string name)
    {
        FieldInfo field = typeof(Palette).GetField(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        if (field?.GetValue(null) is Color color) 
            return color;
        
        throw new FormatException($"'{name}' isn't a Palette colour");
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Random = UnityEngine.Random;

namespace TheVestige.Scripts.Ending;

public static class ColorExtensions
{
    public static Color Normalize(this Color color)
    {
        float max = Max(color.r, color.g, color.b);
        float exposure = Log(max / 0.75f, 2f);
        
        color.r /= Pow(2f, exposure);
        color.g /= Pow(2f, exposure);
        color.b /= Pow(2f, exposure);

        return color;
    }
}

[CreateAssetMenu(fileName = "Color Palette", menuName = "The Vestige/Color Palette")]
public class ColorPalette : ScriptableObject
{
    [ColorUsage(true, true)] public List<Color> palette = new();
    public Color Rand => palette[Random.Range(0, palette.Count)];
}
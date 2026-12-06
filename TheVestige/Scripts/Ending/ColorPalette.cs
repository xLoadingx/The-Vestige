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
        float scale = 0.75f / max;

        return new Color(
            color.r * scale,
            color.g * scale,
            color.b * scale,
            color.a
        );
    }
}

[CreateAssetMenu(fileName = "Color Palette", menuName = "The Vestige/Color Palette")]
public class ColorPalette : ScriptableObject
{
    [ColorUsage(true, true)] public List<Color> palette = new();
    public Color Rand => palette[Random.Range(0, palette.Count)];
}
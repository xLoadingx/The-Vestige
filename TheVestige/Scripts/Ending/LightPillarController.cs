using System;
using UnityEngine;

namespace TheVestige.Scripts.Ending;

// --------------------------------------------
// Y'know, I somewhat dislike making components
// like this, because it feels a little wasteful
// that you can't just set individual colors in
// the editor without making duplicate materials
// ---------------------------------------------

public class LightPillarController : MonoBehaviour
{
    // These little color palettes need probabilities or something
    // because there aint no way I got orange 8 times in a row.
    [SerializeField] private ColorPalette _colorPalette;
    [SerializeField] private bool _useRandomColor = true;
    [SerializeField, ColorUsage(true, true)] private Color _color = Color.white;

    [SerializeField] private Renderer _fogRenderer;

    private MaterialPropertyBlock _block;
    private LineRenderer _lineRenderer;
    private static readonly int COLOR_ID = Shader.PropertyToID("_Color");

    [SerializeField] private Light[] _lights;

    [ContextMenu("DEBUG: Init")]
    public void Awake()
    {
        _block = new();
        _lineRenderer = GetComponentInChildren<LineRenderer>();
    }

    [ContextMenu("DEBUG: Randomize")]
    public void SetColor()
    {
        if (_colorPalette.palette.Count == 0)
            return;
        
        _lineRenderer.GetPropertyBlock(_block);
        
        var color = _useRandomColor ? _colorPalette.Rand : _color;
        _block.SetColor(COLOR_ID, color);
        
        _lineRenderer.SetPropertyBlock(_block);

        _fogRenderer.GetPropertyBlock(_block);

        if (_lights != null)
        {
            foreach (var light in _lights)
                light.color = color.Normalize();
        }
        
        _block.SetColor(COLOR_ID, color.Normalize());
        _fogRenderer.SetPropertyBlock(_block);
    }

    public void Start()
    {
        SetColor();
        
    }
}
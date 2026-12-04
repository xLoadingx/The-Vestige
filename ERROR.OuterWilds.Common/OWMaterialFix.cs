using System.Linq;
using UnityEngine;

namespace TheVestige.Scripts;

// Honestly this should probably be put into like, base OWML tbh
// I've seen this feature in so many mods that don't like to use
// New Horizons for loading bundles and stuff.
public static class OWMaterialFix
{
    public static void FixMaterials(this GameObject root)
    {
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            foreach (var material in renderer.sharedMaterials)
            {
                if (material == null || material.shader == null) continue;
                
                var runtimeShader = Shader.Find(material.shader.name);
                if (runtimeShader == null) continue;
            
                if (material.shader != runtimeShader)
                    material.shader = runtimeShader;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using ERROR.OuterWilds.Common.Modules;
using OWML.Common;
using UnityEngine;

namespace ERROR.OuterWilds.Common;

// MaterialBinding and MaterialBindings come from
// CustomBundleManager in the editor scene, and are
// added to the prefabs during the bundling process.

// These are meant to reduce bundle size (at least in textures)
// by detecting if any base game materials are used within the assetbundles
// and if so, simply storing their reference rather than the material (which
// causes unnecessary dependency ground and bundle size)

[Serializable]
public class MaterialBinding
{
    public Renderer renderer;
    public int materialIdx;
    public string materialName;
}

public class MaterialBindings : MonoBehaviour
{
    // Same issue as SurfaceMaterialRegister
    // Would be a custom struct but Unity doesn't
    // Serialize nested classes/structs TwT
    public Renderer[] renderers = [];
    public int[] materialIdxs = [];
    public string[] materialNames = [];

    public void RestoreMaterials(IModBehaviour Mod, IReadOnlyDictionary<string, Material> materials)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (!materials.TryGetValue(materialNames[i], out var material))
            {
                Log.Error(Mod, $"Missing material: {materialNames[i]}"); // Should only be if loaded in the wrong scene
                Log.Error(Mod, "Are you sure you loaded the bundle in the right scene?");
                continue;
            }

            var slots = renderers[i].sharedMaterials;
            slots[materialIdxs[i]] = material;
            renderers[i].sharedMaterials = slots;
        }
    }
}

public static class OWMaterialFix
{
    private static Dictionary<string, Material> _cachedMaterials;

    public static void RecacheLoadedMaterials()
    {
        _cachedMaterials = new();

        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
            _cachedMaterials.TryAdd(material.name, material);
    }

    // Called on bundle load modification stream
    // Changes stored prefab assets to contain base game materials
    public static void RestoreMaterialsFrom(IModBehaviour Mod, AssetBundle bundle)
    {
        if (_cachedMaterials == null)
            RecacheLoadedMaterials();
        
        foreach (var prefab in bundle.LoadAllAssets<GameObject>())
        {
            foreach (var bindings in prefab.GetComponentsInChildren<MaterialBindings>(true))
                bindings.RestoreMaterials(Mod, _cachedMaterials);
        }
    }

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
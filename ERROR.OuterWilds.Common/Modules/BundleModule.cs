using System.Collections.Generic;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

public class BundleModule : Module
{
    public Dictionary<string, AssetBundle> loadedBundles = new();

    public override void Initialize()
    {
        // If the initialization order is messed up,
        // we can just call it here too, since its not
        // too inefficient of a process.
        LoadManager.OnCompleteSceneLoad += (_, _) =>
        {
            // Necessary for recaching on solar system load.
            OWMaterialFix.RecacheLoadedMaterials();
            
            foreach (var bundle in loadedBundles.Values)
                OWMaterialFix.RestoreMaterialsFrom(Mod, bundle);
        };
    }
    
    public AssetBundle Load(string path)
    {
        path = $"Resources/{path}";
        
        if (loadedBundles.TryGetValue(path, out var bundle))
            return bundle;
        
        bundle = Mod.ModHelper.Assets.LoadBundle(path);

        if (bundle == null)
            return null;
        
        Log.Info(Mod, $"Loaded bundle | {path}");

        loadedBundles.Add(path, bundle);
        
        // Modification streams

        OWMaterialFix.RestoreMaterialsFrom(Mod, bundle);
        GetModule<LocalizationModule>()?.RegisterLocalizationFrom(bundle);
        
        // --------------------
        
        return bundle;
    }
}
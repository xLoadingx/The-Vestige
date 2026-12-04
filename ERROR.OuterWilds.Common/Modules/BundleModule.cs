using System.Collections.Generic;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

public class BundleModule : Module
{
    public Dictionary<string, AssetBundle> loadedBundles = new();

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
        
        GetModule<LocalizationModule>()?.RegisterLocalizationFrom(bundle);
        
        // --------------------
        
        return bundle;
    }
}
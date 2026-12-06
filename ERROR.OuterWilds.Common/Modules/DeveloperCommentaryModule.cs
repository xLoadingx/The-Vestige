using System.Collections.Generic;
using ERROR.OuterWilds.Common.Components;
using OWML.Common;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

public static class DeveloperCommentaryExtensions
{
    public static DeveloperCommentaryCrystal[] RegisterAllCommentary(this GameObject root, DeveloperCommentaryModule module)
    {
        var entries = root.GetComponentsInChildren<DeveloperCommentaryCrystal>(true);
        
        foreach (var entry in entries)
            entry.Initialize(module);
        
        return entries;
    }
}

public class DeveloperCommentaryModule : Module
{
    public HashSet<DeveloperCommentaryCrystal> CommentaryEntries = [];

    public string FrequencyName => $"{Mod.ModHelper.Manifest.Name}: Developer Commentary";
    public SignalFrequency DeveloperFrequency;
    
    private void UpdateCommentary(bool commentaryEnabled)
    {
        foreach (var entry in CommentaryEntries)
            entry.transform.GetChild(0).gameObject.SetActive(commentaryEnabled);

        if (commentaryEnabled)
        {
            PlayerData.LearnFrequency(DeveloperFrequency);
        }
        else
        {
            PlayerData.ForgetFrequency(DeveloperFrequency);
            
            Mod.ModHelper.Events.Unity.RunWhen(() => Locator.GetPlayerBody() != null, () =>
            {
                var scopey = Locator.GetPlayerBody().GetComponentInChildren<Signalscope>(true);
            
                if (scopey.GetFrequencyFilter() == DeveloperFrequency)
                    scopey.SelectFrequency(SignalFrequency.Traveler);
            });
        }
    }

    public override void OnOtherSceneLoaded(OWScene oldScene, OWScene newScene) => OnConfigChanged();
    public override void OnStarSystemLoaded(string systemName) => OnConfigChanged();

    public void OnConfigChanged(IModConfig config = null)
    {
        if (DeveloperFrequency == 0)
            return;
        
        var commentaryEnabled = (config ?? Mod.ModHelper.Config).GetSettingsValue<bool>("DeveloperCommentary");
        UpdateCommentary(commentaryEnabled);
    }
}
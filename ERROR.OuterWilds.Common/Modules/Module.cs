using OWML.ModHelper;
using TheVestige;
using UnityEngine;

namespace ERROR.OuterWilds.Common.Modules;

public class Module : MonoBehaviour
{
    public ModBehaviour Mod { get; private set; }
    public INewHorizons NewHorizons { get; private set; }

    protected T GetModule<T>() where T : Module
    {
        return Mod.GetComponent<T>();
    }
    
    public static T Add<T>(ModBehaviour mod) where T : Module
    {
        var component = mod.gameObject.AddComponent<T>();
        component.Mod = mod;
        component.RegisterEvents();
        return component;
    }

    private void RegisterEvents()
    {
        NewHorizons = Mod.ModHelper.Interaction.TryGetModApi<INewHorizons>("xen.NewHorizons");

        if (NewHorizons == null)
        {
            Log.Error(Mod, "New Horizons not installed.", false);
            return;
        }
        
        NewHorizons.GetAllTitleScreensLoadedEvent().AddListener(OnTitleScreenLoaded);
        NewHorizons.GetStarSystemLoadedEvent().AddListener(OnStarSystemLoaded);
        LoadManager.OnCompleteSceneLoad += OnOtherSceneLoaded;
    }
    
    public virtual void Initialize() { }
    
    public virtual void OnTitleScreenLoaded() { }
    public virtual void OnStarSystemLoaded(string systemName) { }
    public virtual void OnOtherSceneLoaded(OWScene oldScene, OWScene newScene) { }
}
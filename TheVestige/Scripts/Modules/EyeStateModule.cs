using ERROR.OuterWilds.Common.Modules;
using TheVestige.Scripts.Ending;
using UnityEngine;

namespace TheVestige.Scripts.Modules;

public enum VestigeEyeState
{
    None,
    Exploration,
    Destruction
}

public class EyeStateModule : Module
{
    // Might have a transition state in the future, not sure yet
    public const EyeState PreviousUniverse = (EyeState)45;

    private AssetBundle _eyeSceneBundle;
    
    private EyeDestructionController _eyeDestructionController;

    public VestigeEyeState CurrentState { get; private set => OnVestigeEyeStateChanged(value); } = VestigeEyeState.None;
    public GameObject TempestDunes_Root;

    public override void Initialize()
    {
        GlobalMessenger<EyeState>.AddListener("EyeStateChanged", OnBaseEyeStateChanged);

        _eyeSceneBundle = GetModule<BundleModule>().Load("tv_eyescene");
    }

    public override void OnStarSystemLoaded(string systemName)
    {
        ResetState();
        
        _eyeDestructionController = Instantiate(_eyeSceneBundle.LoadAsset<GameObject>("Destruction Skybox")).GetComponent<EyeDestructionController>();
        Instantiate(_eyeSceneBundle.LoadAsset<GameObject>("VestigeFadeScreenCanvas"));
        
        // Toggled off in bundle. Turning on here
        // makes it appear over all other skybox renderers
        // such as the stars
        
        _eyeDestructionController.GetComponent<SkyboxRenderer>().enabled = true;
    }

    public override void OnOtherSceneLoaded(OWScene oldScene, OWScene newScene) => ResetState();

    // ------
    
    public void ResetState()
    {
        CurrentState = VestigeEyeState.None;
    }

    private void OnBaseEyeStateChanged(EyeState state)
    {
        if (state == PreviousUniverse)
            CurrentState = VestigeEyeState.Exploration;

        CurrentState = VestigeEyeState.None;
        
        // Depends on where you go after Tempest Dunes
        // right now it just ends the game so this is
        // technically unnecessary
        if (state == EyeState.Observatory)
            Locator.GetFlashlight().enabled = true;
    }

    private void OnVestigeEyeStateChanged(VestigeEyeState state)
    {
        switch (state)
        {
            case VestigeEyeState.Exploration:
            {
                // Enable quantum collapsing of the light pillars
                TempestDunes_Root.transform.Find("Sector_TempestDunes/DetailPatches_TD/Light_Pillars").gameObject.SetActive(true);
                
                Locator.GetFlashlight().TurnOff();
                Locator.GetFlashlight().enabled = false;
                break;
            };
        }
    }
}
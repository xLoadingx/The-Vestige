using System;
using TheVestige.Scripts.Ending;
using UnityEngine;
using static TheVestige.Scripts.TheVestige;

namespace TheVestige.Scripts.Modules;

public enum VestigeEyeState
{
    None,
    Exploration,
    Destruction
}

public class EyeStateModule : MonoBehaviour
{
    // Might have a transition state in the future, not sure yet
    public const EyeState PreviousUniverse = (EyeState)45;

    private AssetBundle _eyeSceneBundle;
    
    private EyeDestructionController _eyeDestructionController;

    public VestigeEyeState CurrentState { get; private set => OnVestigeEyeStateChanged(value); } = VestigeEyeState.None;
    public GameObject TempestDunes_Root;

    public void Awake()
    {
        GlobalMessenger<EyeState>.AddListener("EyeStateChanged", OnBaseEyeStateChanged);

        _eyeSceneBundle = bundleModule.Load("tv_eyescene");
    }

    // Temp: TESTING
    public void OnStarSystemLoaded(string systemName)
    {
        _eyeDestructionController = Instantiate(_eyeSceneBundle.LoadAsset<GameObject>("Destruction Skybox")).GetComponent<EyeDestructionController>();
        Instantiate(_eyeSceneBundle.LoadAsset<GameObject>("VestigeFadeScreenCanvas"));
        
        // Toggled off in bundle. Turning on here
        // makes it appear over all other skybox renderers
        // such as the stars
        
        _eyeDestructionController.GetComponent<SkyboxRenderer>().enabled = true;
    }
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
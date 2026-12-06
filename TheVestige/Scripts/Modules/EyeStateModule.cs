using ERROR.OuterWilds.Common.Modules;
using NewHorizons.External;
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

    public VestigeEyeState CurrentState
    {
        get;
        set
        {
            field = value;
            OnVestigeEyeStateChanged(value);
        }
    } = VestigeEyeState.None;
    
    public GameObject TempestDunes_Root;

    public override void Initialize()
    {
        GlobalMessenger<EyeState>.AddListener("EyeStateChanged", OnBaseEyeStateChanged);

        _eyeSceneBundle = GetModule<BundleModule>().Load("tv_eyeoftheuniverse");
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
        CurrentState = state == PreviousUniverse ? VestigeEyeState.Exploration : VestigeEyeState.None;
        
        if (state == EyeState.Observatory)
        {
            bool fragmentFound = NewHorizonsData.KnowsSignal("Trail Shard");
            // Change when the Sixth Vertex dialogue is added
            bool sixthVertexProposal = PlayerData.GetPersistentCondition("[SOUTHERN OBSERVATORY FRAGMENT PROPOSAL]");
            
            DialogueConditionManager.SharedInstance.SetConditionState(
                "TV_QUANTUM_SIGNAL_UNEXPLORED",
                PlayerData.GetPersistentCondition("TH_READQUANTUMPLACARD") && !fragmentFound
            );
            
            DialogueConditionManager.SharedInstance.SetConditionState(
                "TV_QUANTUM_SIGNAL_FOUND",
                fragmentFound && sixthVertexProposal);
            
            DialogueConditionManager.SharedInstance.SetConditionState(
                "TV_QUANTUM_FRAGMENT_UNEXPLAINED", 
                fragmentFound && !sixthVertexProposal
            );
            
            DialogueConditionManager.SharedInstance.SetConditionState("TV_QUANTUM_SIGNAL_FOUND", fragmentFound);
            
            GameObject.Find("EyeOfTheUniverse_Body/Sector_EyeOfTheUniverse/Sector_Observatory").SetActive(true);

            var quantumGroveEndlessTrigger = GameObject.Find(
                "EyeOfTheUniverse_Body/Sector_EyeOfTheUniverse/Sector_Observatory/Volumes_Observatory/EndlessReturnVolume/EntrywayTrigger (1)"
            ).GetComponent<EntrywayTrigger>();
            
            quantumGroveEndlessTrigger.SetActivation(false);
        }
    }

    private void OnVestigeEyeStateChanged(VestigeEyeState state)
    {
        switch (state)
        {
            case VestigeEyeState.Exploration:
            {
                // Disable observatory endless volume.
                GameObject.Find("EyeOfTheUniverse_Body/Sector_EyeOfTheUniverse/Sector_Observatory").SetActive(false);
                
                // Enable quantum collapsing of the light pillars
                TempestDunes_Root.transform.Find("Sector_TempestDunes/DetailPatches_TD/Light_Pillars").gameObject.SetActive(true);
                
                Locator.GetFlashlight().TurnOn();
                break;
            };
        }
    }
}
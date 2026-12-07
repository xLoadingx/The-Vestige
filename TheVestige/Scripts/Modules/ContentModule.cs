using ERROR.OuterWilds.Common;
using ERROR.OuterWilds.Common.Components;
using ERROR.OuterWilds.Common.Modules;
using TheVestige.Scripts.Components;
using UnityEngine;
using static TheVestige.Scripts.TheVestige;

namespace TheVestige.Scripts.Modules;

public class ContentModule : Module
{
    private AssetBundle _timberHearthBundle;
    private AssetBundle _brittleHollowBundle;
    private AssetBundle _emberTwinBundle;
    private AssetBundle _eyeOfTheUniverseBundle;
    private AssetBundle _LOCBundle;

    public override void Initialize()
    {
        OnConfigurationChanged += developerCommentaryModule.OnConfigChanged;
    }

    public override void OnStarSystemLoaded(string systemName)
    {
        if (systemName != "SolarSystem")
            return;
        
        // Bundle loading
        
        _timberHearthBundle ??= GetModule<BundleModule>().Load("tv_timberhearth");
        _brittleHollowBundle ??= GetModule<BundleModule>().Load("tv_brittlehollow");
        _emberTwinBundle ??= GetModule<BundleModule>().Load("tv_embertwin");
        _LOCBundle ??= GetModule<BundleModule>().Load("low_light_observation_chamber");
        
        // -------------------------------------------------------------------------------------
        
        var timberHearth = Locator.GetAstroObject(AstroObject.Name.TimberHearth);
  
        var tv_timberHearth = Instantiate(_timberHearthBundle.LoadAsset<GameObject>("TV_TimberHearth"), timberHearth.gameObject.transform);
        tv_timberHearth.transform.localPosition = Vector3.zero;
        tv_timberHearth.SetActive(false);
        
        tv_timberHearth.FixMaterials();
        tv_timberHearth.RegisterAllCommentary(developerCommentaryModule);
        
        foreach (var receiver in tv_timberHearth.GetComponentsInChildren<InteractReceiver>())
            receiver.EnableInteraction();
  
        tv_timberHearth.SetActive(true);
  
        var tv_LOC = Instantiate(_LOCBundle.LoadAsset<GameObject>("Sector_Low_Light_Observation_Chamber"), timberHearth.gameObject.transform);
        tv_LOC.transform.localPosition = new Vector3(-134.5f, 41.2f, 210.2104f);
        tv_LOC.transform.localRotation = Quaternion.Euler(-2.147f, -126.498f, -82.146f);
        
        // ------------------------------------------------------------------------------------------------------------------------

        var brittleHollow = Locator.GetAstroObject(AstroObject.Name.BrittleHollow);
        
        var tv_brittlehollow = Instantiate(_brittleHollowBundle.LoadAsset<GameObject>("NOM_Fragment_Area"), brittleHollow.gameObject.transform);
        tv_brittlehollow.transform.localPosition = new Vector3(-1.689968f, 280.773f, 106.2336f);
        tv_brittlehollow.transform.localRotation = Quaternion.Euler(-27.58f, 210.858f, -21.824f);
        
        tv_brittlehollow.FixMaterials();
        tv_brittlehollow.RegisterAllCommentary(developerCommentaryModule);
        
        foreach (var state in tv_brittlehollow.transform.Find("Quantum_Death").GetComponentsInChildren<QuantumState>(true))
            NewHorizons.SpawnSignal(Instance, state.transform.GetChild(1).gameObject, "planets/Audio/TV_QuantumSignal.ogg", "Trail Shard", "Quantum");
        
        // ------------------------------------------------------------------------------------------------------------------------

        var emberTwin = Locator.GetAstroObject(AstroObject.Name.CaveTwin);
        
        var tv_emberTwin = Instantiate(_emberTwinBundle.LoadAsset<GameObject>("TV_EmberTwin"), emberTwin.gameObject.transform);
        tv_emberTwin.transform.localPosition = Vector3.zero;
        tv_emberTwin.transform.localRotation = Quaternion.identity;
        
        tv_emberTwin.FixMaterials();
        tv_emberTwin.RegisterAllCommentary(developerCommentaryModule);
    }

    public override void OnOtherSceneLoaded(OWScene _, OWScene scene)
    {
        if (scene != OWScene.EyeOfTheUniverse)
            return;
        
        _eyeOfTheUniverseBundle ??= GetModule<BundleModule>().Load("tv_eyeoftheuniverse");

        var tempestDunes = Instantiate(
            _eyeOfTheUniverseBundle.LoadAsset<GameObject>("TempestDunes_Body"), 
            new Vector3(2665.45f, 692.89f, 26.66f), 
            Quaternion.identity
        );

        eyeStateModule.TempestDunes_Root = tempestDunes;
        
        tempestDunes.FixMaterials();
        tempestDunes.RegisterSurfaceMaterials();
        tempestDunes.RegisterAllCommentary(developerCommentaryModule);

        var quantumExhibit = Instantiate(
            _eyeOfTheUniverseBundle.LoadAsset<GameObject>("TV_QuantumGrove_Eye"),
            GameObject.Find("EyeOfTheUniverse_Body/Sector_EyeOfTheUniverse/Sector_Observatory/Geo_Observatory/ObservatoryPivot/Observatory_Interior/Interior_Exhibits").transform
        );
        
        quantumExhibit.FixMaterials();
        quantumExhibit.RegisterSurfaceMaterials();
        quantumExhibit.RegisterAllCommentary(developerCommentaryModule);
    }
} 
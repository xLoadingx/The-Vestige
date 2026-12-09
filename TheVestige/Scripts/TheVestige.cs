using System;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using OWML.ModHelper;
using TheVestige.Scripts.Modules;
using ERROR.OuterWilds.Common;
using ERROR.OuterWilds.Common.Modules;
using OWML.Common;
using UnityEngine;
using UnityEngine.Events;
using Module = ERROR.OuterWilds.Common.Modules.Module;

namespace TheVestige.Scripts;

public class TheVestige : ModBehaviour
{
    public static TheVestige Instance;
    
    public static INewHorizons NewHorizons;
    
    // Modules
    
    public static DataStreamModule dataStreamModule;
    public static BundleModule bundleModule;
    public static LocalizationModule localizationModule;
    public static ContentModule contentModule;
    public static EyeStateModule eyeStateModule;
    public static DeveloperCommentaryModule developerCommentaryModule;
    public static CreditsModule creditsModule;
    
    // Other
    
    public static bool AstralCodecInstalled;
    public static event Action<IModConfig> OnConfigurationChanged;

    public void Awake()
    {
        Instance = this;
        Common.Initialize();
    }

    public void Start()
    {
        new Harmony("ERROR.TheVestige").PatchAll(Assembly.GetExecutingAssembly());

        NewHorizons = ModHelper.Interaction.TryGetModApi<INewHorizons>("xen.NewHorizons");
        NewHorizons.LoadConfigs(this);
        
        AstralCodecInstalled = NewHorizons.GetInstalledAddons().Contains("Walker.AstralCodex");
        
        // Module Init
        
        bundleModule ??= Module.Add<BundleModule>(this);

        if (localizationModule == null)
        {
            localizationModule = Module.Add<LocalizationModule>(this);
            
            localizationModule.Initialize(Path.Combine(
                ModHelper.Manifest.ModFolderPath,
                "planets",
                "Text Assets"
            ));
        }

        if (creditsModule == null)
        {
            creditsModule = Module.Add<CreditsModule>(this);

            var creditsPath = Path.Combine(ModHelper.Manifest.ModFolderPath, "planets", "Text Assets", "credits.xml");
            var credits = File.ReadAllText(creditsPath);
            
            creditsModule.Initialize(new TextAsset(credits), false);
        }
        
        dataStreamModule ??= Module.Add<DataStreamModule>(this);
        contentModule ??= Module.Add<ContentModule>(this);
        eyeStateModule ??= Module.Add<EyeStateModule>(this);
        developerCommentaryModule ??= Module.Add<DeveloperCommentaryModule>(this);
        
        foreach (var module in GetComponents<Module>())
            module.Initialize();
    }

    public override void Configure(IModConfig config)
    {
        OnConfigurationChanged?.Invoke(config);
    }
}
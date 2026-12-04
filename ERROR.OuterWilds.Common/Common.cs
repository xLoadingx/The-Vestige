using HarmonyLib;

namespace ERROR.OuterWilds.Common;

public static class Common
{
    private static bool _initialized;

    public static void Initialize()
    {
        if (!_initialized)
            return;
        
        new Harmony("ERROR.OuterWilds.Common").PatchAll(typeof(Common).Assembly);
        
        // Hooks
        
        _initialized = true;
    }
}
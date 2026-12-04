using System.Collections.Generic;
using ERROR.OuterWilds.Common.Modules;
using HarmonyLib;

namespace ERROR.OuterWilds.Common;

public static class Patches
{
    public static HashSet<LocalizationModule> _localizationInstances { get; } = [];
    
    // Overrides NH translations with my own localization module
    [HarmonyPatch(typeof(ShipLogFact), nameof(ShipLogFact.GetText))]
    public static class ShipLogFact_GetText_Patch
    {
        public static void Postfix(ShipLogFact __instance, ref string __result)
        {
            string id = __instance.GetID();

            foreach (var module in _localizationInstances)
            {
                if (!module._shipLogFactIDs.Contains(id))
                    continue;

                __result = module.GetTranslation($"{id}:Text", __instance._text);
                return;
            }
        }
    }
}
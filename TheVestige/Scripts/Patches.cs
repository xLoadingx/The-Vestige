using System.Collections.Generic;
using HarmonyLib;
using TheVestige.Scripts.Modules;
using UnityEngine;
using static TheVestige.Scripts.TheVestige;

namespace TheVestige.Scripts;

public static class Patches
{
    public const float OPCFireDelay = 1.2f;

    public static HashSet<string> _shipLogFactIDs = [];

    // Data Stream Fire Delay
    [HarmonyPatch(typeof(OrbitalProbeLaunchController), nameof(OrbitalProbeLaunchController.OnStartOfTimeLoop))]
    public static class OPCController_OnStartOfTimeLoop_Patch
    {
        public static void Postfix(OrbitalProbeLaunchController __instance)
        {
            __instance._probeLaunchTime = Time.time + OPCFireDelay;
        }
    }
    
    // Overrides NH translations with my own localization module
    [HarmonyPatch(typeof(ShipLogFact), nameof(ShipLogFact.GetText))]
    public static class ShipLogFact_GetText_Patch
    {
        public static void Postfix(ShipLogFact __instance, ref string __result)
        {
            string id = __instance.GetID();

            if (!_shipLogFactIDs.Contains(id))
                return;

            __result = localizationModule.GetTranslation($"{id}:Text", __instance._text);
        }
    }
    
    // Fixes heat damage effects not working inside Tempest Dunes (though still keeps damage off)
    [HarmonyPatch(typeof(PlayerAudioController), nameof(PlayerAudioController.UpdateHazardDamage))]
    public static class PlayerAudioController_UpdateHazardDamage_Patch
    {
        public static void Prefix(ref float damage, HazardDetector hazardDetector)
        {
            if (PlayerState.IsInsideTheEye() && eyeStateModule.CurrentState == VestigeEyeState.Exploration)
                damage = hazardDetector.GetNetDamagePerSecond() * Time.deltaTime;
        }
    }

    [HarmonyPatch(typeof(HazardDetector), nameof(HazardDetector.IsInvulnerable))]
    public static class HazardDetector_IsInvulnerable_Patch
    {
        public static void Postfix(ref bool __result)
        {
            if (PlayerState.IsInsideTheEye() && eyeStateModule.CurrentState == VestigeEyeState.Exploration)
                __result = false;
        }
    }

    [HarmonyPatch(typeof(RotateTransform), nameof(RotateTransform.Update))]
    public static class RotateTransform_Update_Patch
    {
        public static void Prefix(RotateTransform __instance)
        {
            if (Time.timeScale != 0f) return;

            __instance._localRotation *= Quaternion.AngleAxis(__instance._degreesPerSecond * Time.unscaledDeltaTime, __instance._localAxis);
        }
    }
}
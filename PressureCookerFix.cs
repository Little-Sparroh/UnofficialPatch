using System;
using HarmonyLib;

public static class GlobblerPatches
{
    public static bool IsEnabled = true;

    [HarmonyPatch(typeof(Globbler), "OverrideHoldReload")]
    [HarmonyPrefix]
    public static void OverrideHoldReload_Prefix(Globbler __instance, ref bool __result)
    {
        if (!GlobblerPatches.IsEnabled) return;

        try
        {
            if (__instance.GlobblerData.chargeTimePerAmmo > 0f && __instance.WantsToFire)
            {
                __result = true;
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[PressureCookerFix] Error in OverrideHoldReload_Prefix: {ex.Message}\n{ex.StackTrace}");
        }
    }

    [HarmonyPatch(typeof(Gun), "OnReloadPerformed")]
    [HarmonyPrefix]
    public static bool OnReloadPerformed_Prefix(Gun __instance, object context)
    {
        if (!GlobblerPatches.IsEnabled) return true;

        try
        {
            if (__instance is Globbler globbler && globbler.GlobblerData.chargeTimePerAmmo > 0f && globbler.WantsToFire)
            {
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[PressureCookerFix] Error in OnReloadPerformed_Prefix: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }

    [HarmonyPatch(typeof(Globbler), "OnFire")]
    [HarmonyPrefix]
    public static bool OnFire_Prefix(Globbler __instance, int numBullets)
    {
        if (!GlobblerPatches.IsEnabled) return true;

        try
        {
            Traverse.Create(__instance).Field<float>("globChargeTimer").Value = 0.0f;
            Traverse.Create(__instance).Field<int>("globChargeAmmo").Value = 0;
            if (__instance.GlobblerData.chargeTimePerAmmo <= 0f)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[PressureCookerFix] Error in OnFire_Prefix: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

using HarmonyLib;
using System.Collections.Generic;
using UnityEngine.UI;

[HarmonyPatch(typeof(ScoutLaserHUD), "OnLaserChargeChanged")]
public class ScoutLaserHUD_OnLaserChargeChanged_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(ScoutLaserHUD __instance, float charge, float capacity)
    {
        if (!SparrohPlugin.EnableDMLRBatteryFix.Value) return true;

        try
        {
            var traverse = Traverse.Create(__instance);
            var batterySegments = traverse.Field("batterySegments").GetValue() as List<Graphic>;
            if (batterySegments == null || batterySegments.Count == 0)
                return false;
            var gear = traverse.Field("gear").GetValue() as IGear;
            if (gear == null)
                return false;
            return true;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[DMLRBatteryFix] Error in ScoutLaserHUD_OnLaserChargeChanged_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

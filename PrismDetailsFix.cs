using HarmonyLib;
using System;
using System.Reflection;

[HarmonyPatch(typeof(Upgrade), "GetStatList")]
public static class Upgrade_GetStatList_Patch
{
    private static bool ShowExtraInfo()
    {
        var type = Type.GetType("Pigeon.HoverInfo, Assembly-CSharp");
        if (type != null)
        {
            var method = type.GetMethod("ShowExtraInfo", BindingFlags.Static | BindingFlags.Public);
            if (method != null)
            {
                return (bool)method.Invoke(null, null);
            }
        }
        return false;
    }

    [HarmonyPostfix]
    public static void Postfix(ref string __result, Upgrade __instance, int seed, UpgradeInstance instance)
    {
        if (!SparrohPlugin.EnablePrismDetailsFix.Value) return;

        try
        {
            if (__result == null) return;

            var properties = __instance.Properties;
            if (!properties.HasProperties) return;

            bool hasPrism = false;
            foreach (var prop in properties)
            {
                if (prop is UpgradeProperty_MiniCannon_Prism)
                {
                    hasPrism = true;
                    break;
                }
            }
            if (hasPrism && ShowExtraInfo())
            {
                var lines = __result.Split('\n');
                if (lines.Length > 0 && lines[0].Contains("Efficiency"))
                {
                    lines[0] = lines[0] + " [50% - 150%]";
                    __result = string.Join("\n", lines);
                }
            }
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[PrismDetailsFix] Error in Upgrade_GetStatList_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

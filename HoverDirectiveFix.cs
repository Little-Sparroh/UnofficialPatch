using HarmonyLib;
using UnityEngine;
using System.Reflection;
using System;

public static class HoverDirectiveFix
{

    public static void ApplyPatches(Harmony harmony)
    {
        try
        {
            var getTitleMethod = typeof(LevelUnlock_SeededSkin).GetMethod("GetTitle", BindingFlags.Public | BindingFlags.Instance);
            if (getTitleMethod != null)
            {
                harmony.Patch(getTitleMethod, prefix: new HarmonyMethod(typeof(HoverDirectiveFix).GetMethod("GetTitle_Prefix", BindingFlags.Public | BindingFlags.Static)));
            }
            var getIconMethod = typeof(LevelUnlock_SeededSkin).GetMethod("GetIcon", BindingFlags.Public | BindingFlags.Instance);
            if (getIconMethod != null)
            {
                harmony.Patch(getIconMethod, prefix: new HarmonyMethod(typeof(HoverDirectiveFix).GetMethod("GetIcon_Prefix", BindingFlags.Public | BindingFlags.Static)));
            }
            var getDescriptionMethod = typeof(LevelUnlock_SeededSkin).GetMethod("GetDescription", BindingFlags.Public | BindingFlags.Instance);
            if (getDescriptionMethod != null)
            {
                harmony.Patch(getDescriptionMethod, prefix: new HarmonyMethod(typeof(HoverDirectiveFix).GetMethod("GetDescription_Prefix", BindingFlags.Public | BindingFlags.Static)));
            }
        }
        catch (Exception e)
        {
            SparrohPlugin.Logger.LogError("Manual patching failed: " + e.Message);
        }
    }

    public static bool GetTitle_Prefix(ref string title, ref Color color, Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableHoverDirectiveFix.Value) return true;

        title = "Seeded Skin";
        color = Color.white;
        return false;
    }

    public static bool GetIcon_Prefix(ref Sprite __result, Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableHoverDirectiveFix.Value) return true;

        __result = Global.Instance.WarningIcon;
        return false;
    }

    public static bool GetDescription_Prefix(ref string description, Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableHoverDirectiveFix.Value) return true;

        description = "No skin available";
        return false;
    }
}

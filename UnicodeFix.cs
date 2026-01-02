using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;

public static class UnicodeFix
{
    internal static ManualLogSource Logger => SparrohPlugin.Logger;

    public static void ApplyPatches(Harmony harmony)
    {
        harmony.PatchAll(typeof(UnicodeFix));
    }

    [HarmonyPatch(typeof(Global), "Initialize")]
    [HarmonyPostfix]
    private static void AddUnicodeFallbacks()
    {
        if (!SparrohPlugin.EnableUnicodeFix.Value) return;

        if (Global.Instance == null) return;

        Font systemFont = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Arial Unicode MS", "Arial", "Microsoft Sans Serif" }, 12);
        if (systemFont == null)
        {
            return;
        }

        TMP_FontAsset fallbackAsset = TMP_FontAsset.CreateFontAsset(systemFont);
        if (fallbackAsset == null)
        {
            return;
        }

        if (Global.Instance.NormalFont != null && !Global.Instance.NormalFont.fallbackFontAssetTable.Contains(fallbackAsset))
        {
            Global.Instance.NormalFont.fallbackFontAssetTable.Add(fallbackAsset);
        }
        if (Global.Instance.BoldFont != null && !Global.Instance.BoldFont.fallbackFontAssetTable.Contains(fallbackAsset))
        {
            Global.Instance.BoldFont.fallbackFontAssetTable.Add(fallbackAsset);
        }

        if (TMP_Settings.defaultFontAsset != null && TMP_Settings.defaultFontAsset.name.Contains("Antikor") && !TMP_Settings.defaultFontAsset.fallbackFontAssetTable.Contains(fallbackAsset))
        {
            TMP_Settings.defaultFontAsset.fallbackFontAssetTable.Add(fallbackAsset);
        }
    }
}

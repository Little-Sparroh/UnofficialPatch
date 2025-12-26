using System;
using HarmonyLib;

[HarmonyPatch(typeof(FlatTundraObjective), "PlayLastIntroDialogue")]
public static class FlatTundraObjective_PlayLastIntroDialogue_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(FlatTundraObjective __instance)
    {
        if (!SparrohPlugin.EnableCraniusDialogueFix.Value) return true;

        try
        {
            if (__instance == null || !__instance.gameObject.activeInHierarchy || !__instance.enabled)
            {
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[CraniusDialogueFix] Error in FlatTundraObjective_PlayLastIntroDialogue_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

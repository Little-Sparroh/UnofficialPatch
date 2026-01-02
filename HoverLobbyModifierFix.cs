using HarmonyLib;
using UnityEngine;

public static class HoverLobbyModifierFix
{
    public static void ApplyPatches(Harmony harmony)
    {
        harmony.PatchAll(typeof(PopupInfoOnReleasePopupPatch));
        harmony.PatchAll(typeof(PopupInfoGetPopupPatch));
        harmony.PatchAll(typeof(HoverInfoDisplayActivatePatch));
    }
}

[HarmonyPatch(typeof(PopupInfo), "CreatePopup")]
public static class PopupInfoCreatePopupPatch
{
    public static bool Prefix(ref PopupInfo __result)
    {
        if (!SparrohPlugin.EnableHoverLobbyModifierFix.Value) return true;

        if (Global.Instance == null)
        {
            __result = null;
            return false;
        }
        if (Global.Instance.PopupInfoPrefab == null)
        {
            __result = null;
            return false;
        }
        if (GameManager.Instance == null)
        {
            __result = null;
            return false;
        }
        Transform parent = GameManager.Instance.WindowSystem?.transform ?? GameManager.Instance.transform;
        __result = UnityEngine.Object.Instantiate(Global.Instance.PopupInfoPrefab, parent);
        return false;
    }
}

[HarmonyPatch(typeof(PopupInfo), "OnReleasePopup")]
public static class PopupInfoOnReleasePopupPatch
{
    public static void Postfix(PopupInfo popup)
    {
        if (!SparrohPlugin.EnableHoverLobbyModifierFix.Value) return;

        if (popup == null)
        {
            return;
        }
        if (GameManager.Instance == null)
        {
            return;
        }
        Transform parent = GameManager.Instance.WindowSystem?.transform ?? GameManager.Instance.transform;
        popup.transform.SetParent(parent, worldPositionStays: false);
    }
}

[HarmonyPatch(typeof(PopupInfo), "GetPopup")]
public static class PopupInfoGetPopupPatch
{
    public static bool Prefix(ref PopupInfo __result)
    {
        if (!SparrohPlugin.EnableHoverLobbyModifierFix.Value) return true;

        if (GameManager.Instance == null)
        {
            __result = null;
            return false;
        }
        if (GameManager.Instance.WindowSystem == null)
        {
            __result = null;
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(Pigeon.HoverInfoDisplay), "Activate", typeof(Pigeon.HoverInfo), typeof(bool))]
public static class HoverInfoDisplayActivatePatch
{
    public static bool Prefix(Pigeon.HoverInfo info, bool resetPosition)
    {
        if (!SparrohPlugin.EnableHoverLobbyModifierFix.Value) return true;

        if (GameManager.Instance == null)
        {
            return false;
        }
        return true;
    }
}

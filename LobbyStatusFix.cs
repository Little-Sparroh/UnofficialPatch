using HarmonyLib;
using UnityEngine;

public static class LobbyStatusFix
{
    internal static int currentLobbyVisibility = 2;

    public static void ApplyPatches(Harmony harmony)
    {
        harmony.PatchAll(typeof(LobbyStatusFix));
    }

    [HarmonyPatch(typeof(StartMenu), "UpdateVisibilityButton")]
    [HarmonyPostfix]
    private static void UpdateVisibilityButton_Postfix(StartMenu __instance)
    {
        if (!SparrohPlugin.EnableLobbyStatusFix.Value) return;

        var visibilityTextField = typeof(StartMenu).GetField("visibilityText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (visibilityTextField == null) return;
        var visibilityText = (TMPro.TextMeshProUGUI)visibilityTextField.GetValue(__instance);
        if (visibilityText == null) return;

        ulong lobbyId = Online.LobbyID;
        int visibility = LobbyStatusFix.currentLobbyVisibility;
        if (lobbyId == 0UL)
        {
            float f;
            int num = PlayerOptions.TryGetConfig<float>("LobbyType", out f) ? Mathf.RoundToInt(f) : 2;
            visibility = num;
        }

        string id;
        switch (visibility)
        {
            case 0:
                id = "private";
                break;
            case 1:
                id = "friendonly";
                break;
            case 2:
                id = "public";
                break;
            default:
                id = "invisible";
                break;
        }
        visibilityText.text = TextBlocks.GetString(id);
    }

    [HarmonyPatch(typeof(Online), "SetLobbyVisibility", new[] { typeof(int) })]
    [HarmonyPrefix]
    private static void SetLobbyVisibility_Prefix(int visibility)
    {
        if (!SparrohPlugin.EnableLobbyStatusFix.Value) return;

        LobbyStatusFix.currentLobbyVisibility = visibility;
    }

    [HarmonyPatch(typeof(Online), "SetLobbyVisibility", new[] { typeof(int) })]
    [HarmonyPostfix]
    private static void SetLobbyVisibility_Postfix()
    {
        if (!SparrohPlugin.EnableLobbyStatusFix.Value) return;

        if (StartMenu.Instance != null)
        {
            var method = typeof(StartMenu).GetMethod("UpdateVisibilityButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (method != null)
            {
                method.Invoke(StartMenu.Instance, null);
            }
        }
    }
}

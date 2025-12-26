using HarmonyLib;
using Pigeon.Movement;

[HarmonyPatch(typeof(Player), "set_AutoSprint")]
public static class Player_AutoSprint_Patch
{
    public static void Postfix(Player __instance, bool value)
    {
        if (!SparrohPlugin.EnableAutoSprintFix.Value) return;

        if (!__instance.ToggleSprint)
        {
            __instance.GetType().GetField("wantsToSprint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(__instance, value);
        }
    }
}

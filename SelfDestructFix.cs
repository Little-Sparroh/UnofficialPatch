using HarmonyLib;

[HarmonyPatch(typeof(EnemyCore), "RushPlayerWhenTooWeak")]
public class EnemyCore_RushPlayerWhenTooWeak_Patch
{
    [HarmonyPrefix]
    public static bool Prefix()
    {
        if (!SparrohPlugin.EnableSelfDestructFix.Value) return true;

        try
        {
            return false;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[SelfDestructFix] Error in EnemyCore_RushPlayerWhenTooWeak_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

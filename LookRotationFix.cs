using HarmonyLib;
using UnityEngine;

public static class LookRotationFix
{
    public static void ApplyPatches(Harmony harmony)
    {
        harmony.PatchAll(typeof(Quaternion_LookRotation_Patch));
    }
}

[HarmonyPatch(typeof(Quaternion), "LookRotation", new System.Type[] { typeof(Vector3) })]
public class Quaternion_LookRotation_Patch
{
    static bool Prefix(Vector3 forward, ref Quaternion __result)
    {
        if (!SparrohPlugin.EnableLookRotationFix.Value) return true;

        if (forward == Vector3.zero)
        {
            __result = Quaternion.identity;
            return false;
        }
        return true;
    }
}

using HarmonyLib;
using Pigeon.Movement;
using UnityEngine;

public static class TailwindFix
{
    internal static float lastLightspeedFireTime = -999f;

    public static void ApplyPatches(Harmony harmony)
    {
        harmony.PatchAll(typeof(WideGun_Fire_Patch));
        harmony.PatchAll(typeof(WideGun_ModifyMoveSpeed_Patch));
    }
}

[HarmonyPatch(typeof(WideGun), "Fire")]
public static class WideGun_Fire_Patch
{
    [HarmonyPostfix]
    public static void Postfix(WideGun __instance)
    {
        if (!SparrohPlugin.EnableTailwindFix.Value) return;

        if (__instance.TridentData.lightspeedMultiplier > 0f)
        {
            var traverse = Traverse.Create(__instance);
            float lightspeedStacks = traverse.Field<float>("lightspeedStacks").Value;
            if (lightspeedStacks >= 1f)
            {
                lightspeedStacks -= __instance.TridentData.lightspeedUseSpeed * __instance.FireInterval;
                if (lightspeedStacks < 0f)
                {
                    lightspeedStacks = 0f;
                }
                traverse.Field<float>("lightspeedStacks").Value = lightspeedStacks;
                var player = traverse.Field<Player>("player").Value;
                player.UpdateStackDisplay(typeof(UpgradeProperty_Trident_Lightspeed), TextBlocks.GetString("Lightspeed", 0), UpgradeProperty_Trident_Lightspeed.Icon, (int)lightspeedStacks);
                TailwindFix.lastLightspeedFireTime = Time.time;
            }
        }
    }
}

[HarmonyPatch(typeof(WideGun), "ModifyMoveSpeed")]
public static class WideGun_ModifyMoveSpeed_Patch
{
    [HarmonyPostfix]
    public static void Postfix(WideGun __instance, ref float speed)
    {
        if (!SparrohPlugin.EnableTailwindFix.Value) return;

        if (__instance.TridentData.lightspeedMultiplier > 0f)
        {
            var traverse = Traverse.Create(__instance);
            float lightspeedStacks = traverse.Field<float>("lightspeedStacks").Value;
            float timeSinceFire = Time.time - TailwindFix.lastLightspeedFireTime;
            float originalSpeed = speed;
            bool shouldBoost = lightspeedStacks >= 1f && timeSinceFire < 0.3f;
            if (shouldBoost)
            {
                speed += __instance.TridentData.lightspeedUseSpeed;
            }
        }
    }
}

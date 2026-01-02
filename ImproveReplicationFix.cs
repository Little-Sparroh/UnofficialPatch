using HarmonyLib;
using UnityEngine;
using System;

public static class ImproveReplicationFix
{
    public static void ApplyPatches(Harmony harmony)
    {
        harmony.Patch(AccessTools.Method(typeof(UpgradeProperty_Globbler_Globblometer), "Apply", new Type[] { typeof(IGear), typeof(UpgradeInstance), typeof(Pigeon.Math.Random).MakeByRefType() }),
            postfix: new HarmonyMethod(typeof(ImproveReplicationFix), "GlobblerGlobblometerApplyPostfix"));

        harmony.Patch(AccessTools.Method(typeof(UpgradeProperty_Globbler_RarityStats), "Apply", new Type[] { typeof(IGear), typeof(UpgradeInstance), typeof(Pigeon.Math.Random).MakeByRefType() }),
            postfix: new HarmonyMethod(typeof(ImproveReplicationFix), "GlobblerRarityStatsApplyPostfix"));

        harmony.Patch(AccessTools.Method(typeof(UpgradeProperty_Globbler_GlobblometerAmmo), "Apply", new Type[] { typeof(IGear), typeof(UpgradeInstance), typeof(Pigeon.Math.Random).MakeByRefType() }),
            prefix: new HarmonyMethod(typeof(ImproveReplicationFix), "GlobblometerAmmoApplyPrefix"));
    }

    private static void GlobblerGlobblometerApplyPostfix(IGear gear, UpgradeInstance upgrade, ref Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableImproveReplicationFix.Value) return;

        if (gear is Globbler globbler)
        {
            int oldValue = globbler.GlobblerData.globblometer;
            globbler.GlobblerData.globblometer = Mathf.Min(globbler.GlobblerData.globblometer, 50);
        }
    }

    private static void GlobblerRarityStatsApplyPostfix(IGear gear, UpgradeInstance upgrade, ref Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableImproveReplicationFix.Value) return;

        if (gear is Globbler globbler)
        {
            int oldValue = globbler.GlobblerData.globblometer;
            globbler.GlobblerData.globblometer = Mathf.Min(globbler.GlobblerData.globblometer, 50);
        }
    }

    private static bool GlobblometerAmmoApplyPrefix(UpgradeProperty_Globbler_GlobblometerAmmo __instance, IGear gear, UpgradeInstance upgrade, ref Pigeon.Math.Random rand)
    {
        if (!SparrohPlugin.EnableImproveReplicationFix.Value) return true;

        if (gear is Globbler globbler)
        {
            var method = AccessTools.Method(AccessTools.TypeByName("IGlobblometerProperty"), "GetGlobblometerCount", new Type[] { typeof(IUpgradable) });
            if (method == null) return true;
            var result = method.Invoke(null, new object[] { gear });
            if (result == null) return true;
            int clampedCount = Mathf.Min((int)result, 50);
            globbler.GunData.magazineSize += Mathf.RoundToInt(__instance.ammo.GetValue(ref rand) * (float)clampedCount);
        }
        return false;
    }
}

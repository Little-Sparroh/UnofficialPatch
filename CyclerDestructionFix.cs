using HarmonyLib;
using System;

[HarmonyPatch]
public class CartridgeSMGFixes
{
    [HarmonyPatch(typeof(CartridgeSMG), "OnUpgradesDisabled")]
    [HarmonyPrefix]
    public static bool OnUpgradesDisabledPrefix(CartridgeSMG __instance)
    {
        if (!SparrohPlugin.EnableCyclerDestructionFix.Value) return true;

        var player = Traverse.Create(__instance).Field("player").GetValue();
        if (player != null)
        {
            if (__instance.UpgradeFlags.IsEnabled(SMGUpgradeFlags.InfinityBurn))
            {
                var networkManager = Traverse.Create(__instance).Field("NetworkManager").GetValue();
                if (networkManager != null)
                {
                    var tickSystem = Traverse.Create(networkManager).Property("NetworkTickSystem").GetValue();
                    if (tickSystem != null)
                    {
                        var tick = Traverse.Create(tickSystem).Field("Tick").GetValue<System.Action>();
                        tick -= Traverse.Create(__instance).Method("OnTick").GetValue<System.Action>();
                        Traverse.Create(tickSystem).Field("Tick").SetValue(tick);
                    }
                }
                Traverse.Create(__instance).Field("gunData").Property("useAmmoOnFire").SetValue(1);
                var gunData = Traverse.Create(__instance).Field("gunData").GetValue();
                var magazineSize = Traverse.Create(gunData).Field("magazineSize").GetValue<int>();
                Traverse.Create(__instance).Property("RemainingAmmo").SetValue((float)magazineSize);
            }
            var data = Traverse.Create(__instance).Field("data").GetValue();
            var returnEnergyAmount = Traverse.Create(data).Field("returnEnergyOnCorrodeDOTAmount").GetValue<int>();
            if (returnEnergyAmount > 0)
            {
                var onDamageTarget = Traverse.Create(player).Field("OnDamageTarget").GetValue();
                if (onDamageTarget != null)
                {
                    var callback = Traverse.Create(__instance).Method("ReturnEnergyOnCorrodeDOT").GetValue();
                    var newDelegate = Delegate.Remove((Delegate)onDamageTarget, (Delegate)callback);
                    Traverse.Create(player).Field("OnDamageTarget").SetValue(newDelegate);
                }
            }
            if (!__instance.UpgradeFlags.IsEnabled(SMGUpgradeFlags.ChargeFire))
                return false;
            Traverse.Create(__instance).Field("forceEnableFire").SetValue(false);
        }
        return false;
    }

    [HarmonyPatch(typeof(CartridgeSMG), "OnTick")]
    [HarmonyPrefix]
    public static bool OnTickPrefix(CartridgeSMG __instance)
    {
        if (!SparrohPlugin.EnableCyclerDestructionFix.Value) return true;

        if (__instance.SkinRenderers == null || __instance.SkinRenderers.Length == 0 || __instance.SkinRenderers[0] == null)
            return false;
        return true;
    }
}

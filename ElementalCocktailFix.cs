using HarmonyLib;
using UnityEngine;
using Pigeon.Movement;

[HarmonyPatch(typeof(UpgradeProperty_Player_ApplyElementOnSaturate), "OnSaturateTarget")]
public class ApplyElementOnSaturatePatch
{
    [HarmonyPrefix]
    public static bool Prefix(ref EffectCallbackData effectData)
    {
        if (!SparrohPlugin.EnableElementalCocktailFix.Value) return true;

        try
        {
            ref Player.UpgradeVariableData local = ref Player.LocalPlayer.UpgradeVariables;
            if (effectData.effect != local.elementSynergyPrimary || (double) Pigeon.Math.Random.shared.NextFloat() > (double) local.elementSynergyChance)
                return false;

            IDamageSource.DamageTarget((IDamageSource) GameManager.Instance, effectData.target, new DamageData(0.0f, local.elementSynergySecondary, 10f), effectData.position, (Collider) null);
            return false;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[ElementalCocktailFix] Error in ApplyElementOnSaturatePatch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

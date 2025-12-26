using System;
using HarmonyLib;
using System.Collections;
using Pigeon.Movement;
using UnityEngine;

[HarmonyPatch(typeof(VoltaicGrenade), nameof(VoltaicGrenade.OverrideActivate))]
public class LivewireVoltaicGrenade_OverrideActivate_Patch
{
    static bool Prefix(VoltaicGrenade __instance, ref bool __result)
    {
        if (!SparrohPlugin.EnableLivewireFix.Value) return true;

        try
        {
            var traverse = Traverse.Create(__instance);
            var grenadeDataField = traverse.Field("grenadeData");
            var selfGrenadeDuration = grenadeDataField.Field("selfGrenadeDuration").GetValue<float>();
            var selfGrenadeTimer = traverse.Field("selfGrenadeTimer").GetValue<float>();
            var charge = traverse.Field("cooldownData").Field("charge").GetValue<float>();
            SparrohPlugin.Logger.LogInfo($"[Livewire] OverrideActivate called. Duration: {selfGrenadeDuration}, Timer: {selfGrenadeTimer}, Charge: {charge}");
            if (selfGrenadeDuration > 0f && selfGrenadeTimer < 0f)
            {
                if (charge >= 1f)
                {
                    traverse.Field("selfGrenadeTimer").SetValue(0f);
                    var selfGrenadeExplodeInterval = grenadeDataField.Field("selfGrenadeExplodeInterval").GetValue<float>();
                    traverse.Field("selfGrenadeExplosionTimer").SetValue(selfGrenadeExplodeInterval);
                    var playerPm = traverse.Field("player").GetValue<Pigeon.Movement.Player>();
                    var livewireIcon = traverse.Field("livewireIcon").GetValue<UnityEngine.Sprite>();
                    playerPm.UpdateStackDisplay(typeof(UpgradeProperty_VoltaicGrenade_Livewire), TextBlocks.GetString("Livewire", 0), livewireIcon, 1, selfGrenadeDuration);
                    var currentCharge = charge;
                    traverse.Field("cooldownData").Field("charge").SetValue(currentCharge - 1f);
                    traverse.Method("InvokeOnCooldownChanged", currentCharge - 1f).GetValue();
                    SparrohPlugin.Logger.LogInfo($"[Livewire] Activated successfully. New charge: {currentCharge - 1f}");
                    __result = true;
                    return false;
                }
                else
                {
                    SparrohPlugin.Logger.LogInfo($"[Livewire] Failed: insufficient charge");
                    __result = false;
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in LivewireVoltaicGrenade_OverrideActivate_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

[HarmonyPatch(typeof(Player), "TryThrow")]
public class Player_TryThrow_Patch
{
    static bool Prefix(Player __instance)
    {
        if (!SparrohPlugin.EnableLivewireFix.Value) return true;

        try
        {
            var throwableGear = __instance.ThrowableGear as VoltaicGrenade;
            if (throwableGear != null)
            {
                var traverse = Traverse.Create(throwableGear);
                var grenadeDataField = traverse.Field("grenadeData");
                var selfGrenadeDuration = grenadeDataField.Field("selfGrenadeDuration").GetValue<float>();
                if (selfGrenadeDuration <= 0f) return true;
                var selfGrenadeTimer = traverse.Field("selfGrenadeTimer").GetValue<float>();
                if (selfGrenadeTimer < 0f)
                {
                    var charge = traverse.Field("cooldownData").Field("charge").GetValue<float>();
                    if (charge >= 1f)
                    {
                        throwableGear.OverrideActivate();
                        var cooldownData = traverse.Field("cooldownData").GetValue<CooldownData>();
                        __instance.StartCoroutine(RechargeVoltaicGrenade(throwableGear, cooldownData.rechargeDuration));
                        var rechargeUI = __instance.PlayerLook.GetRechargeUI((IActivatedAbility) throwableGear);
                        if (rechargeUI != null)
                            rechargeUI.gameObject.SetActive(true);
                        return false;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in Player_TryThrow_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }

    static IEnumerator RechargeVoltaicGrenade(VoltaicGrenade grenade, float duration)
    {
        float time = 0f;
        var traverse = Traverse.Create(grenade);
        while (time < duration)
        {
            time += Time.deltaTime;
            float charge = Mathf.Min(time / duration, 1f);
            traverse.Field("cooldownData").Field("charge").SetValue(charge);
            traverse.Method("InvokeOnCooldownChanged", charge).GetValue();
            yield return null;
        }
    }
}

[HarmonyPatch(typeof(Throwable), "Fire")]
public class Throwable_Fire_Patch
{
    static bool Prefix(Throwable __instance)
    {
        if (!SparrohPlugin.EnableLivewireFix.Value) return true;

        try
        {
            if (__instance is VoltaicGrenade voltaicGrenade)
            {
                var grenadeDataField = Traverse.Create(__instance).Field("grenadeData");
                var selfGrenadeDuration = grenadeDataField.Field("selfGrenadeDuration").GetValue<float>();
                if (selfGrenadeDuration <= 0f) return true;
                var selfGrenadeTimer = Traverse.Create(__instance).Field("selfGrenadeTimer").GetValue<float>();
                if (selfGrenadeTimer >= 0f)
                {
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in Throwable_Fire_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

[HarmonyPatch(typeof(Throwable))]
[HarmonyPatch("get_CanEquipWhenUncharged")]
public class Throwable_CanEquipWhenUncharged_Patch
{
    static void Postfix(ref bool __result, Throwable __instance)
    {
        if (!SparrohPlugin.EnableLivewireFix.Value) return;

        try
        {
            if (__instance is VoltaicGrenade voltaicGrenade)
            {
                var grenadeDataField = Traverse.Create(__instance).Field("grenadeData");
                var selfGrenadeDuration = grenadeDataField.Field("selfGrenadeDuration").GetValue<float>();
                if (selfGrenadeDuration > 0f)
                {
                    __result = true;
                }
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in Throwable_CanEquipWhenUncharged_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

[HarmonyPatch(typeof(AbilityRechargeUI), "OnCooldownChanged")]
public class AbilityRechargeUI_OnCooldownChanged_Patch
{
    static void Postfix(AbilityRechargeUI __instance, float charge)
    {
        try
        {
            if (__instance.Ability is VoltaicGrenade)
            {
                __instance.gameObject.SetActive(true);
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in AbilityRechargeUI_OnCooldownChanged_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

[HarmonyPatch(typeof(AbilityRechargeUI), "OnCooldownChanged")]
public class AbilityRechargeUI_OnCooldownChanged_Livewire_Patch
{
    static void Postfix(AbilityRechargeUI __instance, float charge)
    {
        try
        {
            if (SparrohPlugin.EnableLivewireFix.Value && __instance.Ability.GetType().Name == "VoltaicGrenade")
            {
                __instance.gameObject.SetActive(true);
                if (PlayerLook.Instance.GetRechargeUI(__instance.Ability) == null)
                {
                    PlayerLook.Instance.AddRechargeUI(__instance);
                }
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in AbilityRechargeUI_OnCooldownChanged_Livewire_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

[HarmonyPatch(typeof(AbilityRechargeUI), "Setup")]
public class AbilityRechargeUI_Setup_Patch
{
    static void Postfix(AbilityRechargeUI __instance, IActivatedAbility ability, Vector2 position, AbilityRechargeUI prefab, int priority)
    {
        try
        {
            if (ability is VoltaicGrenade)
            {
                __instance.gameObject.SetActive(true);
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in AbilityRechargeUI_Setup_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

[HarmonyPatch(typeof(AbilityRechargeUI), "Setup")]
public class AbilityRechargeUI_Setup_Livewire_Patch
{
    static void Postfix(AbilityRechargeUI __instance, IActivatedAbility ability, Vector2 position, AbilityRechargeUI prefab, int priority)
    {
        try
        {
            if (SparrohPlugin.EnableLivewireFix.Value && ability.GetType().Name == "VoltaicGrenade")
            {
                __instance.gameObject.SetActive(true);
                if (PlayerLook.Instance.GetRechargeUI(ability) == null)
                {
                    PlayerLook.Instance.AddRechargeUI(__instance);
                }
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in AbilityRechargeUI_Setup_Livewire_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

[HarmonyPatch(typeof(Throwable), "DisableHUD")]
public class Throwable_DisableHUD_Livewire_Patch
{
    static void Postfix(Throwable __instance)
    {
        try
        {
            if (SparrohPlugin.EnableLivewireFix.Value && __instance is VoltaicGrenade)
            {
                var rechargeUI = PlayerLook.Instance.GetRechargeUI((IActivatedAbility) __instance);
                if (rechargeUI != null)
                {
                    rechargeUI.gameObject.SetActive(true);
                }
                else
                {
                }
            }
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[LivewireFix] Error in Throwable_DisableHUD_Livewire_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

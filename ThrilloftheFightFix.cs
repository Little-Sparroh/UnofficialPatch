using HarmonyLib;
using Pigeon.Movement;
using System.Reflection;

[HarmonyPatch(typeof(Character), "GetUtilAbility")]
public class Character_GetUtilAbility_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(Character __instance, ref IActivatedAbility __result)
    {
        if (!SparrohPlugin.EnableThrilloftheFightFix.Value) return true;

        try
        {
            if (__instance.Index == 3)
            {
                if (Player.LocalPlayer.Gear[2] is Wingsuit wingsuit)
                {
                    __result = (IActivatedAbility)wingsuit.RocketSalvoCooldown;
                }
                else
                {
                    var gear = Player.LocalPlayer.Gear[2];
                    __result = gear as IActivatedAbility;
                }
            }
            else
            {
                var gear = Player.LocalPlayer.Gear[2];
                __result = gear as IActivatedAbility;
            }
            return false;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[ThrilloftheFightFix] Error in Character_GetUtilAbility_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

[HarmonyPatch(typeof(Character), "GetMovementAbility")]
public class Character_GetMovementAbility_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(Character __instance, ref IActivatedAbility __result)
    {
        if (!SparrohPlugin.EnableThrilloftheFightFix.Value) return true;

        try
        {
            switch (__instance.Index)
            {
                case 0:
                    __result = (IActivatedAbility)((AirDashUpgrade)__instance.DefaultUpgrade).Cooldown;
                    break;
                case 1:
                    __result = (IActivatedAbility)((NoseDiveUpgrade)__instance.DefaultUpgrade).Cooldown;
                    break;
                case 2:
                    __result = (IActivatedAbility)((JetpackUpgrade)__instance.DefaultUpgrade).Cooldown;
                    break;
                case 3:
                    var gear = Player.LocalPlayer.Gear[2];
                    __result = gear as IActivatedAbility;
                    break;
                default:
                    __result = null;
                    break;
            }
            return false;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[ThrilloftheFightFix] Error in Character_GetMovementAbility_Patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

[HarmonyPatch(typeof(WideGun), "GetMostChargedAbility")]
public class WideGun_GetMostChargedAbility_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(WideGun __instance, out IActivatedAbility leastCharged, ref IActivatedAbility __result)
    {
        if (!SparrohPlugin.EnableThrilloftheFightFix.Value)
        {
            leastCharged = default;
            return true;
        }

        try
        {
            var field = typeof(WideGun).GetField("player", BindingFlags.NonPublic | BindingFlags.Instance);
            var player = field.GetValue(__instance) as Player;
            IActivatedAbility throwableGear = (IActivatedAbility)player.ThrowableGear;
            float num1 = throwableGear.CooldownData.charge;
            if ((double)num1 >= 1.0)
                num1 = 0.0f;
            IActivatedAbility utilAbility = player.Character.GetUtilAbility();
            float num2 = float.MaxValue;
            if (utilAbility != null)
            {
                num2 = utilAbility.CooldownData.charge;
                if ((double)num2 >= 1.0)
                    num2 = 0.0f;
            }
            IActivatedAbility movementAbility = player.Character.GetMovementAbility();
            float num3 = movementAbility.CooldownData.charge;
            if ((double)num3 >= 1.0)
                num3 = 0.0f;
            leastCharged = (double)num1 >= (double)num2 ? ((double)num2 < (double)num3 ? utilAbility : movementAbility) : ((double)num1 < (double)num3 ? throwableGear : movementAbility);
            __result = (double)num1 <= (double)num2 ? ((double)num2 <= (double)num3 ? movementAbility : utilAbility) : ((double)num1 <= (double)num3 ? movementAbility : throwableGear);
            return false;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[ThrilloftheFightFix] Error in WideGun_GetMostChargedAbility_Patch: {ex.Message}\n{ex.StackTrace}");
            leastCharged = default;
            return true;
        }
    }
}

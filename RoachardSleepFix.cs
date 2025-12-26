using System;
using HarmonyLib;
using System.Collections;
using UnityEngine;

public class RoachardSleepFix
{
    public static bool SleepState_OnEnter_Prefix(object __instance, global::AI ai)
    {
        if (!SparrohPlugin.EnableRoachardSleepFix.Value) return true;

        try
        {
            var traverse = Traverse.Create(__instance);
            var sleepEffectPrefab = traverse.Field<BurstEffect>("SleepEffectPrefab").Value;
            BurstEffect effect = BurstEffect.InitializeObjectPosition(sleepEffectPrefab, new Vector3(), Quaternion.identity);

            traverse.Field<BurstEffect>("sleepEffect").Value = effect;

            var snoringSound = traverse.Field("SnoringSound").GetValue();
            var postMethod = snoringSound.GetType().GetMethod("Post", new Type[] { typeof(GameObject) });
            postMethod.Invoke(snoringSound, new object[] { ai.gameObject });

            var head = traverse.Field<Transform>("Head").Value;

            ai.StartCoroutine(SetParentDelayed(effect.transform, head));

            return false;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[RoachardSleepFix] Error in SleepState_OnEnter_Prefix: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }

    static IEnumerator SetParentDelayed(Transform child, Transform parent)
    {
        yield return null;
        child.SetParent(parent, false);
    }
}

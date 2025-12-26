using System;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Pigeon.Movement;

[HarmonyPatch(typeof(GlobblerBullet), "Detonate")]
public static class GlobblerBullet_Detonate_Patch
{
    public static bool Prefix(GlobblerBullet __instance)
    {
        if (!SparrohPlugin.EnableGlobblerFriendFireFix.Value) return true;

        try
        {
            var traverse = Traverse.Create(__instance);
            Vector3 positionNext = traverse.Field("positionNext").GetValue<Vector3>();
            var explosionSound = traverse.Field("explosionSound").GetValue<AK.Wwise.Event>();
            var explosionShake = traverse.Property("ExplosionShake").GetValue<float>();
            var explosionVisualSizeMultiplier = traverse.Field("explosionVisualSizeMultiplier").GetValue<float>();
            var dataObj = traverse.Field("data").GetValue();
            var dataType = dataObj.GetType();
            var targetCollisionMask = (int)dataType.GetField("targetCollisionMask").GetValue(dataObj);
            var force = (float)dataType.GetField("force").GetValue(dataObj);
            var damage = (float)dataType.GetField("damage").GetValue(dataObj);
            var damageEffect = (EffectType)dataType.GetField("damageEffect").GetValue(dataObj);
            var damageEffectAmount = (float)dataType.GetField("damageEffectAmount").GetValue(dataObj);
            var damageFlags = (DamageFlags)dataType.GetField("damageFlags").GetValue(dataObj);

            IDamageSource.TargetEnumerator targetEnumerator = default(IDamageSource.TargetEnumerator);
            try
            {
                int collisionMask = (!__instance.Flags.OnlyDamageLocalPlayer()) ?
                    (((targetCollisionMask & 8) != 0) ? (targetCollisionMask | 0x400) : targetCollisionMask) : 1024;

                if (targetEnumerator.GetTargetsInSphere(positionNext, force, collisionMask, TargetType.NonPlayer))
                {
                    DamageData damageData = new DamageData(damage, damageEffect, damageEffectAmount, damageFlags | DamageFlags.AOE);
                    while (targetEnumerator.MoveNext())
                    {
                        if (targetEnumerator.Current == Player.LocalPlayer)
                        {
                            damageData.effectAmount *= __instance.SelfEffectMultiplier;
                        }
                        IDamageSource.DamageTarget(__instance, targetEnumerator.Current, damageData, targetEnumerator.Current.GetHealthbarPosition(), null);
                    }
                }
            }
            finally
            {
                targetEnumerator.Dispose();
            }

            var source = (Globbler)__instance.ParentSource;
            ref var globblerData = ref source.GlobblerData;
            if (globblerData.acidPuddleDuration > 0f)
            {
                GameManager.Instance.SpawnAcidPuddle_Rpc(source, positionNext, globblerData.acidPuddleDuration, TargetType.NonPlayer, globblerData.acidPuddleSize);
            }

            if (__instance.Flags.OnlyDamageLocalPlayer())
            {
                if (explosionSound.Id == 0)
                {
                    GameManager.Instance.SpawnExplosionVisual(positionNext, force * explosionVisualSizeMultiplier, damageEffect);
                }
                else
                {
                    GameManager.Instance.SpawnExplosionVisual(positionNext, force * explosionVisualSizeMultiplier, damageEffect, explosionSound.Id, Mathf.InverseLerp(0.9f, 3f, force));
                }
                return false;
            }

            if (explosionSound.Id == 0)
            {
                GameManager.Instance.SpawnExplosionVisualObserverSeeThrough_Rpc(positionNext, force * explosionVisualSizeMultiplier, damageEffect, (uint)NetworkManager.Singleton.LocalClientId);
            }
            else
            {
                GameManager.Instance.SpawnExplosionVisual_Rpc(positionNext, force * explosionVisualSizeMultiplier, damageEffect, explosionSound.Id, Mathf.InverseLerp(0.9f, 3f, force), NetworkManager.Singleton.LocalClientId);
            }

            IDamageSource.ApplyExplosionScreenshake(ref positionNext, force, explosionShake);

            return false;
        }
        catch (Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[GlobblerFriendFireFix] Error in Detonate patch: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

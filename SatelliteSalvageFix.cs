using HarmonyLib;
using Pigeon.UI;
using UnityEngine;

[HarmonyPatch(typeof(SatelliteDecommissioner), "GetLaserTargetRotation")]
public static class SatelliteDecommissioner_GetLaserTargetRotation_Patch
{
    [HarmonyPrefix]
    public static bool Prefix(SatelliteDecommissioner __instance, int masterIndex, ref Quaternion __result)
    {
        if (!SparrohPlugin.EnableSatelliteSalvageFix.Value) return true;

        var random = new Pigeon.Math.Random(MissionManager.MissionSeed + masterIndex);
        float randomY = random.NextFloat(0f, 360f);
        float randomX = random.NextFloat(270f, 360f);
        __result = Quaternion.Euler(randomX, randomY, 0f);
        return false;
    }
}

[HarmonyPatch(typeof(DecommissionerControllerWindow), "UpdateDiskMarker")]
public static class DecommissionerControllerWindow_UpdateDiskMarker_Patch
{
    [HarmonyPostfix]
    public static void Postfix(DecommissionerControllerWindow __instance)
    {
        if (!SparrohPlugin.EnableSatelliteSalvageFix.Value) return;

        var traverse = Traverse.Create(__instance);
        var diskContainer = traverse.Field<RectTransform>("diskContainer").Value;
        var targetMarker = traverse.Field<DotMatrix>("targetMarker").Value;
        var decom = traverse.Field<SatelliteDecommissioner>("Decommissioner").Value;
        var interactable = traverse.Field<DecommissionerControllerInteractable>("Interactable").Value;

        if (decom == null || interactable == null || diskContainer == null || targetMarker == null)
            return;

        Quaternion laserTargetRotation = decom.GetLaserTargetRotation(interactable.MasterDecomIndex);
        Vector3 euler = laserTargetRotation.eulerAngles;
        float targetY = euler.y;
        float targetX = euler.x;
        if (targetX < 270f) targetX = 360f;
        Vector2 size = diskContainer.rect.size;
        targetMarker.rectTransform.anchoredPosition = new Vector2(targetY / 360f * size.x, Mathf.InverseLerp(270f, 360f, targetX) * size.y);
    }
}

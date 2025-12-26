using UnityEngine.AI;

public class SetDestinationFix
{
    public static bool SetDestinationPrefix(NavMeshAgent __instance, UnityEngine.Vector3 target)
    {
        try
        {
            if (!__instance.isActiveAndEnabled || !__instance.isOnNavMesh)
            {
                return false;
            }
            return true;
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[SetDestinationFix] Error in SetDestinationPrefix: {ex.Message}\n{ex.StackTrace}");
            return true;
        }
    }
}

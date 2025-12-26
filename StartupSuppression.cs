using HarmonyLib;
using UnityEngine;
using Unity.Netcode;
using System;

public class FilteredLogHandler : ILogHandler
{
    private ILogHandler originalHandler;

    public FilteredLogHandler(ILogHandler original)
    {
        originalHandler = original;
    }

    public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
    {
        string message = string.Format(format, args);
        if (ShouldSuppress(message))
            return;
        originalHandler.LogFormat(logType, context, format, args);
    }

    public void LogException(Exception exception, UnityEngine.Object context)
    {
        string message = exception?.ToString() ?? "";
        if (ShouldSuppress(message))
            return;
        originalHandler.LogException(exception, context);
    }

    private bool ShouldSuppress(string message)
    {
        return message.Contains("missing") || message.Contains("Missing") || message.Contains("Convex Mesh") ||
               message.Contains("NetworkPrefab") || message.Contains("Removing invalid prefabs") ||
               message.Contains("Post Event failed") || message.Contains("render texture") || message.Contains("Event System");
    }
}

[HarmonyPatch(typeof(NetworkManager), "Awake")]
public class NetworkManager_Awake_Patch
{
    [HarmonyPostfix]
    public static void Postfix(NetworkManager __instance)
    {
        if (!SparrohPlugin.EnableStartupSuppression.Value) return;

        try
        {
            var prefabs = __instance.NetworkConfig.Prefabs.Prefabs;
            foreach (var networkPrefab in prefabs)
            {
                if (networkPrefab.Prefab != null && !networkPrefab.Prefab.GetComponent<NetworkObject>())
                {
                    networkPrefab.Prefab.AddComponent<NetworkObject>();
                }
            }
        }
        catch (System.Exception ex)
        {
            SparrohPlugin.Logger.LogError($"[StartupSuppression] Error in NetworkManager_Awake_Patch: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

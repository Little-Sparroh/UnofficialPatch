using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using BepInEx.Configuration;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[MycoMod(null, ModFlags.IsClientSide)]
public class SparrohPlugin : BaseUnityPlugin
{
    public const string PluginGUID = "sparroh.unofficialpatch";
    public const string PluginName = "UnofficialPatch";
    public const string PluginVersion = "1.1.1";

    internal static new ManualLogSource Logger;

    public static ConfigFile Config { get; private set; }
    public static ConfigEntry<bool> EnableGlobblerFriendFireFix { get; private set; }
    public static ConfigEntry<bool> EnableLivewireFix { get; private set; }
    public static ConfigEntry<bool> EnablePressureCookerFix { get; private set; }
    public static ConfigEntry<bool> EnablePrismDetailsFix { get; private set; }
    public static ConfigEntry<bool> EnableCraniusDialogueFix { get; private set; }
    public static ConfigEntry<bool> EnableDMLRBatteryFix { get; private set; }
    public static ConfigEntry<bool> EnableElementalCocktailFix { get; private set; }
    public static ConfigEntry<bool> EnableRoachardSleepFix { get; private set; }
    public static ConfigEntry<bool> EnableSetDestinationFix { get; private set; }
    public static ConfigEntry<bool> EnableStartupSuppression { get; private set; }
    public static ConfigEntry<bool> EnableThrilloftheFightFix { get; private set; }
    public static ConfigEntry<bool> EnableSelfDestructFix { get; private set; }
    public static ConfigEntry<bool> EnableAutoSprintFix { get; private set; }
    public static ConfigEntry<bool> EnableCyclerDestructionFix { get; private set; }
    public static ConfigEntry<bool> EnableHoverDirectiveFix { get; private set; }
    public static ConfigEntry<bool> EnableImproveReplicationFix { get; private set; }
    public static ConfigEntry<bool> EnableHoverLobbyModifierFix { get; private set; }
    public static ConfigEntry<bool> EnableLookRotationFix { get; private set; }
    public static ConfigEntry<bool> EnableTailwindFix { get; private set; }
    public static ConfigEntry<bool> EnableLobbyStatusFix { get; private set; }
    public static ConfigEntry<bool> EnableUnicodeFix { get; private set; }
    public static ConfigEntry<bool> EnableSatelliteSalvageFix { get; private set; }


    private void Awake()
    {
        Logger = base.Logger;
        Config = base.Config;

        EnableGlobblerFriendFireFix = Config.Bind("Modules", "Enable Globbler Friend Fire Fix", false, "Enable/disable the Globbler friend fire fix module.");
        EnableLivewireFix = Config.Bind("Modules", "Enable Livewire Fix", true, "Enable/disable the Livewire fix module.");
        EnablePressureCookerFix = Config.Bind("Modules", "Enable Pressure Cooker Fix", true, "Enable/disable the Pressure Cooker fix module.");
        GlobblerPatches.IsEnabled = EnablePressureCookerFix.Value;
        EnablePrismDetailsFix = Config.Bind("Modules", "Enable Prism Details Fix", true, "Enable/disable the Prism Details fix module.");
        EnableCraniusDialogueFix = Config.Bind("Modules", "Enable Cranius Dialogue Fix", true, "Enable/disable the Cranius Dialogue fix module.");
        EnableDMLRBatteryFix = Config.Bind("Modules", "Enable DMLR Battery Fix", true, "Enable/disable the DMLR Battery fix module.");
        EnableElementalCocktailFix = Config.Bind("Modules", "Enable Elemental Cocktail Fix", true, "Enable/disable the Elemental Cocktail fix module.");
        EnableRoachardSleepFix = Config.Bind("Modules", "Enable Roachard Sleep Fix", true, "Enable/disable the Roachard Sleep fix module.");
        EnableSetDestinationFix = Config.Bind("Modules", "Enable Set Destination Fix", true, "Enable/disable the Set Destination fix module.");
        EnableStartupSuppression = Config.Bind("Modules", "Enable Startup Suppression", true, "Enable/disable the Startup Suppression module.");
        EnableThrilloftheFightFix = Config.Bind("Modules", "Enable Thrill of the Fight Fix", true, "Enable/disable the Thrill of the Fight fix module.");
        EnableSelfDestructFix = Config.Bind("Modules", "Enable Self Destruct Fix", true, "Enable/disable the Self Destruct fix module.");
        EnableAutoSprintFix = Config.Bind("Modules", "Enable Auto Sprint Fix", true, "Enable/disable the Auto Sprint fix module.");
        EnableCyclerDestructionFix = Config.Bind("Modules", "Enable Cycler Destruction Fix", true, "Enable/disable the Cycler Destruction fix module.");
        EnableHoverDirectiveFix = Config.Bind("Modules", "Enable Hover Directive Fix", true, "Enable/disable the Hover Directive fix module.");
        EnableImproveReplicationFix = Config.Bind("Modules", "Enable Improve Replication Fix", true, "Enable/disable the Improve Replication fix module.");
        EnableHoverLobbyModifierFix = Config.Bind("Modules", "Enable Hover Lobby Modifier Fix", true, "Enable/disable the Hover Lobby Modifier fix module.");
        EnableLookRotationFix = Config.Bind("Modules", "Enable Look Rotation Fix", true, "Enable/disable the Look Rotation fix module.");
        EnableTailwindFix = Config.Bind("Modules", "Enable Tailwind Fix", true, "Enable/disable the Tailwind fix module.");
        EnableLobbyStatusFix = Config.Bind("Modules", "Enable Lobby Status Fix", true, "Enable/disable the Lobby Status fix module.");
        EnableUnicodeFix = Config.Bind("Modules", "Enable Unicode Fix", true, "Enable/disable the Unicode fix module.");
        EnableSatelliteSalvageFix = Config.Bind("Modules", "Enable Satellite Salvage Fix", true, "Enable/disable the Satellite Salvage fix module.");

        if (EnableStartupSuppression.Value)
        {
            Debug.logger.logHandler = new FilteredLogHandler(Debug.logger.logHandler);
        }

        var harmony = new Harmony(PluginGUID);

        harmony.PatchAll();
        harmony.PatchAll(typeof(GlobblerPatches));

        if (EnableRoachardSleepFix.Value)
        {
            var sleepStateType = typeof(Roachard).GetNestedType("SleepState", BindingFlags.NonPublic);
            var onEnterMethod = AccessTools.Method(sleepStateType, "OnEnter");
            harmony.Patch(onEnterMethod, new HarmonyMethod(typeof(RoachardSleepFix).GetMethod("SleepState_OnEnter_Prefix", BindingFlags.Public | BindingFlags.Static)));
        }

        if (EnableSetDestinationFix.Value)
        {
            var setDestinationMethod = AccessTools.Method(typeof(NavMeshAgent), "SetDestination", new[] { typeof(UnityEngine.Vector3) });
            harmony.Patch(setDestinationMethod, new HarmonyMethod(typeof(SetDestinationFix).GetMethod("SetDestinationPrefix", BindingFlags.Public | BindingFlags.Static)));
        }

        if (EnableHoverDirectiveFix.Value)
        {
            HoverDirectiveFix.ApplyPatches(harmony);
        }

        if (EnableImproveReplicationFix.Value)
        {
            ImproveReplicationFix.ApplyPatches(harmony);
        }

        if (EnableHoverLobbyModifierFix.Value)
        {
            HoverLobbyModifierFix.ApplyPatches(harmony);
        }

        if (EnableLookRotationFix.Value)
        {
            LookRotationFix.ApplyPatches(harmony);
        }

        if (EnableTailwindFix.Value)
        {
            TailwindFix.ApplyPatches(harmony);
        }

        if (EnableLobbyStatusFix.Value)
        {
            LobbyStatusFix.ApplyPatches(harmony);
        }

        if (EnableUnicodeFix.Value)
        {
            UnicodeFix.ApplyPatches(harmony);
        }

        Logger.LogInfo($"{PluginName} loaded successfully.");
    }
}

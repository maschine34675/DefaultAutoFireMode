using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using DefaultAutoFireMode.Patches;
#if SPT50
using BepInEx.Unity.IL2CPP;
#endif

namespace DefaultAutoFireMode
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
#if SPT50
    [BepInDependency("com.sptushonka.core", ">=5.0.0")]
    public class Plugin : BasePlugin
#else
    public class Plugin : BaseUnityPlugin
#endif
    {
        public const string PluginGuid = "com.maschine.DefaultAutoFireMode";
        public const string PluginName = "maschine-DefaultAutoFireMode";
        public const string PluginVersion = "3.0.0";

#if SPT50
        public static new ManualLogSource Log;
#else
        public static ManualLogSource Log;
#endif
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<bool> DebugLog;

#if SPT50
        public override void Load()
        {
            Log = base.Log;
#else
        private void Awake()
        {
            Log = Logger;
#endif

            Enabled = Config.Bind("General", "Enabled", true,
                "Switch to automatic fire mode when drawing a weapon that supports it.");
            DebugLog = Config.Bind("General", "DebugLog", false,
                "Log fire mode switches to the BepInEx console.");

            new ForceAutoFireModeOnDrawPatch().Enable();
            new ForceAutoFireModeOnWeapInPatch().Enable();

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
        }
    }
}

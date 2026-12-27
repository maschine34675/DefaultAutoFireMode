using EFT;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using System.Reflection;

namespace DefaultAutoFireMode.Patches
{
    internal class ForceAutoFireModeOnWeapInPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
#pragma warning disable SPT0003
            return AccessTools.Method(typeof(Player.FirearmController),
                nameof(Player.FirearmController.IEventsConsumerOnWeapIn));
#pragma warning restore SPT0003
        }

        [PatchPostfix]
        static void Postfix(Player.FirearmController __instance)
        {
            FireModeUtil.TryApplyAutoFireMode(__instance, "OnWeapIn");
        }
    }
}

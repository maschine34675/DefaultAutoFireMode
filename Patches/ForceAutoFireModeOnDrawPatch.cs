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
    internal class ForceAutoFireModeOnDrawPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player.FirearmController),
                nameof(Player.FirearmController.SetAnimatorValues));
        }

        [PatchPostfix]
        static void Postfix(Player.FirearmController __instance)
        {
            FireModeUtil.TryApplyAutoFireMode(__instance, "OnDrawInit");
        }
    }
}

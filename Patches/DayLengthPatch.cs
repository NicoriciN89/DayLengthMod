using HarmonyLib;
using Il2Cpp;

namespace DayLengthMod.Patches
{
    /// <summary>
    /// Patches TimeOfDay.GetDayLengthScale() to return the user-configured
    /// multiplier, allowing values beyond the vanilla Custom mode cap of 4x.
    /// Only active in Custom experience mode — all other modes are untouched.
    /// </summary>
    [HarmonyPatch(typeof(TimeOfDay), nameof(TimeOfDay.GetDayLengthScale))]
    internal static class DayLengthScalePatch
    {
        [HarmonyPostfix]
        private static void Postfix(ref float __result)
        {
            if (ExperienceModeManager.GetCurrentExperienceModeType() != ExperienceModeType.Custom) return;

            __result = Settings.options.DayLengthMultiplier;
        }
    }
}

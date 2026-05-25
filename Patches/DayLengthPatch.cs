using HarmonyLib;
using Il2Cpp;

namespace DayLengthMod.Patches
{
    /// <summary>
    /// Patches TimeOfDay.GetDayLengthScale() to return the user-configured
    /// multiplier, allowing values beyond the vanilla Custom mode cap of 4x.
    /// </summary>
    [HarmonyPatch(typeof(TimeOfDay), nameof(TimeOfDay.GetDayLengthScale))]
    internal static class DayLengthScalePatch
    {
        [HarmonyPostfix]
        private static void Postfix(ref float __result)
        {
            __result = Settings.options.DayLengthMultiplier;
        }
    }
}

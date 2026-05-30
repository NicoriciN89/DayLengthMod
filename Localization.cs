using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace DayLengthMod
{
    internal static class LocalizationManager
    {
        private static Dictionary<string, Dictionary<string, string>> _data;

        private static Dictionary<string, Dictionary<string, string>> Data =>
            _data ?? (_data = Load());

        internal static void Reload() => _data = null;

        private const string EmbeddedResource = "DayLengthMod.localization.json";

        private static Dictionary<string, Dictionary<string, string>> Load()
        {
            // 1. Пользовательский оверрайд: UserData/DayLengthMod/localization.json
            string dllDir   = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
            string userPath = Path.Combine(
                Path.GetDirectoryName(dllDir) ?? dllDir,
                "UserData", "DayLengthMod", "localization.json");

            if (File.Exists(userPath))
            {
                var fromFile = TryLoadJson(File.ReadAllText(userPath, Encoding.UTF8));
                if (fromFile != null)
                {
                    MelonLogger.Msg($"[DayLengthMod] Localization override loaded: {userPath}");
                    return fromFile;
                }
            }

            // 2. Встроенный ресурс внутри DLL
            var asm    = Assembly.GetExecutingAssembly();
            var stream = asm.GetManifestResourceStream(EmbeddedResource);
            if (stream != null)
            {
                using var reader = new StreamReader(stream, Encoding.UTF8);
                var fromEmbedded = TryLoadJson(reader.ReadToEnd());
                if (fromEmbedded != null) return fromEmbedded;
            }
            else
            {
                MelonLogger.Warning($"[DayLengthMod] Embedded resource '{EmbeddedResource}' not found — using English fallback.");
            }

            return Fallback;
        }

        private static Dictionary<string, Dictionary<string, string>> TryLoadJson(string json)
        {
            try   { return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json); }
            catch (Exception ex) { MelonLogger.Warning($"[DayLengthMod] Localization JSON parse error: {ex.Message}"); return null; }
        }

        internal static string Get(string key)
        {
            string lang = Localization.Language ?? "English";
            var data = Data;
            if (data.TryGetValue(lang,      out var dict) && dict.TryGetValue(key, out string val))   return val;
            if (data.TryGetValue("English", out var en)   && en.TryGetValue(key,   out string enVal)) return enVal;
            return key;
        }

        private static readonly Dictionary<string, Dictionary<string, string>> Fallback = new()
        {
            ["English"] = new()
            {
                ["DL.SECTION"]       = "Day Length",
                ["DL.MULTIPLIER"]    = "Day Length Multiplier",
                ["DL.DESC_MULTIPLIER"] =
                    "Scales the in-game day length beyond the vanilla Custom mode cap.\n\n" +
                    "4x = vanilla maximum (Custom mode cap)\n" +
                    "10x = near-endless daylight\n\n" +
                    "Only applies in Custom experience mode.",
            }
        };
    }

    [HarmonyPatch(typeof(Localization), nameof(Localization.Get))]
    internal static class Patch_LocalizationGet
    {
        static void Postfix(string __0, ref string __result)
        {
            if (__0 == null || !__0.StartsWith("DL.")) return;
            __result = LocalizationManager.Get(__0);
        }
    }

    [HarmonyPatch]
    internal static class Patch_DescriptionText
    {
        static System.Reflection.MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("ModSettings.DescriptionHolder");
            if (type == null) return null;
            return AccessTools.PropertyGetter(type, "Text");
        }

        static void Postfix(ref string __result)
        {
            if (__result == null || !__result.StartsWith("DL.")) return;
            __result = LocalizationManager.Get(__result);
        }
    }
}

using ModSettings;

namespace DayLengthMod
{
    internal class DayLengthSettings : JsonModSettings
    {
        [Section("DL.SECTION", Localize = true)]

        [Name("DL.MULTIPLIER", Localize = true)]
        [Description("DL.DESC_MULTIPLIER", Localize = true)]
        [Slider(4f, 10f, 13, NumberFormat = "{0:0.0}x")]
        public float DayLengthMultiplier = 4f;
    }

    internal static class Settings
    {
        internal static DayLengthSettings options = new DayLengthSettings();

        public static void OnLoad()
        {
            options = new DayLengthSettings();
            options.AddToModSettings("Day Length");
        }
    }
}

using MelonLoader;
using ModSettings;

[assembly: MelonInfo(typeof(DayLengthMod.Core), "DayLengthMod", "1.0.0", "NnicolaeN",
    "https://github.com/NnicolaeN/DayLengthMod")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 255, 165, 0)]

namespace DayLengthMod
{
    public class Core : MelonMod
    {
        public const string Version = "1.0.0";

        internal static MelonLogger.Instance Log;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
            Settings.OnLoad();
            Log.Msg($"DayLengthMod v{Version} загружен. Множитель дня: {Settings.options.DayLengthMultiplier}x");
        }
    }
}

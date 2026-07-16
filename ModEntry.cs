using HarmonyLib;

namespace SimpleTransistors
{
    public class ModEntry : IModApi
    {
        public const string HarmonyId = "com.botikacode.simpletransistors";

        public void InitMod(Mod _modInstance)
        {
            var harmony = new Harmony(HarmonyId);
            harmony.PatchAll();
            Log.Out("[SimpleTransistors] loaded correctly");
        }
    }
}
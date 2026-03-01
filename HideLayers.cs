using HarmonyLib;
using UnityEngine;

namespace HideLayers
{
    public class HideLayers : AbstractMod {
        public const string VERSION_NUMBER = "0.1";
        public const string MOD_NAME = "HideLayers";

        public override string getIdentifier() => "artex.HideLayers";
        public override string getName() => "Hide Layers";
        public override string getDescription() => "TODO";
        public override string getVersionNumber() => VERSION_NUMBER;

        public static Harmony Harmony;

        public override void onEnabled() {
            Debug.Log($"{MOD_NAME}: Starting v{VERSION_NUMBER}");

            Harmony = new Harmony(getIdentifier());

            Debug.Log($"{MOD_NAME}: Patching...");
            Harmony.PatchAll();
            Debug.Log($"{MOD_NAME}: Finished patching");
        }

        public override void onDisabled() {
            Debug.Log($"{MOD_NAME}: Stopping");
            if (Harmony == null) return;

            Harmony.UnpatchAll();
            Harmony = null;
        }
    }
}

using HarmonyLib;
using TMPro;
using MTM101BaldAPI;

namespace BBPC.Patches
{
    [ConditionalPatchAlways]
    [HarmonyPatch(typeof(global::TextLocalizer))]
    internal class TextLocalizerPatches
    {
        [HarmonyPatch(typeof(global::TextLocalizer), "Awake")] [HarmonyPostfix]
        private static void TranslateOnAwakeInstead(global::TextLocalizer __instance)
        {
            Start(__instance);
        }
        [HarmonyPatch(typeof(global::TextLocalizer), "Start")] [HarmonyPrefix]
        private static bool PreventLocalizationOnStart()
        {
            return false;
        }
        private static void Start(global::TextLocalizer textLocalizer)
        {
            if (textLocalizer == null) return;
            if (string.IsNullOrEmpty(textLocalizer.key))
            {
                return;
            }
            TMP_Text textBox = Traverse.Create(textLocalizer).Field(nameof(textBox)).GetValue<TMP_Text>();
            if ((!textLocalizer.onlySetIfBlank || textBox.text.Length == 0) && textLocalizer.key != "")
            {
                textLocalizer.GetLocalizedText(textLocalizer.key);
            }
        }
    }
}

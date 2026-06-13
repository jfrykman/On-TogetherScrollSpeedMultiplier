using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine.UI;

namespace ScrollSpeedOverride
{
    [BepInPlugin("com.jfryk.scrollrectmultiplier", "UI Scroll Speed Mod by jfryk", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<float> MenuScrollMultiplier;

        private void Awake()
        {
            MenuScrollMultiplier = Config.Bind(
                "Settings",
                "UiScrollSpeedMultiplier",
                3.0f,
                "Multiplier applied to standard UI menu layouts and scrollable lists."
            );

            // Execute the Harmony patch
            var harmony = new Harmony("com.jfryk.scrollrectmultiplier");
            harmony.PatchAll();

            Logger.LogInfo("UI Scroll Rect multiplier initialized successfully!");
        }
    }

    [HarmonyPatch(typeof(ScrollRect), "OnEnable")]
    public static class ScrollRectUIOverridePatch
    {
        static void Postfix(ScrollRect __instance)
        {
            if (__instance != null)
            {
                __instance.scrollSensitivity *= Plugin.MenuScrollMultiplier.Value;
            }
        }
    }
}
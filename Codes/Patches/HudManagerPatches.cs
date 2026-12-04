using HarmonyLib;
using MovableHUD.Main;
using System;
using UnityEngine;

namespace MovableHUD.Patches
{
    [HarmonyPatch(typeof(HudManager))]
    public class HudManagerPatches
    {
        [HarmonyPatch("Awake")]
        [HarmonyPostfix]
        public static void AwakePostfix(HudManager __instance)
        {
            __instance.gameObject.AddComponent<MovableHUDManager>();

            var i = new GameObject("CustomItemSlotManager").AddComponent<RectTransform>();
            i.localScale = Vector3.one;
            i.SetParent(__instance.transform);
            i.gameObject.AddComponent<CustomItemSlotManager>();

            __instance.inventory.transform.localScale = Vector3.zero;
        }

        [HarmonyPatch("SetItemSelect", new Type[] { typeof(int), typeof(string) })]
        [HarmonyPostfix]
        public static void SetItemSelectPostfix()
        {
            CustomItemSlotManager.Instance?.UpdateSelected();
        }

        [HarmonyPatch("UpdateItemIcon", new Type[] { typeof(int), typeof(Sprite) })]
        [HarmonyPostfix]
        public static void UpdateItemIconPostfix()
        {
            CustomItemSlotManager.Instance?.UpdateImages();
        }
    }
}

using BaldiTexturePacks.Components;
using MTM101BaldAPI;
using UnityEngine;

namespace MovableHUD.Compats
{
    [ConditionalPatchMod("mtm101.rulerp.baldiplus.texturepacks")]
    public class TexturePackCompats
    {
        public static Color GetItemSlotBackgroundColor()
        {
            var i = HardcodedTexturePackReplacements.Instance;
            if (i != null)
            {
                return i.ItemSlotBackgroundColor;
            }
            return Color.white;
        }

        public static Color GetItemSlotHighlightColor()
        {
            var i = HardcodedTexturePackReplacements.Instance;
            if (i != null)
            {
                return i.ItemSlotHighlightColor;
            }
            return Color.red;
        }
    }
}

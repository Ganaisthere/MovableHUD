using HarmonyLib;
using MovableHUD.Compats;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MovableHUD.Main
{
    public class CustomItemSlotManager : MonoBehaviour
    {
        public static CustomItemSlotManager? Instance { get; internal set; }
        public static CoreGameManager? CGM => Singleton<CoreGameManager>.Instance;
        public HudManager HudManager => transform.parent.GetComponent<HudManager>();
        public TMP_Text ItemTitle => HudManager.ReflectionGetVariableAs<TMP_Text>("itemTitle");

        public RawImage[] Backgrounds = new RawImage[0];
        public Image[] ItemIcons = new Image[0];
        public Image[] Overlays = new Image[0];

        internal void Awake()
        {
            if (!transform.parent.TryGetComponent<HudManager>(out _))
            {
                Destroy(this);
                return;
            }
            Instance = this;

            transform.SetSiblingIndex(4);

            Backgrounds = new RawImage[9];
            ItemIcons = new Image[9];
            Overlays = new Image[9];

            for (int i = 0; i < 9; i++)
            {
                RawImage a = new GameObject($"Background_{i}").AddComponent<RawImage>();
                a.transform.SetParent(transform);
                a.transform.localScale = Vector3.one;
                a.rectTransform.anchoredPosition3D = Vector3.zero;
                a.rectTransform.sizeDelta = new Vector2(32f, 32f);
                a.color = Color.white;

                Image b = new GameObject($"ItemIcon_{i}").AddComponent<Image>();
                b.transform.SetParent(a.transform);
                b.transform.localScale = Vector3.one;
                b.rectTransform.anchoredPosition3D = Vector3.zero;
                b.rectTransform.sizeDelta = new Vector2(32f, 32f);
                b.sprite = AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true);

                Image c = new GameObject($"Overlay_{i}").AddComponent<Image>();
                c.transform.SetParent(a.transform);
                c.transform.localScale = Vector3.one;
                c.rectTransform.anchoredPosition3D = new Vector3(1f, 0f, 0f);
                c.rectTransform.sizeDelta = new Vector2(40f, 35f);
                c.sprite = AssetFinder.FindOfTypeWithName<Sprite>("ItemSlot_Dynamic_0", true);

                Backgrounds[i] = a;
                ItemIcons[i] = b;
                Overlays[i] = c;
            }

            var spritesToDarken = HudManager.ReflectionGetVariableAs<Image[]>("spritesToDarken");
            HudManager.ReflectionSetVariable("spritesToDarken", spritesToDarken.AddRangeToArray(Overlays));

            UpdateAction();
        }

        public void Update()
        {
            UpdatePos();
        }

        public void UpdateAction()
        {
            UpdatePos();
            UpdateImages();
            UpdateSelected();
        }

        public void UpdatePos()
        {
            var a = BasePlugin.Instance;
            if (a == null)
            {
                return;
            }
            var max = 4;
            if (CGM != null)
            {
                if (CGM.GetPlayer(0) != null)
                {
                    max = CGM.GetPlayer(0).itm.maxItem;
                }
            }
            var b = a.ItemSlotAlignment;
            var c = a.ItemSlotExtraXPos;
            var d = a.ItemSlotExtraYPos;
            if (b == null || c == null || d == null)
            {
                return;
            }

            RectTransform rectTransform = GetComponent<RectTransform>();
            rectTransform.anchoredPosition3D = Vector3.zero;
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case SixDirectionsOne.TopRight:
                    pivot = new Vector2(1f, 1f);
                    ItemTitle.alignment = TextAlignmentOptions.TopRight;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(-4f, -36f, 0f);
                    break;
                case SixDirectionsOne.BottomRight:
                    pivot = new Vector2(1f, 0f);
                    ItemTitle.alignment = TextAlignmentOptions.BottomRight;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(-4f, 42f, 0f);
                    break;
                case SixDirectionsOne.Bottom:
                    pivot = new Vector2(0.5f, 0f);
                    ItemTitle.alignment = TextAlignmentOptions.Bottom;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(0f, 42f, 0f);
                    break;
                case SixDirectionsOne.BottomLeft:
                    pivot = new Vector2(0f, 0f);
                    ItemTitle.alignment = TextAlignmentOptions.BottomLeft;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(4f, 42f, 0f);
                    break;
                case SixDirectionsOne.TopLeft:
                    pivot = new Vector2(0f, 1f);
                    ItemTitle.alignment = TextAlignmentOptions.TopLeft;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(4f, -36f, 0f);
                    break;
                case SixDirectionsOne.Top:
                    pivot = new Vector2(0.5f, 1f);
                    ItemTitle.alignment = TextAlignmentOptions.Top;
                    ItemTitle.rectTransform.anchoredPosition3D = new Vector3(0f, -36f, 0f);
                    break;
            }
            rectTransform.anchorMax = pivot;
            rectTransform.anchorMin = pivot;
            rectTransform.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);
            ItemTitle.rectTransform.anchorMax = pivot;
            ItemTitle.rectTransform.anchorMin = pivot;
            ItemTitle.rectTransform.pivot = pivot;
            ItemTitle.rectTransform.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);

            for (int i = 0; i <= 9; i++)
            {
                if (i <= Backgrounds.Length - 1)
                {
                    var m = Backgrounds[i];
                    m.rectTransform.anchoredPosition3D = new Vector3(20f + i * 40f, 0f, 0f);
                    if (b.Value == SixDirectionsOne.TopRight || b.Value == SixDirectionsOne.BottomRight)
                    {
                        m.rectTransform.anchoredPosition3D -= new Vector3((max + 1) * 40f, 0f, 0f);
                    }
                    else if (b.Value == SixDirectionsOne.Top || b.Value == SixDirectionsOne.Bottom)
                    {
                        m.rectTransform.anchoredPosition3D -= new Vector3((max + 1) * 20f, 0f, 0f);
                    }
                    if (i <= max)
                    {
                        m.transform.localScale = Vector3.one;
                    }
                    else
                    {
                        m.transform.localScale = Vector3.zero;
                    }
                    if (b.Value == SixDirectionsOne.TopRight || b.Value == SixDirectionsOne.Top || b.Value == SixDirectionsOne.TopLeft)
                    {
                        m.rectTransform.anchoredPosition3D += new Vector3(0f, -22.5f, 0f);
                    }
                    else
                    {
                        m.rectTransform.anchoredPosition3D += new Vector3(0f, 22.5f, 0f);
                    }
                }
            }
        }

        public void UpdateSelected()
        {
            var a = BasePlugin.Instance;
            if (a == null)
            {
                return;
            }
            var seleted = 0;
            var max = 4;
            if (CGM != null)
            {
                if (CGM.GetPlayer(0) != null)
                {
                    seleted = CGM.GetPlayer(0).itm.selectedItem;
                    max = CGM.GetPlayer(0).itm.maxItem;
                }
            }
            var b = a.ItemSlotAlignment;
            if (b == null)
            {
                return;
            }
            var ItemSlot_Dynamic_0 = AssetFinder.FindOfTypeWithName<Sprite>("ItemSlot_Dynamic_0", true);
            var ItemSlot_Dynamic_1 = AssetFinder.FindOfTypeWithName<Sprite>("ItemSlot_Dynamic_1", true);
            var ItemSlot_Dynamic_2 = AssetFinder.FindOfTypeWithName<Sprite>("ItemSlot_Dynamic_2", true);
            for (int i = 0; i < 9; i++)
            {
                if (i <= Backgrounds.Length - 1)
                {
                    var m = Backgrounds[i];
                    if (seleted == i)
                    {
                        m.color = Color.red;
                        if (Other.CLC("mtm101.rulerp.baldiplus.texturepacks"))
                        {
                            m.color = TexturePackCompats.GetItemSlotHighlightColor();
                        }
                    }
                    else
                    {
                        m.color = Color.white;
                        if (Other.CLC("mtm101.rulerp.baldiplus.texturepacks"))
                        {
                            m.color = TexturePackCompats.GetItemSlotBackgroundColor();
                        }
                    }
                }
                if (i <= Overlays.Length - 1)
                {
                    var m = Overlays[i];
                    if (i == 0)
                    {
                        m.sprite = ItemSlot_Dynamic_0;
                    }
                    else if (i > max - 1)
                    {
                        m.sprite = ItemSlot_Dynamic_2;
                    }
                    else
                    {
                        m.sprite = ItemSlot_Dynamic_1;
                    }
                }
            }
        }

        public void UpdateImages()
        {
            var a = BasePlugin.Instance;
            if (a == null)
            {
                return;
            }
            var max = 4;
            if (CGM != null)
            {
                if (CGM.GetPlayer(0) != null)
                {
                    max = CGM.GetPlayer(0).itm.maxItem;
                }
            }
            var b = a.ItemSlotAlignment;
            if (b == null)
            {
                return;
            }
            var itemIcon = HudManager.inventory.ReflectionGetVariableAs<Image[]>("itemIcon");
            var Transparent = AssetFinder.FindOfTypeWithName<Sprite>("Transparent", true);
            for (int i = 0; i < 9; i++)
            {
                if (i <= ItemIcons.Length - 1 && i <= itemIcon.Length - 1 && i <= max)
                {
                    ItemIcons[i].sprite = itemIcon[i].sprite;
                }
                else
                {
                    ItemIcons[i].sprite = Transparent;
                }
            }
        }
    }
}

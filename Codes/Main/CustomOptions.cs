using MTM101BaldAPI.OptionsAPI;
using TMPro;
using UnityEngine;
using MTM101BaldAPI.UI;
using BepInEx.Configuration;
using System.Collections.Generic;

namespace MovableHUD.Main
{
    public class CustomOptions : CustomOptionsCategory
    {
        public sealed class OptionsStorage
        {
            public string name = "IDK";
            public EnumType enumType = EnumType.EightDirections;
            public ConfigEntry<EightDirections>? alignmentED;
            public ConfigEntry<SixDirectionsOne>? alignmentSDO;
            public ConfigEntry<SixDirectionsTwo>? alignmentSDT;
            public ConfigEntry<FourDirectionsOne>? alignmentFDO;
            public ConfigEntry<FourDirectionsTwo>? alignmentFDT;
            public ConfigEntry<TwoDirectionsOne>? alignmentTDO;
            public ConfigEntry<TwoDirectionsTwo>? alignmentTDT;
            public ConfigEntry<float>? extraXPos;
            public ConfigEntry<float>? extraYPos;
        }

        public CustomOptions? Instance { get; internal set; }
        internal bool isBuilt = false;
        public List<OptionsStorage> categories = new List<OptionsStorage>();
        internal int selectedCategoryIndex = 0;

        internal TextMeshProUGUI? TitleText;
        internal StandardMenuButton[] TitleButtons = new StandardMenuButton[2];

        internal TextMeshProUGUI? AlignmentTitleText;
        internal TextMeshProUGUI? AlignmentText;
        internal StandardMenuButton[] AlignmentButtons = new StandardMenuButton[2];

        internal TextMeshProUGUI? ExtraXPosTitleText;
        internal TextMeshProUGUI? ExtraXPosText;
        internal StandardMenuButton[] ExtraXPosButtons = new StandardMenuButton[2];

        internal TextMeshProUGUI? ExtraYPosTitleText;
        internal TextMeshProUGUI? ExtraYPosText;
        internal StandardMenuButton[] ExtraYPosButtons = new StandardMenuButton[2];

        public void Update()
        {
            if (AlignmentText == null || ExtraXPosText == null || ExtraYPosText == null)
            {
                return;
            }
            var category = categories[selectedCategoryIndex];

            AlignmentText.color = Color.black;
            if (category.enumType == EnumType.EightDirections && category.alignmentED != null)
            {
                AlignmentText.text = category.alignmentED.Value.ToString();
            }
            else if (category.enumType == EnumType.FourDirectionsOne && category.alignmentFDO != null)
            {
                AlignmentText.text = category.alignmentFDO.Value.ToString();
            }
            else if (category.enumType == EnumType.FourDirectionsTwo && category.alignmentFDT != null)
            {
                AlignmentText.text = category.alignmentFDT.Value.ToString();
            }
            else if (category.enumType == EnumType.SixDirectionsOne && category.alignmentSDO != null)
            {
                AlignmentText.text = category.alignmentSDO.Value.ToString();
            }
            else if (category.enumType == EnumType.SixDirectionsTwo && category.alignmentSDT != null)
            {
                AlignmentText.text = category.alignmentSDT.Value.ToString();
            }
            else if (category.enumType == EnumType.TwoDirectionsOne && category.alignmentTDO != null)
            {
                AlignmentText.text = category.alignmentTDO.Value.ToString();
            }
            else if (category.enumType == EnumType.TwoDirectionsTwo && category.alignmentTDT != null)
            {
                AlignmentText.text = category.alignmentTDT.Value.ToString();
            }
            else
            {
                AlignmentText.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                AlignmentText.text = "Not\nSupported";
            }

            ExtraXPosText.color = Color.black;
            ExtraYPosText.color = Color.black;
            if (category.extraXPos != null)
            {
                ExtraXPosText.text = category.extraXPos.Value.ToString();
            }
            else
            {
                ExtraXPosText.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                ExtraXPosText.text = "Not\nSupported";
            }
            if (category.extraYPos != null)
            {
                ExtraYPosText.text = category.extraYPos.Value.ToString();
            }
            else
            {
                ExtraYPosText.color = new Color(0.5f, 0.5f, 0.5f, 1f);
                ExtraYPosText.text = "Not\nSupported";
            }
        }

        public override void Build()
        {
            if (isBuilt)
            {
                return;
            }
            isBuilt = true;
            Instance = this;

            categories.Add(new OptionsStorage()
            {
                name = "Staminometer",
                enumType = EnumType.EightDirections,
                alignmentED = BasePlugin.Instance?.StaminometerAlignment,
                extraXPos = BasePlugin.Instance?.StaminometerExtraXPos,
                extraYPos = BasePlugin.Instance?.StaminometerExtraYPos
            });
            categories.Add(new OptionsStorage()
            {
                name = "Item Slot",
                enumType = EnumType.SixDirectionsOne,
                alignmentSDO = BasePlugin.Instance?.ItemSlotAlignment,
                extraXPos = BasePlugin.Instance?.ItemSlotExtraXPos,
                extraYPos = BasePlugin.Instance?.ItemSlotExtraYPos
            });
            categories.Add(new OptionsStorage()
            {
                name = "Notebook Icon",
                enumType = EnumType.SixDirectionsTwo,
                alignmentSDT = BasePlugin.Instance?.NotebookIconAlignment,
                extraXPos = BasePlugin.Instance?.NotebookIconExtraXPos,
                extraYPos = BasePlugin.Instance?.NotebookIconExtraYPos
            });
            categories.Add(new OptionsStorage()
            {
                name = "Gauges",
                enumType = EnumType.FourDirectionsTwo,
                alignmentFDT = BasePlugin.Instance?.GaugesAlignment,
                extraXPos = BasePlugin.Instance?.GaugesExtraXPos,
                extraYPos = BasePlugin.Instance?.GaugesExtraYPos
            });
            categories.Add(new OptionsStorage()
            {
                name = "Baldicator",
                enumType = EnumType.TwoDirectionsOne,
                alignmentTDO = BasePlugin.Instance?.BaldicatorAlignment
            });
            categories.Add(new OptionsStorage()
            {
                name = "Points Display",
                enumType = EnumType.TwoDirectionsTwo,
                alignmentTDT = BasePlugin.Instance?.PointsDisplayAlignment,
                extraXPos = BasePlugin.Instance?.PointsDisplayExtraXPos,
            });
            categories.Add(new OptionsStorage()
            {
                name = "Baldi TV",
                enumType = EnumType.TwoDirectionsOne,
                alignmentTDO = BasePlugin.Instance?.BaldiTVAlignment,
                extraXPos = BasePlugin.Instance?.BaldiTVExtraXPos,
            });

            TitleText = CreateText(
                "TitleText",
                categories[0].name,
                new Vector3(0f, 56f, 0f),
                BaldiFonts.ComicSans24,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            TitleButtons[0] = CreateButton(
                TitleButtonLeftAction,
                menuArrowLeft,
                menuArrowLeftHighlight,
                "TitleButtonLeft",
                new Vector3(-100f, 56f, 0f));

            TitleButtons[1] = CreateButton(
                TitleButtonRightAction,
                menuArrowRight,
                menuArrowRightHighlight,
                "TitleButtonRight",
                new Vector3(100f, 56f, 0f));

            AlignmentTitleText = CreateText(
                "AlignmentTitleText",
                "Alignment",
                new Vector3(-90f, 0f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            AlignmentText = CreateText(
                "AlignmentText",
                "IDK",
                new Vector3(-90f, -32f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            AlignmentButtons[0] = CreateButton(
                AlignmentButtonLeftAction,
                menuArrowLeft,
                menuArrowLeftHighlight,
                "AlignmentButtonLeft",
                new Vector3(-165f, -32f, 0f));

            AlignmentButtons[1] = CreateButton(
                AlignmentButtonRightAction,
                menuArrowRight,
                menuArrowRightHighlight,
                "AlignmentButtonRight",
                new Vector3(-15f, -32f, 0f));

            ExtraXPosTitleText = CreateText(
                "ExtraXPosTitleText",
                "Extra X Position",
                new Vector3(-90f, -64f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            ExtraXPosText = CreateText(
                "ExtraXPosText",
                "0",
                new Vector3(-90f, -96f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            ExtraXPosButtons[0] = CreateButton(
                ExtraXPosButtonLeftAction,
                menuArrowLeft,
                menuArrowLeftHighlight,
                "ExtraXPosButtonLeft",
                new Vector3(-165f, -96f, 0f));

            ExtraXPosButtons[1] = CreateButton(
                ExtraXPosButtonRightAction,
                menuArrowRight,
                menuArrowRightHighlight,
                "ExtraXPosButtonRight",
                new Vector3(-15f, -96f, 0f));

            ExtraYPosTitleText = CreateText(
                "ExtraYPosTitleText",
                "Extra Y Position",
                new Vector3(90f, -64f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            ExtraYPosText = CreateText(
                "ExtraYPosText",
                "0",
                new Vector3(90f, -96f, 0f),
                BaldiFonts.ComicSans18,
                TextAlignmentOptions.Center,
                new Vector2(480f, 320f),
                Color.black);

            ExtraYPosButtons[0] = CreateButton(
                ExtraYPosButtonLeftAction,
                menuArrowLeft,
                menuArrowLeftHighlight,
                "ExtraYPosButtonLeft",
                new Vector3(15f, -96f, 0f));

            ExtraYPosButtons[1] = CreateButton(
                ExtraYPosButtonRightAction,
                menuArrowRight,
                menuArrowRightHighlight,
                "ExtraYPosButtonRight",
                new Vector3(165f, -96f, 0f));

            Update();
        }

        public void TitleButtonLeftAction()
        {
            if (TitleText == null)
            {
                return;
            }
            selectedCategoryIndex--;
            if (selectedCategoryIndex < 0)
            {
                selectedCategoryIndex = categories.Count - 1;
            }
            TitleText.text = categories[selectedCategoryIndex].name;
        }

        public void TitleButtonRightAction()
        {
            if (TitleText == null)
            {
                return;
            }
            selectedCategoryIndex++;
            if (selectedCategoryIndex >= categories.Count)
            {
                selectedCategoryIndex = 0;
            }
            TitleText.text = categories[selectedCategoryIndex].name;
        }

        public void AlignmentButtonLeftAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.enumType == EnumType.EightDirections && category.alignmentED != null)
            {
                if (category.alignmentED.Value == (EightDirections)0)
                {
                    category.alignmentED.Value = (EightDirections)7;
                }
                else
                {
                    category.alignmentED.Value--;
                }
            }
            else if (category.enumType == EnumType.FourDirectionsOne && category.alignmentFDO != null)
            {
                if (category.alignmentFDO.Value == (FourDirectionsOne)0)
                {
                    category.alignmentFDO.Value = (FourDirectionsOne)3;
                }
                else
                {
                    category.alignmentFDO.Value--;
                }
            }
            else if (category.enumType == EnumType.FourDirectionsTwo && category.alignmentFDT != null)
            {
                if (category.alignmentFDT.Value == (FourDirectionsTwo)0)
                {
                    category.alignmentFDT.Value = (FourDirectionsTwo)3;
                }
                else
                {
                    category.alignmentFDT.Value--;
                }
            }
            else if (category.enumType == EnumType.SixDirectionsOne && category.alignmentSDO != null)
            {
                if (category.alignmentSDO.Value == (SixDirectionsOne)0)
                {
                    category.alignmentSDO.Value = (SixDirectionsOne)5;
                }
                else
                {
                    category.alignmentSDO.Value--;
                }
            }
            else if (category.enumType == EnumType.SixDirectionsTwo && category.alignmentSDT != null)
            {
                if (category.alignmentSDT.Value == (SixDirectionsTwo)0)
                {
                    category.alignmentSDT.Value = (SixDirectionsTwo)5;
                }
                else
                {
                    category.alignmentSDT.Value--;
                }
            }
            else if (category.enumType == EnumType.TwoDirectionsOne && category.alignmentTDO != null)
            {
                if (category.alignmentTDO.Value == (TwoDirectionsOne)0)
                {
                    category.alignmentTDO.Value = (TwoDirectionsOne)1;
                }
                else
                {
                    category.alignmentTDO.Value--;
                }
            }
            else if (category.enumType == EnumType.TwoDirectionsTwo && category.alignmentTDT != null)
            {
                if (category.alignmentTDT.Value == (TwoDirectionsTwo)0)
                {
                    category.alignmentTDT.Value = (TwoDirectionsTwo)1;
                }
                else
                {
                    category.alignmentTDT.Value--;
                }
            }
        }

        public void AlignmentButtonRightAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.enumType == EnumType.EightDirections && category.alignmentED != null)
            {
                if (category.alignmentED.Value == (EightDirections)7)
                {
                    category.alignmentED.Value = (EightDirections)0;
                }
                else
                {
                    category.alignmentED.Value++;
                }
            }
            else if (category.enumType == EnumType.FourDirectionsOne && category.alignmentFDO != null)
            {
                if (category.alignmentFDO.Value == (FourDirectionsOne)3)
                {
                    category.alignmentFDO.Value = (FourDirectionsOne)0;
                }
                else
                {
                    category.alignmentFDO.Value++;
                }
            }
            else if (category.enumType == EnumType.FourDirectionsTwo && category.alignmentFDT != null)
            {
                if (category.alignmentFDT.Value == (FourDirectionsTwo)3)
                {
                    category.alignmentFDT.Value = (FourDirectionsTwo)0;
                }
                else
                {
                    category.alignmentFDT.Value++;
                }
            }
            else if (category.enumType == EnumType.SixDirectionsOne && category.alignmentSDO != null)
            {
                if (category.alignmentSDO.Value == (SixDirectionsOne)5)
                {
                    category.alignmentSDO.Value = (SixDirectionsOne)0;
                }
                else
                {
                    category.alignmentSDO.Value++;
                }
            }
            else if (category.enumType == EnumType.SixDirectionsTwo && category.alignmentSDT != null)
            {
                if (category.alignmentSDT.Value == (SixDirectionsTwo)5)
                {
                    category.alignmentSDT.Value = (SixDirectionsTwo)0;
                }
                else
                {
                    category.alignmentSDT.Value++;
                }
            }
            else if (category.enumType == EnumType.TwoDirectionsOne && category.alignmentTDO != null)
            {
                if (category.alignmentTDO.Value == (TwoDirectionsOne)1)
                {
                    category.alignmentTDO.Value = (TwoDirectionsOne)0;
                }
                else
                {
                    category.alignmentTDO.Value++;
                }
            }
            else if (category.enumType == EnumType.TwoDirectionsTwo && category.alignmentTDT != null)
            {
                if (category.alignmentTDT.Value == (TwoDirectionsTwo)1)
                {
                    category.alignmentTDT.Value = (TwoDirectionsTwo)0;
                }
                else
                {
                    category.alignmentTDT.Value++;
                }
            }
        }

        public void ExtraXPosButtonLeftAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.extraXPos != null)
            {
                category.extraXPos.Value -= 4f;
            }
        }

        public void ExtraXPosButtonRightAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.extraXPos != null)
            {
                category.extraXPos.Value += 4f;
            }
        }

        public void ExtraYPosButtonLeftAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.extraYPos != null)
            {
                category.extraYPos.Value -= 4f;
            }
        }

        public void ExtraYPosButtonRightAction()
        {
            var category = categories[selectedCategoryIndex];
            if (category.extraYPos != null)
            {
                category.extraYPos.Value += 4f;
            }
        }
    }
}

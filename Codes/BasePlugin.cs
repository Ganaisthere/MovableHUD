using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using MovableHUD.Main;
using MTM101BaldAPI;
using MTM101BaldAPI.OptionsAPI;

namespace MovableHUD
{
    [BepInPlugin("ganaisthere.plus.movablehud", "Movable HUD", "0.1.0.0")]
    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")]

    public class BasePlugin : BaseUnityPlugin
    {
        public static BasePlugin? Instance { get; internal set; }

        //----------------------------------------

        public ConfigEntry<EightDirections>? StaminometerAlignment { get; internal set; }
        public ConfigEntry<float>? StaminometerExtraXPos { get; internal set; }
        public ConfigEntry<float>? StaminometerExtraYPos { get; internal set; }

        public ConfigEntry<SixDirectionsOne>? ItemSlotAlignment { get; internal set; }
        public ConfigEntry<float>? ItemSlotExtraXPos { get; internal set; }
        public ConfigEntry<float>? ItemSlotExtraYPos { get; internal set; }

        public ConfigEntry<SixDirectionsTwo>? NotebookIconAlignment { get; internal set; }
        public ConfigEntry<float>? NotebookIconExtraXPos { get; internal set; }
        public ConfigEntry<float>? NotebookIconExtraYPos { get; internal set; }

        public ConfigEntry<FourDirectionsTwo>? GaugesAlignment { get; internal set; }
        public ConfigEntry<float>? GaugesExtraXPos { get; internal set; }
        public ConfigEntry<float>? GaugesExtraYPos { get; internal set; }

        public ConfigEntry<TwoDirectionsOne>? BaldicatorAlignment { get; internal set; }

        public ConfigEntry<TwoDirectionsTwo>? PointsDisplayAlignment { get; internal set; }
        public ConfigEntry<float>? PointsDisplayExtraXPos { get; internal set; }

        public ConfigEntry<TwoDirectionsOne>? BaldiTVAlignment { get; internal set; }
        public ConfigEntry<float>? BaldiTVExtraXPos { get; internal set; }

        //----------------------------------------

        internal void Awake()
        {
            StaminometerAlignment = Config.Bind(
                "Staminometer",
                "Alignment",
                EightDirections.BottomLeft,
                "The alignment of the Staminometer on the screen."
                );
            StaminometerExtraXPos = Config.Bind(
                "Staminometer",
                "Extra X Position",
                0f,
                "The extra X position of the Staminometer on the screen."
                );
            StaminometerExtraYPos = Config.Bind(
                "Staminometer",
                "Extra Y Position",
                0f,
                "The extra Y position of the Staminometer on the screen."
                );

            ItemSlotAlignment = Config.Bind(
                "Item Slot",
                "Alignment",
                SixDirectionsOne.TopRight,
                "The alignment of the Item Slot on the screen."
                );
            ItemSlotExtraXPos = Config.Bind(
                "Item Slot",
                "Extra X Position",
                0f,
                "The extra X position of the Item Slot on the screen."
                );
            ItemSlotExtraYPos = Config.Bind(
                "Item Slot",
                "Extra Y Position",
                0f,
                "The extra Y position of the Item Slot on the screen."
            );

            NotebookIconAlignment = Config.Bind(
                "Notebook Icon",
                "Alignment",
                SixDirectionsTwo.TopLeft,
                "The alignment of the Notebook Icon/Notebook Text on the screen."
                );
            NotebookIconExtraXPos = Config.Bind(
                "Notebook Icon",
                "Extra X Position",
                0f,
                "The extra X position of the Notebook Icon/Notebook Text on the screen."
                );
            NotebookIconExtraYPos = Config.Bind(
                "Notebook Icon",
                "Extra Y Position",
                0f,
                "The extra Y position of the Notebook Icon/Notebook Text on the screen."
            );

            GaugesAlignment = Config.Bind(
                "Gauges",
                "Alignment",
                FourDirectionsTwo.BottomRight,
                "The alignment of the Gauges on the screen."
                );
            GaugesExtraXPos = Config.Bind(
                "Gauges",
                "Extra X Position",
                0f,
                "The extra X position of the Gauges on the screen."
                );
            GaugesExtraYPos = Config.Bind(
                "Gauges",
                "Extra Y Position",
                0f,
                "The extra Y position of the Gauges on the screen."
            );

            BaldicatorAlignment = Config.Bind(
                "Baldicator",
                "Alignment",
                TwoDirectionsOne.Right,
                "The alignment of the Baldicator on the screen."
                );

            PointsDisplayAlignment = Config.Bind(
                "Points Display",
                "Alignment",
                TwoDirectionsTwo.Bottom,
                "The alignment of the Points Display on the screen."
                );
            PointsDisplayExtraXPos = Config.Bind(
                "Points Display",
                "Extra X Position",
                0f,
                "The extra X position of the Points Display on the screen."
                );

            BaldiTVAlignment = Config.Bind(
                "Baldi TV",
                "Alignment",
                TwoDirectionsOne.Left,
                "The alignment of the Baldi TV on the screen."
                );
            BaldiTVExtraXPos = Config.Bind(
                "Baldi TV",
                "Extra X Position",
                0f,
                "The extra X position of the Baldi TV on the screen."
                );

            Instance = this;
            new Harmony(Info.Metadata.GUID).PatchAllConditionals();
            CustomOptionsCore.OnMenuInitialize += OnOptionsMenu;
        }

        internal void OnOptionsMenu(OptionsMenu __instance, CustomOptionsHandler handler)
        {
            handler.AddCategory<CustomOptions>("Movable\nHUD");
        }

        internal static void Log(object data, int level = 0)
        {
            if (Instance == null)
            {
                return;
            }
            else if (level == 1)
            {
                Instance.Logger.LogWarning(data);
            }
            else if (level == 2)
            {
                Instance.Logger.LogError(data);
            }
            else
            {
                Instance.Logger.LogInfo(data);
            }
        }
    }
}

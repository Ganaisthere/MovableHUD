using TMPro;
using UnityEngine;

namespace MovableHUD.Main
{
    public class MovableHUDManager : MonoBehaviour
    {
        public static MovableHUDManager? Instance { get; internal set; }

        public HudManager HudManager => GetComponent<HudManager>();
        public Transform? Staminometer => transform.Find("Staminometer");
        public Transform? NotebookIcon => transform.Find("NotebookIcon");
        public Transform? NotebookText => transform.Find("Notebook Text");
        public Transform? Gauges => transform.Find("Gauges");
        public Transform? Baldicator => transform.Find("Baldi");
        public Transform? PointsDisplay => transform.Find("PointsDisplay");
        public Transform? BaldiTV => transform.Find("BaldiTV");

        internal void Awake()
        {
            if (!TryGetComponent<HudManager>(out _))
            {
                Destroy(this);
                return;
            }
            Instance = this;
            Initialize();
        }

        internal void Initialize()
        {
            Update();
        }

        public void Update()
        {
            UpdateStaminometerPos();
            UpdateNotebookIconPos();
            UpdateGaugesPos();
            UpdateBaldicatorPos();
            UpdatePointsDisplayPos();
            UpdateBaldiTVPos();
        }

        public void UpdateStaminometerPos()
        {
            var a = BasePlugin.Instance;
            if (Staminometer == null || a == null)
            {
                return;
            }
            var b = a.StaminometerAlignment;
            var c = a.StaminometerExtraXPos;
            var d = a.StaminometerExtraYPos;
            if (b == null || c == null || d == null)
            {
                return;
            }

            RectTransform rectTransform = Staminometer.GetComponent<RectTransform>();
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case EightDirections.Top:
                    pivot = new Vector2(0.5f, 1f);
                    rectTransform.anchoredPosition3D = new Vector3(-94f, -63f, 0f);
                    break;
                case EightDirections.TopRight:
                    pivot = new Vector2(1f, 1f);
                    rectTransform.anchoredPosition3D = new Vector3(-187f, -63f, 0f);
                    break;
                case EightDirections.Right:
                    pivot = new Vector2(1f, 0.5f);
                    rectTransform.anchoredPosition3D = new Vector3(-187f, -32f, 0f);
                    break;
                case EightDirections.BottomRight:
                    pivot = new Vector2(1f, 0f);
                    rectTransform.anchoredPosition3D = new Vector3(-187f, 0f, 0f);
                    break;
                case EightDirections.Bottom:
                    pivot = new Vector2(0.5f, 0f);
                    rectTransform.anchoredPosition3D = new Vector3(-94f, 0f, 0f);
                    break;
                case EightDirections.BottomLeft:
                    pivot = new Vector2(0f, 0f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    break;
                case EightDirections.Left:
                    pivot = new Vector2(0f, 0.5f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, -32f, 0f);
                    break;
                case EightDirections.TopLeft:
                    pivot = new Vector2(0f, 1f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, -63f, 0f);
                    break;
            }
            rectTransform.pivot = pivot;
            rectTransform.anchorMax = pivot;
            rectTransform.anchorMin = pivot;
            rectTransform.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);
        }

        public void UpdateNotebookIconPos()
        {
            var a = BasePlugin.Instance;
            if (NotebookIcon == null || a == null || NotebookText == null)
            {
                return;
            }
            var b = a.NotebookIconAlignment;
            var c = a.NotebookIconExtraXPos;
            var d = a.NotebookIconExtraYPos;
            if (b == null || c == null || d == null)
            {
                return;
            }

            RectTransform rectTransform1 = NotebookIcon.GetComponent<RectTransform>();
            RectTransform rectTransform2 = NotebookText.GetComponent<RectTransform>();
            TMP_Text tmp_Text = NotebookText.GetComponent<TMP_Text>();
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case SixDirectionsTwo.TopRight:
                    pivot = new Vector2(1f, 1f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, 8f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(-50f, -6f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.TopRight;
                    break;
                case SixDirectionsTwo.Right:
                    pivot = new Vector2(1f, 0.5f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(-50f, 0f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.Right;
                    break;
                case SixDirectionsTwo.BottomRight:
                    pivot = new Vector2(1f, 0f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, -8f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(-50f, 6f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.BottomRight;
                    break;
                case SixDirectionsTwo.BottomLeft:
                    pivot = new Vector2(0f, 0f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, -8f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(50f, 6f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.BottomLeft;
                    break;
                case SixDirectionsTwo.Left:
                    pivot = new Vector2(0f, 0.5f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, 0f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(50f, 0f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.Left;
                    break;
                case SixDirectionsTwo.TopLeft:
                    pivot = new Vector2(0f, 1f);
                    rectTransform1.anchoredPosition3D = new Vector3(0f, 8f, 0f);
                    rectTransform2.anchoredPosition3D = new Vector3(50f, -6f, 0f);
                    tmp_Text.alignment = TextAlignmentOptions.TopLeft;
                    break;
            }
            rectTransform1.pivot = pivot;
            rectTransform1.anchorMax = pivot;
            rectTransform1.anchorMin = pivot;
            rectTransform1.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);
            rectTransform2.pivot = pivot;
            rectTransform2.anchorMax = pivot;
            rectTransform2.anchorMin = pivot;
            rectTransform2.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);
        }

        public void UpdateGaugesPos()
        {
            var a = BasePlugin.Instance;
            if (Gauges == null || a == null)
            {
                return;
            }
            var b = a.GaugesAlignment;
            var c = a.GaugesExtraXPos;
            var d = a.GaugesExtraYPos;
            if (b == null || c == null || d == null)
            {
                return;
            }

            RectTransform rectTransform = Gauges.GetComponent<RectTransform>();
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case FourDirectionsTwo.BottomRight:
                    pivot = new Vector2(1f, 0f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, 8f, 0f);
                    rectTransform.localScale = new Vector3(1f, 1f, 1f);
                    break;
                case FourDirectionsTwo.BottomLeft:
                    pivot = new Vector2(0f, 0f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, 8f, 0f);
                    rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                    break;
                case FourDirectionsTwo.TopRight:
                    pivot = new Vector2(1f, 1f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, -8f, 0f);
                    rectTransform.localScale = new Vector3(1f, -1f, 1f);
                    break;
                case FourDirectionsTwo.TopLeft:
                    pivot = new Vector2(0f, 1f);
                    rectTransform.anchoredPosition3D = new Vector3(0f, -8f, 0f);
                    rectTransform.localScale = new Vector3(-1f, -1f, 1f);
                    break;
            }
            rectTransform.pivot = pivot;
            rectTransform.anchorMax = pivot;
            rectTransform.anchorMin = pivot;
            rectTransform.anchoredPosition3D += new Vector3(c.Value, d.Value, 0f);
        }

        public void UpdateBaldicatorPos()
        {
            var a = BasePlugin.Instance;
            if (Baldicator == null || a == null)
            {
                return;
            }
            var b = a.BaldicatorAlignment;
            if (b == null)
            {
                return;
            }

            RectTransform rectTransform = Baldicator.GetComponent<RectTransform>();
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case TwoDirectionsOne.Right:
                    pivot = new Vector2(1f, 0f);
                    rectTransform.localScale = new Vector3(1f, 1f, 1f);
                    break;
                case TwoDirectionsOne.Left:
                    pivot = new Vector2(0f, 0f);
                    rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                    break;
            }
            rectTransform.pivot = new Vector2(1f, 0f);
            rectTransform.anchorMax = pivot;
            rectTransform.anchorMin = pivot;
        }

        public void UpdatePointsDisplayPos()
        {
            var a = BasePlugin.Instance;
            if (PointsDisplay == null || a == null)
            {
                return;
            }
            var b = a.PointsDisplayAlignment;
            var c = a.PointsDisplayExtraXPos;
            if (b == null || c == null)
            {
                return;
            }
            RectTransform rectTransform1 = PointsDisplay.GetComponent<RectTransform>();
            RectTransform rectTransform2 = PointsDisplay.Find("Display").Find("Points_TMP").GetComponent<RectTransform>();
            RectTransform rectTransform3 = PointsDisplay.Find("Addition").GetComponent<RectTransform>();

            Vector2 pivot = new Vector2(0f, 0f);
            Vector3 scale = new Vector3(1f, 1f, 1f);
            switch (b.Value)
            {
                case TwoDirectionsTwo.Top:
                    pivot = new Vector2(0.5f, 1f);
                    scale = new Vector3(1f, -1f, 1f);
                    break;
                case TwoDirectionsTwo.Bottom:
                    pivot = new Vector2(0.5f, 0f);
                    scale = new Vector3(1f, 1f, 1f);
                    break;
            }
            rectTransform1.localScale = scale;
            rectTransform2.localScale = scale;
            rectTransform3.localScale = scale;
            rectTransform1.anchorMax = pivot;
            rectTransform1.anchorMin = pivot;
            rectTransform1.anchoredPosition3D = new Vector3(c.Value, rectTransform1.anchoredPosition3D.y, 0f);
        }

        public void UpdateBaldiTVPos()
        {
            var a = BasePlugin.Instance;
            if (BaldiTV == null || a == null)
            {
                return;
            }
            var b = a.BaldiTVAlignment;
            var c = a.BaldiTVExtraXPos;
            if (b == null || c == null)
            {
                return;
            }

            RectTransform rectTransform = BaldiTV.GetComponent<RectTransform>();
            AudioManager audioManager = BaldiTV.Find("BaldiImage").GetComponent<AudioManager>();
            Vector2 pivot = new Vector2(0f, 0f);
            switch (b.Value)
            {
                case TwoDirectionsOne.Right:
                    pivot = new Vector2(1f, 1f);
                    rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                    audioManager.captionAnchor = new Vector2(1f, 1f);
                    audioManager.captionPosition = new Vector3(-108f, -160f, 0f);
                    break;
                case TwoDirectionsOne.Left:
                    pivot = new Vector2(0f, 1f);
                    rectTransform.localScale = new Vector3(1f, 1f, 1f);
                    audioManager.captionAnchor = new Vector2(0f, 1f);
                    audioManager.captionPosition = new Vector3(108f, -160f, 0f);
                    break;
            }
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchorMax = pivot;
            rectTransform.anchorMin = pivot;
            rectTransform.anchoredPosition3D = new Vector3(c.Value, rectTransform.anchoredPosition3D.y, 0f);
        }
    }
}

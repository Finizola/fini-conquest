using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BattleHUD : MonoBehaviour
{
    void Awake()
    {
        BuildHUD();
    }

    void BuildHUD()
    {
        var canvasGo = new GameObject("HUD");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        // Back button — top left
        var btnGo = new GameObject("BtnMenu");
        btnGo.transform.SetParent(canvasGo.transform, false);

        var rect = btnGo.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot     = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(20, -20);
        rect.sizeDelta        = new Vector2(160, 60);

        var img = btnGo.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.7f);

        var btn = btnGo.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 0.9f);
        btn.colors = colors;
        btn.onClick.AddListener(() => SceneManager.LoadScene(0));

        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(btnGo.transform, false);
        var tr = txtGo.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;

        var txt = txtGo.AddComponent<Text>();
        txt.text      = "< Menu";
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontSize  = 26;
        txt.fontStyle = FontStyle.Bold;
        txt.color     = Color.white;
        txt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}

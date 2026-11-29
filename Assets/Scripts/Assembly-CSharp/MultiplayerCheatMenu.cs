using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Multiplayer;
using SchoolSaves;
using System.Collections;

// Host-only cheat menu for multiplayer. Only the room creator (master client) can open it,
// and every cheat is broadcast so it applies to all players in the room.
// Reuses the single-player cheat console (gc.cheatConsole) so the full feature set is available.
public class MultiplayerCheatMenu : MonoBehaviour
{
    private GameObject canvasGO;
    private GameObject openButton;
    private bool built;

    private void Update()
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.client == null) return;
        bool isMaster = PhotonNetwork.IsMasterClient && MultiplayerManager.instance.client.Started;
        if (openButton != null) openButton.SetActive(isMaster);
        if (!isMaster)
        {
            GameControllerScript gc = MultiplayerManager.instance.gc;
            if (gc != null && gc.cheatConsoleActive) gc.HideCheatConsole();
        }
    }

    private void Start()
    {
        Build();
    }

    private void Build()
    {
        if (built) return;
        built = true;

        canvasGO = new GameObject("CheatCanvas");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9998;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        openButton = new GameObject("CheatOpenButton", typeof(RectTransform));
        openButton.transform.SetParent(canvasGO.transform, false);
        Image obImg = openButton.AddComponent<Image>();
        obImg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);
        Button obBtn = openButton.AddComponent<Button>();
        obBtn.onClick.AddListener(Toggle);
        RectTransform obrt = openButton.GetComponent<RectTransform>();
        obrt.anchorMin = new Vector2(0f, 1f);
        obrt.anchorMax = new Vector2(0f, 1f);
        obrt.pivot = new Vector2(0f, 1f);
        obrt.anchoredPosition = new Vector2(20f, -20f);
        obrt.sizeDelta = new Vector2(160f, 60f);

        GameObject obTxtGO = new GameObject("Text", typeof(RectTransform));
        obTxtGO.transform.SetParent(openButton.transform, false);
        Text obTxt = obTxtGO.AddComponent<Text>();
        obTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        obTxt.fontSize = 26;
        obTxt.alignment = TextAnchor.MiddleCenter;
        obTxt.color = Color.white;
        obTxt.text = "CHEAT";
        RectTransform obrtt = obTxtGO.GetComponent<RectTransform>();
        obrtt.anchorMin = Vector2.zero;
        obrtt.anchorMax = Vector2.one;
        obrtt.offsetMin = Vector2.zero;
        obrtt.offsetMax = Vector2.zero;

        openButton.SetActive(false);
    }

    private void Toggle()
    {
        GameControllerScript gc = MultiplayerManager.instance != null ? MultiplayerManager.instance.gc : null;
        if (gc == null) gc = FindObjectOfType<GameControllerScript>();
        if (gc == null) return;
        if (gc.cheatConsoleActive) gc.HideCheatConsole();
        else gc.ShowCheatConsole();
    }
}
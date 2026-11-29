using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Multiplayer;
using SchoolSaves;
using System.Collections;

// Host-only cheat menu for multiplayer. Only the room creator (master client) can open it,
// and every cheat is broadcast so it applies to all players in the room.
public class MultiplayerCheatMenu : MonoBehaviour
{
    private GameObject canvasGO;
    private GameObject openButton;
    private GameObject panel;
    private bool built;

    private void Update()
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.client == null) return;
        bool isMaster = PhotonNetwork.IsMasterClient && MultiplayerManager.instance.client.Started;
        if (openButton != null) openButton.SetActive(isMaster);
        if (!isMaster && panel != null && panel.activeSelf) panel.SetActive(false);
        // Keyboard shortcut like normal mode (CheatMenu key) opens the broadcast cheat panel.
        if (isMaster && Input.GetButtonDown("CheatMenu"))
        {
            Toggle();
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

        // Corner button (top-left) like a normal UI button.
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

        panel = new GameObject("CheatPanel", typeof(RectTransform));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0f, 1f);
        prt.anchorMax = new Vector2(0f, 1f);
        prt.pivot = new Vector2(0f, 1f);
        prt.anchoredPosition = new Vector2(20f, -90f);
        prt.sizeDelta = new Vector2(400f, 520f);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.85f);

        VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.spacing = 8f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = panel.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        AddButton("Notebooks: 0", () => Send("notebooks:0"));
        AddButton("Notebooks: 2", () => Send("notebooks:2"));
        AddButton("Notebooks: 7", () => Send("notebooks:7"));
        AddButton("Notebooks: Max", () => Send("notebooks:" + MultiplayerManager.instance.gc.maxNotebooks));
        AddButton("+50 Anger", () => Send("anger:50"));
        AddButton("-50 Anger", () => Send("anger:-50"));
        AddButton("BSODA (everyone)", DropBSODA);
        AddButton("End Game (Jumpscare)", () => Send("captured.end"));
        AddButton("End Game (Main Menu)", () => Send("end"));

        panel.SetActive(false);
    }

    private void AddButton(string label, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label + "Btn", typeof(RectTransform));
        go.transform.SetParent(panel.transform, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        Button b = go.AddComponent<Button>();
        b.onClick.AddListener(action);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0f, 48f);

        GameObject txtGO = new GameObject("Text", typeof(RectTransform));
        txtGO.transform.SetParent(go.transform, false);
        Text t = txtGO.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 24;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = label;
        RectTransform trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
    }

    private void Toggle()
    {
        Build();
        panel.SetActive(!panel.activeSelf);
    }

    private void Send(string action)
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.client == null) return;
        MultiplayerManager.instance.client.PUN_Init("PUN_Action", RpcTarget.AllViaServer, action, PhotonNetwork.LocalPlayer.UserId, PhotonNetwork.LocalPlayer.NickName);
    }

    private void DropBSODA()
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.gc == null) return;
        Vector3 pos = MultiplayerManager.instance.gc.playerTransform.position + MultiplayerManager.instance.gc.playerTransform.forward * 2f;
        Vector3 rot = MultiplayerManager.instance.gc.playerTransform.eulerAngles;
        ClientSend.BSODA(pos.ToFloat(), rot.ToFloat());
    }
}
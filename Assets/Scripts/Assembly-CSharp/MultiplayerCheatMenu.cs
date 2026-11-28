using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Multiplayer;
using SchoolSaves;

// Host-only cheat menu for multiplayer. Only the room creator (master client) can open it,
// and every cheat is broadcast so it applies to all players in the room.
public class MultiplayerCheatMenu : MonoBehaviour
{
    private GameObject openButton;
    private GameObject panel;
    private bool built;

    private void Update()
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.client == null) return;
        bool isMaster = PhotonNetwork.IsMasterClient && MultiplayerManager.instance.client.Started;
        if (openButton != null && openButton.activeSelf != isMaster) openButton.SetActive(isMaster);
        if (!isMaster && panel != null && panel.activeSelf) panel.SetActive(false);
    }

    private void Build()
    {
        if (built) return;
        built = true;

        GameObject canvasGO = new GameObject("CheatCanvas");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9998;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        openButton = MakeButton(canvasGO.transform, "CHEAT", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(220f, 70f), new Color(0.2f, 0.2f, 0.2f, 0.9f));
        RectTransform ort = openButton.GetComponent<RectTransform>();
        ort.anchorMin = new Vector2(0f, 1f);
        ort.anchorMax = new Vector2(0f, 1f);
        ort.pivot = new Vector2(0f, 1f);
        ort.anchoredPosition = new Vector2(20f, -20f);
        openButton.GetComponent<Button>().onClick.AddListener(Toggle);

        panel = new GameObject("CheatPanel", typeof(RectTransform));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0f, 1f);
        prt.anchorMax = new Vector2(0f, 1f);
        prt.pivot = new Vector2(0f, 1f);
        prt.anchoredPosition = new Vector2(20f, -100f);
        prt.sizeDelta = new Vector2(420f, 560f);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.85f);

        float y = -20f;
        y = AddRow(panel.transform, "Notebooks: 0", () => Send("notebooks:0"), ref y);
        y = AddRow(panel.transform, "Notebooks: 2", () => Send("notebooks:2"), ref y);
        y = AddRow(panel.transform, "Notebooks: 7", () => Send("notebooks:7"), ref y);
        y = AddRow(panel.transform, "Notebooks: Max", () => Send("notebooks:" + MultiplayerManager.instance.gc.maxNotebooks), ref y);
        y = AddRow(panel.transform, "+50 Anger", () => Send("anger:50"), ref y);
        y = AddRow(panel.transform, "-50 Anger", () => Send("anger:-50"), ref y);
        y = AddRow(panel.transform, "BSODA (everyone)", () => DropBSODA(), ref y);
        y = AddRow(panel.transform, "End Game (Jumpscare)", () => Send("captured.end"), ref y);
        y = AddRow(panel.transform, "End Game (Main Menu)", () => Send("end"), ref y);

        panel.SetActive(false);
    }

    private float AddRow(Transform parent, string label, UnityEngine.Events.UnityAction action, ref float y)
    {
        GameObject row = new GameObject(label + "Row", typeof(RectTransform));
        row.transform.SetParent(parent, false);
        RectTransform rt = row.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(20f, y);
        rt.sizeDelta = new Vector2(380f, 52f);
        Image img = row.AddComponent<Image>();
        img.color = new Color(0.15f, 0.15f, 0.15f, 1f);
        Button b = row.AddComponent<Button>();
        b.onClick.AddListener(action);
        Text t = row.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 26;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = label;
        y -= 58f;
        return y;
    }

    private GameObject MakeButton(Transform parent, string label, Vector2 a, Vector2 b, Vector2 c, Vector2 size, Color color)
    {
        GameObject go = new GameObject(label + "Button", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 28;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = label;
        return go;
    }

    private void Toggle()
    {
        Build();
        panel.SetActive(!panel.activeSelf);
    }

    private void Send(string action)
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.client == null) return;
        MultiplayerManager.instance.client.PUN_Init("PUN_Action", RpcTarget.AllViaServer, action, PhotonNetwork.LocalPlayer.UserId, PhotonNetwork.NickName);
    }

    private void DropBSODA()
    {
        if (MultiplayerManager.instance == null || MultiplayerManager.instance.gc == null) return;
        Vector3 pos = MultiplayerManager.instance.gc.playerTransform.position + MultiplayerManager.instance.gc.playerTransform.forward * 2f;
        Vector3 rot = MultiplayerManager.instance.gc.playerTransform.eulerAngles;
        ClientSend.BSODA(pos.ToFloat(), rot.ToFloat());
    }

    private void Start()
    {
        Build();
        openButton.SetActive(false);
    }
}
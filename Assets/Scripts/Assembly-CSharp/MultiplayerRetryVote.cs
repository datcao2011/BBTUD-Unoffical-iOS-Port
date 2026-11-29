using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using Multiplayer;

// Shows a "Wanna retry?" menu when every player has been captured.
// Each player votes Retry or Exit; the majority wins (Retry wins ties).
// Retry reloads the same map with the same settings (no re-join / re-create).
public class MultiplayerRetryVote : MonoBehaviour
{
    private GameObject panel;
    private Text status;
    private bool active;
    private bool decided;
    private int localActor = -1;
    private float timeout;
    private readonly Dictionary<int, bool> votes = new Dictionary<int, bool>();

    public void Begin()
    {
        if (active) return;
        active = true;
        decided = false;
        votes.Clear();
        timeout = 10f;
        localActor = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.ActorNumber : -1;
        // Pause all entities while voting.
        if (MultiplayerManager.instance != null)
        {
            MultiplayerManager.instance.PauseMovement = true;
            Time.timeScale = 0f;
        }
        BuildUI();
        panel.SetActive(true);
        UpdateStatus();
    }

    public void ResetVote()
    {
        active = false;
        decided = false;
        votes.Clear();
        if (panel != null) panel.SetActive(false);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetVote();
    }

    private void BuildUI()
    {
        if (panel != null) return;

        GameObject canvasGO = new GameObject("RetryVoteCanvas");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Panel", typeof(RectTransform));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = Vector2.zero;
        prt.anchorMax = Vector2.one;
        prt.offsetMin = Vector2.zero;
        prt.offsetMax = Vector2.zero;
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.85f);

        GameObject titleGO = new GameObject("Title", typeof(RectTransform));
        titleGO.transform.SetParent(panel.transform, false);
        Text title = titleGO.AddComponent<Text>();
        title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        title.fontSize = 52;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        title.text = "Wanna retry?";
        RectTransform trt = titleGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.5f, 1f);
        trt.anchorMax = new Vector2(0.5f, 1f);
        trt.pivot = new Vector2(0.5f, 1f);
        trt.anchoredPosition = new Vector2(0f, -140f);
        trt.sizeDelta = new Vector2(900f, 90f);

        MakeButton(panel.transform, "Retry", new Vector2(-230f, 0f), new Color(0.1f, 0.7f, 0.2f));
        MakeButton(panel.transform, "Exit", new Vector2(230f, 0f), new Color(0.8f, 0.15f, 0.15f));

        GameObject statusGO = new GameObject("Status", typeof(RectTransform));
        statusGO.transform.SetParent(panel.transform, false);
        status = statusGO.AddComponent<Text>();
        status.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        status.fontSize = 30;
        status.alignment = TextAnchor.MiddleCenter;
        status.color = Color.white;
        status.text = "";
        RectTransform srt = statusGO.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0.5f, 0.5f);
        srt.anchorMax = new Vector2(0.5f, 0.5f);
        srt.anchoredPosition = new Vector2(0f, -170f);
        srt.sizeDelta = new Vector2(1000f, 60f);
    }

    private void MakeButton(Transform parent, string label, Vector2 pos, Color color)
    {
        GameObject go = new GameObject(label + "Button", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        Button b = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(340f, 110f);

        GameObject txtGO = new GameObject("Text", typeof(RectTransform));
        txtGO.transform.SetParent(go.transform, false);
        Text t = txtGO.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 42;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = label;
        RectTransform trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        bool retry = label == "Retry";
        b.onClick.AddListener(() => Vote(retry));
    }

    private void Vote(bool retry)
    {
        if (!active || decided) return;
        if (localActor == -1) localActor = PhotonNetwork.LocalPlayer != null ? PhotonNetwork.LocalPlayer.ActorNumber : -1;
        if (localActor != -1 && votes.ContainsKey(localActor)) return;
        if (MultiplayerManager.instance != null && MultiplayerManager.instance.client != null)
            MultiplayerManager.instance.client.SendRetryVote(retry);
    }

    public void ReceiveVote(int actor, bool retry)
    {
        if (!active || decided) return;
        votes[actor] = retry;
        UpdateStatus();
        if (PhotonNetwork.IsMasterClient && AllVoted()) Decide();
    }

    private bool AllVoted()
    {
        Player[] players = PhotonNetwork.PlayerList;
        if (players == null || players.Length == 0) return false;
        foreach (Player p in players)
            if (!votes.ContainsKey(p.ActorNumber)) return false;
        return true;
    }

    private void UpdateStatus()
    {
        if (status == null) return;
        int retry = 0, exit = 0;
        foreach (bool v in votes.Values) { if (v) retry++; else exit++; }
        int total = PhotonNetwork.PlayerList != null ? PhotonNetwork.PlayerList.Length : 0;
        status.text = "Retry: " + retry + "    Exit: " + exit + "    (" + votes.Count + "/" + total + " voted)   " + Mathf.CeilToInt(timeout) + "s";
    }

    private void Update()
    {
        if (!active || decided) return;
        if (localActor == -1 && PhotonNetwork.LocalPlayer != null) localActor = PhotonNetwork.LocalPlayer.ActorNumber;
        timeout -= Time.unscaledDeltaTime;
        if (timeout < 0f) timeout = 0f;
        UpdateStatus();
        if (PhotonNetwork.IsMasterClient)
        {
            if (timeout <= 0f || AllVoted()) Decide();
        }
    }

    private void Decide()
    {
        if (decided) return;
        decided = true;
        int retry = 0, exit = 0;
        foreach (bool v in votes.Values) { if (v) retry++; else exit++; }
        bool doRetry = retry >= exit; // Retry wins ties
        if (!PhotonNetwork.IsMasterClient) return;
        if (doRetry) RetryGame();
        else ExitGame();
    }

    private void RetryGame()
    {
        Client.NoCapturedPlayersLeft = false;
        if (MultiplayerManager.instance != null && MultiplayerManager.instance.client != null)
            MultiplayerManager.instance.client.Started = false;
        if (MultiplayerManager.instance != null) MultiplayerManager.instance.PrepareRetry();
        string scene = (MultiplayerManager.instance != null && MultiplayerManager.instance.CurrentSettings != null)
            ? MultiplayerManager.instance.CurrentSettings.Scene : null;
        if (MultiplayerManager.instance != null && MultiplayerManager.instance.client != null)
            MultiplayerManager.instance.client.SendRetryGame(scene);
        // Only the master drives the scene load; Photon auto-syncs clients.
        if (PhotonNetwork.IsMasterClient && !string.IsNullOrEmpty(scene))
        {
            PhotonNetwork.AutomaticallySyncScene = true;
            PhotonNetwork.LoadLevel(scene);
        }
    }

    private void ExitGame()
    {
        ResetVote();
        // Restore time scale before leaving.
        Time.timeScale = Settings.GetFloat("TimeSpeed");
        if (MultiplayerManager.instance != null) MultiplayerManager.instance.PauseMovement = false;
        SceneManager.LoadScene("MainMenu");
    }
}
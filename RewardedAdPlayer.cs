using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RewardedAdPlayer : MonoBehaviour
{
    // === Events the loader listens to ===
    public static event Action RequestLoadAd;
    // Let loader know the cycle ended, and whether a reward was actually granted.
    public static event Action<bool> AdClosed;
    // Expose for your Rewards script
    public static event Action RewardGranted;

    private bool rewardReportedThisShow;
    private bool adWasShowing;
    private bool isShowingGuard; // one-at-a-time guard

    private void Awake()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.Awake");
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.OnEnable subscribe");
        AdLoader.RewardedAdLoaded += HandleAdLoaded;
    }

    private void OnDisable()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.OnDisable unsubscribe");
        AdLoader.RewardedAdLoaded -= HandleAdLoaded;
    }

    // === UI Hook ===
    public void OnShowAdButtonPressed()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.OnShowAdButtonPressed");
        if (isShowingGuard)
        {
            Debug.Log("AdsDebug RewardedAdPlayer.OnShowAdButtonPressed ignored (already showing)");
            return;
        }

        // Ensure there is a loader; if none, create one ONLY when we need it.
        var loader = AdLoader.Instance;
        if (loader == null)
        {
            Debug.Log("AdsDebug RewardedAdPlayer: no loader present; spawning one now");
            var go = new GameObject("AdLoader_Auto");
            loader = go.AddComponent<AdLoader>();
        }

        if (loader.IsRewardedReady())
        {
            Debug.Log("AdsDebug RewardedAdPlayer: ad is ready → show");
            BeginShow(loader);
            return;
        }

        Debug.Log("AdsDebug RewardedAdPlayer: ad NOT ready → toast + RequestLoadAd");
        StartCoroutine(ShowMagentaToast("Ad not available.", 3f));
        RequestLoadAd?.Invoke();
    }

    private void BeginShow(AdLoader loader)
    {
        rewardReportedThisShow = false;
        adWasShowing = true;
        isShowingGuard = true;

        bool started = loader.TryShowAd();
        Debug.Log($"AdsDebug RewardedAdPlayer.BeginShow TryShowAd started={started}");
        if (!started)
        {
            isShowingGuard = false;
            adWasShowing = false;
            Debug.LogWarning("AdsDebug RewardedAdPlayer.BeginShow readiness lost; requesting load and showing toast");
            StartCoroutine(ShowMagentaToast("Ad not available.", 3f));
            RequestLoadAd?.Invoke();
        }
    }

    private void HandleAdLoaded()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.HandleAdLoaded (ready)");
        // We only show when the user taps.
    }

    // ===== Called by AdLoader’s SDK wiring =====
    public void OnSdkAdRewarded()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.OnSdkAdRewarded");
        rewardReportedThisShow = true;
    }

    public void OnSdkAdClosed()
    {
        Debug.Log($"AdsDebug RewardedAdPlayer.OnSdkAdClosed rewardReported={rewardReportedThisShow}");
        adWasShowing = false;
        isShowingGuard = false;

        if (rewardReportedThisShow)
        {
            Debug.Log("AdsDebug RewardedAdPlayer -> RewardGranted");
            try { RewardGranted?.Invoke(); } catch (Exception e) { Debug.LogError($"AdsDebug RewardedAdPlayer RewardGranted exception {e}"); }
        }
        else
        {
            Debug.Log("AdsDebug RewardedAdPlayer -> no reward granted");
        }

        // Tell loader the cycle ended and whether reward was granted.
        try { AdClosed?.Invoke(rewardReportedThisShow); } catch (Exception e) { Debug.LogError($"AdsDebug RewardedAdPlayer AdClosed exception {e}"); }

        // If reward was granted, spec says: loader is destroyed; we control respawn.
        if (rewardReportedThisShow)
        {
            Debug.Log("AdsDebug RewardedAdPlayer requesting fresh loader after granted cycle");
            RequestLoadAd?.Invoke(); // this will spawn/reuse loader and start a fresh load
        }
    }

    // ===== App focus logging (SDK handles actual pausing) =====
    private void OnApplicationPause(bool pause)
    {
        Debug.Log($"AdsDebug RewardedAdPlayer.OnApplicationPause pause={pause} wasShowing={adWasShowing}");
    }

    private void OnApplicationQuit()
    {
        Debug.Log("AdsDebug RewardedAdPlayer.OnApplicationQuit");
    }

    // ===== Minimal magenta toast per spec =====
    private IEnumerator ShowMagentaToast(string message, float seconds)
    {
        Debug.Log($"AdsDebug RewardedAdPlayer.ShowMagentaToast '{message}' {seconds}s");
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            var toastCanvasGO = new GameObject("ToastCanvas");     // renamed from 'cg'
            canvas = toastCanvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            toastCanvasGO.AddComponent<CanvasScaler>();
            toastCanvasGO.AddComponent<GraphicRaycaster>();
        }

        GameObject panel = new GameObject("AdToast");
        panel.transform.SetParent(canvas.transform, false);
        var rt = panel.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(250, 60);
        rt.anchoredPosition = Vector2.zero;

        var img = panel.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.0f); // transparent

        var textGO = new GameObject("Text");
        textGO.transform.SetParent(panel.transform, false);
        var trt = textGO.AddComponent<RectTransform>();
        trt.sizeDelta = new Vector2(250, 60);
        var tx = textGO.AddComponent<Text>();
        tx.text = message;
        tx.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        tx.fontStyle = FontStyle.Bold;
        tx.fontSize = 20;
        tx.color = Color.magenta;
        tx.alignment = TextAnchor.MiddleCenter;
        tx.horizontalOverflow = HorizontalWrapMode.Wrap;
        tx.verticalOverflow = VerticalWrapMode.Truncate;

        var canvasRoot = canvas.GetComponent<Canvas>();
        int originalSort = canvasRoot.sortingOrder;
        canvasRoot.sortingOrder = int.MaxValue;

        yield return new WaitForSeconds(seconds);

        var fadeGroup = panel.AddComponent<CanvasGroup>();        // renamed from 'cg'
        fadeGroup.alpha = 1f;
        float t = 0f;
        const float fade = 0.5f;
        while (t < fade)
        {
            t += Time.unscaledDeltaTime;
            fadeGroup.alpha = 1f - Mathf.Clamp01(t / fade);
            yield return null;
        }

        Destroy(panel);
        canvasRoot.sortingOrder = originalSort;
    }
}

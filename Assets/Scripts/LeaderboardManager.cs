using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardManager : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private GameObject entryPrefab;
    [SerializeField] private Text loadingText;
    [SerializeField] private Text noScoresText;
    [SerializeField] private Button refreshButton;
    [SerializeField] private int maxEntries = 10;

    private bool loading;

    void Start()
    {
        SetupScroll();
        if (refreshButton) refreshButton.onClick.AddListener(Load);
        Load();
    }

    void SetupScroll()
    {
        if (!content) return;
        ScrollRect scroll = content.GetComponentInParent<ScrollRect>();
        if (scroll)
        {
            scroll.vertical = true;
            scroll.horizontal = false;
            scroll.inertia = true;
            scroll.scrollSensitivity = 50f;
            scroll.content = content.GetComponent<RectTransform>();
        }
        
        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>() ?? content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 8f;
        layout.padding = new RectOffset(15, 15, 15, 15);
        
        ContentSizeFitter fitter = content.GetComponent<ContentSizeFitter>() ?? content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    public void Load()
    {
        if (!loading) StartCoroutine(LoadCoroutine());
    }
    
    IEnumerator LoadCoroutine()
    {
        loading = true;
        if (loadingText) loadingText.gameObject.SetActive(true);
        if (noScoresText) noScoresText.gameObject.SetActive(false);
        
        Clear();
        yield return new WaitForEndOfFrame();

        while (FirebaseManager.Instance == null || !FirebaseManager.Instance.IsInitialized())
            yield return new WaitForSeconds(0.5f);
        
        FirebaseManager.Instance.LoadLeaderboard(maxEntries, Display);
    }

    void Display(List<ScoreEntry> scores)
    {
        loading = false;
        if (loadingText) loadingText.gameObject.SetActive(false);

        if (scores == null || scores.Count == 0)
        {
            if (noScoresText) noScoresText.gameObject.SetActive(true);
            return;
        }

        scores.Sort((a, b) => b.score.CompareTo(a.score));
        
        for (int i = 0; i < scores.Count; i++)
            CreateEntry(i + 1, scores[i]);
        
        StartCoroutine(UpdateLayout());
    }

    IEnumerator UpdateLayout()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content.GetComponent<RectTransform>());
    }    void CreateEntry(int rank, ScoreEntry entry)
    {
        if (!entryPrefab || !content) return;

        GameObject obj = Instantiate(entryPrefab, content);
        Text[] texts = obj.GetComponentsInChildren<Text>();
        
        Image bg = obj.GetComponent<Image>() ?? obj.AddComponent<Image>();
        LayoutElement layout = obj.GetComponent<LayoutElement>() ?? obj.AddComponent<LayoutElement>();
        
        if (rank == 1)
        {
            bg.color = new Color(0.15f, 0.1f, 0f, 1f);
            layout.minHeight = 80f;
            AddGlow(obj, new Color(1f, 0.84f, 0f, 0.6f));
            if (texts.Length > 0) SetText(texts[0], "🏆 #1", new Color(1f, 0.9f, 0f), TextAnchor.MiddleCenter, true, 32);
            if (texts.Length > 1) SetText(texts[1], entry.playerName.ToUpper(), new Color(1f, 0.84f, 0f), TextAnchor.MiddleLeft, true, 28);
            if (texts.Length > 2) SetText(texts[2], "⭐ " + entry.score.ToString("N0"), new Color(1f, 0.9f, 0f), TextAnchor.MiddleRight, true, 28);
        }
        else if (rank == 2)
        {
            bg.color = new Color(0.12f, 0.12f, 0.15f, 1f);
            layout.minHeight = 70f;
            AddGlow(obj, new Color(0.75f, 0.75f, 0.75f, 0.4f));
            if (texts.Length > 0) SetText(texts[0], "🥈 #2", new Color(0.9f, 0.9f, 0.9f), TextAnchor.MiddleCenter, true, 28);
            if (texts.Length > 1) SetText(texts[1], entry.playerName, new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleLeft, true, 26);
            if (texts.Length > 2) SetText(texts[2], entry.score.ToString("N0") + " pts", new Color(0.9f, 0.9f, 0.9f), TextAnchor.MiddleRight, true, 26);
        }
        else if (rank == 3)
        {
            bg.color = new Color(0.12f, 0.08f, 0.05f, 1f);
            layout.minHeight = 65f;
            AddGlow(obj, new Color(0.8f, 0.5f, 0.2f, 0.4f));
            if (texts.Length > 0) SetText(texts[0], "🥉 #3", new Color(0.9f, 0.6f, 0.3f), TextAnchor.MiddleCenter, true, 26);
            if (texts.Length > 1) SetText(texts[1], entry.playerName, new Color(0.85f, 0.55f, 0.25f), TextAnchor.MiddleLeft, true, 24);
            if (texts.Length > 2) SetText(texts[2], entry.score.ToString("N0") + " pts", new Color(0.9f, 0.6f, 0.3f), TextAnchor.MiddleRight, true, 24);
        }
        else
        {
            // Sleek minimal design for rest
            bg.color = new Color(0.08f, 0.08f, 0.1f, 0.95f);
            layout.minHeight = 50f;
            if (texts.Length > 0) SetText(texts[0], rank.ToString(), new Color(0.5f, 0.5f, 0.6f), TextAnchor.MiddleCenter, false, 20);
            if (texts.Length > 1) SetText(texts[1], entry.playerName, new Color(0.8f, 0.8f, 0.85f), TextAnchor.MiddleLeft, false, 22);
            if (texts.Length > 2) SetText(texts[2], entry.score.ToString("N0"), new Color(0.6f, 0.6f, 0.7f), TextAnchor.MiddleRight, false, 22);
        }
        
        layout.preferredHeight = layout.minHeight;
    }
    
    void AddGlow(GameObject obj, Color glowColor)
    {
        Outline glow = obj.AddComponent<Outline>();
        glow.effectColor = glowColor;
        glow.effectDistance = new Vector2(4, -4);
    }

    void SetText(Text txt, string text, Color color, TextAnchor align, bool bold, int size = 24)
    {
        if (!txt) return;
        txt.text = text;
        txt.fontSize = size;
        txt.color = color;
        txt.alignment = align;
        txt.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 12;
        txt.resizeTextMaxSize = size;
        
        Shadow shadow = txt.GetComponent<Shadow>() ?? txt.gameObject.AddComponent<Shadow>();
        shadow.effectDistance = new Vector2(2, -2);
        shadow.effectColor = new Color(0, 0, 0, 0.8f);
    }

    void Clear()
    {
        if (!content) return;
        foreach (Transform child in content)
            Destroy(child.gameObject);
    }
}


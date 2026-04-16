using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using UnityEngine.Events;

[ExecuteAlways]
[RequireComponent(typeof(CanvasGroup))]
public class BottomBarView : MonoBehaviour
{
    public enum TabState { Locked, Unlocked, Active }

    [System.Serializable]
    public class StateSettings
    {
        public float width = 150f;
        public float bgAlpha = 1f;
        public float bgPosY = 0f;
        public float bgHeight = 298f;
        public Vector2 iconPosition = new Vector2(0, 64);
        public float labelAlpha = 1f;
        public Vector2 labelPosition = new Vector2(0, -64);
        public Material fontMaterial;
    }

    [System.Serializable]
    public class TabItem
    {
        public string tabName = "HOME";
        public Button button;
        public LayoutElement layout;
        public RectTransform selectionBG;
        public RectTransform icon;
        public TMP_Text labelText;
        public bool isLocked;
        public StateSettings lockedSettings;
        public StateSettings unlockedSettings;
        public StateSettings activeSettings;
    }

    public UnityEvent OnContentActivated;
    public UnityEvent OnClosed;

    [Header("Animation Settings")]
    [SerializeField] private float animationSpeed = 20f;
    [SerializeField] private List<TabItem> tabs = new List<TabItem>();
    [Range(-1, 4)] public int previewActiveIndex = 0;

    private void Start()
    {
        if (!Application.isPlaying) return;

        // Step 1: Force active materials on Start to prevent one-frame flickering during runtime
        PrewarmMaterials();

        UpdateVisualsInstant();

        for (int i = 0; i < tabs.Count; i++)
        {
            if (tabs[i]?.button == null) continue;
            int index = i;
            tabs[i].button.onClick.AddListener(() => OnTabClicked(index));
        }
    }

    private void PrewarmMaterials()
    {
        foreach (var tab in tabs)
        {
            if (tab.labelText != null && tab.activeSettings.fontMaterial != null)
            {
                // Assign active material immediately so TMP handles atlas switching before first interaction
                tab.labelText.fontSharedMaterial = tab.activeSettings.fontMaterial;
            }
        }
    }

    private void OnTabClicked(int index)
    {
        if (index < 0 || index >= tabs.Count || tabs[index].isLocked) return;

        if (previewActiveIndex == index)
        {
            previewActiveIndex = -1;
            OnClosed?.Invoke();
        }
        else
        {
            previewActiveIndex = index;
            OnContentActivated?.Invoke();
        }

        StopAllCoroutines();
        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(AnimateLayoutChanges());
        }
    }

    private IEnumerator AnimateLayoutChanges()
    {
        float t = 0;
        int count = tabs.Count;

        float[] startWidths = new float[count];
        Vector2[] startLabelPos = new Vector2[count];
        float[] startLabelAlpha = new float[count];
        // Restore start points for SelectionBG
        Vector2[] startBGPos = new Vector2[count];
        float[] startBGAlpha = new float[count];

        for (int i = 0; i < count; i++)
        {
            if (tabs[i].layout) startWidths[i] = tabs[i].layout.preferredWidth;
            if (tabs[i].labelText)
            {
                startLabelPos[i] = tabs[i].labelText.rectTransform.anchoredPosition;
                startLabelAlpha[i] = GetCG(tabs[i].labelText.gameObject).alpha;
            }
            // Restore SelectionBG starting values
            if (tabs[i].selectionBG)
            {
                startBGPos[i] = tabs[i].selectionBG.anchoredPosition;
                startBGAlpha[i] = GetCG(tabs[i].selectionBG.gameObject).alpha;
            }
        }

        while (t < 1f)
        {
            t += Time.deltaTime * animationSpeed;
            float smoothT = Mathf.SmoothStep(0, 1, t);

            for (int i = 0; i < count; i++)
            {
                TabState state = (i == previewActiveIndex) ? TabState.Active : (tabs[i].isLocked ? TabState.Locked : TabState.Unlocked);
                StateSettings target = (state == TabState.Active) ? tabs[i].activeSettings : (tabs[i].isLocked ? tabs[i].lockedSettings : tabs[i].unlockedSettings);

                // Text animation loop (No flicker logic kept)
                if (tabs[i].labelText)
                {
                    tabs[i].labelText.rectTransform.anchoredPosition = Vector2.Lerp(startLabelPos[i], target.labelPosition, smoothT);
                    GetCG(tabs[i].labelText.gameObject).alpha = Mathf.Lerp(startLabelAlpha[i], target.labelAlpha, smoothT);
                }

                // SelectionBG Animation Block
                if (tabs[i].selectionBG)
                {
                    Vector2 targetBGPos = new Vector2(tabs[i].selectionBG.anchoredPosition.x, target.bgPosY);
                    tabs[i].selectionBG.anchoredPosition = Vector2.Lerp(startBGPos[i], targetBGPos, smoothT);
                    GetCG(tabs[i].selectionBG.gameObject).alpha = Mathf.Lerp(startBGAlpha[i], target.bgAlpha, smoothT);
                }

                if (tabs[i].layout)
                    tabs[i].layout.preferredWidth = Mathf.Lerp(startWidths[i], target.width, smoothT);

                if (tabs[i].icon)
                    tabs[i].icon.anchoredPosition = target.iconPosition;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
            yield return null;
        }
    }

    public void UpdateVisualsInstant()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            TabState state = (i == previewActiveIndex) ? TabState.Active : (tabs[i].isLocked ? TabState.Locked : TabState.Unlocked);
            StateSettings s = (state == TabState.Active) ? tabs[i].activeSettings : (tabs[i].isLocked ? tabs[i].lockedSettings : tabs[i].unlockedSettings);

            if (tabs[i].layout) tabs[i].layout.preferredWidth = s.width;
            if (tabs[i].labelText)
            {
                tabs[i].labelText.rectTransform.anchoredPosition = s.labelPosition;
                GetCG(tabs[i].labelText.gameObject).alpha = s.labelAlpha;
            }
            // Restore SelectionBG instant update
            if (tabs[i].selectionBG)
            {
                tabs[i].selectionBG.anchoredPosition = new Vector2(tabs[i].selectionBG.anchoredPosition.x, s.bgPosY);
                GetCG(tabs[i].selectionBG.gameObject).alpha = s.bgAlpha;
            }
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
    }

    private CanvasGroup GetCG(GameObject go)
    {
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }
}
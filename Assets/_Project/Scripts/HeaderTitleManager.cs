using UnityEngine;
using TMPro;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class HeaderTitleManager : MonoBehaviour
{
    [Header("LAYER 1: TOP (Gold Texture)")]
    public Vector2 topOffset = Vector2.zero;

    [Header("LAYER 1: MASK & SHINE EFFECTS")]
    public Vector2 maskOffset = Vector2.zero;
    [Range(0f, 1f)] public float shineAlpha = 1f;

    [Header("LAYER 0: HIGHLIGHT")]
    public Color hltColor = Color.white;
    [Range(0f, 1f)] public float hltOutlineWidth = 0.1f;
    public Vector2 hltOffset = Vector2.zero;
    [Range(-1f, 1f)] public float hltFaceDilate = 0f;

    [Header("LAYER 4: HLT BASE")]
    public Vector2 hltBaseOffset = Vector2.zero;
    public Color hltBaseOutlineColor = new Color(1f, 0.5f, 0f, 1f);
    [Range(0f, 1f)] public float hltBaseOutlineWidth = 0.15f;

    [Header("LAYER 2: MIDDLE")]
    public Vector2 midOffset = Vector2.zero;
    public Color midFaceColor = new Color(1f, 0.5f, 0f, 1f);
    public Color midOutlineColor = new Color(1f, 0.5f, 0f, 1f);
    [Range(0f, 1f)] public float midOutlineWidth = 0.05f;

    [Header("LAYER 3: BOTTOM & SHADOW")]
    public Vector2 botOffset = Vector2.zero;
    public Color botFaceColor = new Color(0.35f, 0f, 0f, 1f);
    public Color botOutlineColor = new Color(0.35f, 0f, 0f, 1f);
    [Range(0f, 1f)] public float botOutlineWidth = 0.25f;
    [Space]
    public Color shadowColor = new Color(0f, 0f, 0f, 1f);
    public Vector2 shadowOffset = new Vector2(0f, -0.05f);
    [Range(-1f, 1f)] public float shadowSpread = 0.1f;
    [Range(0f, 1f)] public float shadowSoftness = 0f;

    private TMP_Text _master;
    private static readonly int OutlineColorID = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthID = Shader.PropertyToID("_OutlineWidth");
    private static readonly int FaceDilateID = Shader.PropertyToID("_FaceDilate");
    private static readonly int FaceTexID = Shader.PropertyToID("_FaceTex");
    private static readonly int UnderlayColorID = Shader.PropertyToID("_UnderlayColor");
    private static readonly int UnderlayOffsetXID = Shader.PropertyToID("_UnderlayOffsetX");
    private static readonly int UnderlayOffsetYID = Shader.PropertyToID("_UnderlayOffsetY");
    private static readonly int UnderlayDilateID = Shader.PropertyToID("_UnderlayDilate");
    private static readonly int UnderlaySoftnessID = Shader.PropertyToID("_UnderlaySoftness");

    private void Update()
    {
        if (_master == null) _master = GetComponent<TMP_Text>();
        if (_master == null) return;

        // Ensure master text doesn't render itself
        if (_master.maxVisibleCharacters != 0) _master.maxVisibleCharacters = 0;

        SyncAllLayers();
    }

    private void SyncAllLayers()
    {
        // Define hierarchy and layer order
        var bot = GetOrCreateLayer("Layer_3_Bottom", 0);
        var mid = GetOrCreateLayer("Layer_2_Middle", 1);
        var hltBase = GetOrCreateLayer("Layer_4_HltBase", 2);
        var hlt = GetOrCreateLayer("Layer_0_Highlight", 3);
        var top = GetOrCreateLayer("Layer_1_Top", 4);
        var mask = GetOrCreateLayer("Layer_1_Mask", 5);

        Material masterMat = _master.fontSharedMaterial;
        if (masterMat == null) return;
        Texture goldTex = masterMat.GetTexture(FaceTexID);

        // 1. TOP LAYER: Restore gold texture and fix visibility
        SyncBase(top, topOffset, goldTex);
        top.color = Color.white; // Keep at full opacity for the texture to shine
        top.enableVertexGradient = false;

        // 2. MASK LAYER: Restore font atlas texture to fix gray blocks
        SyncBase(mask, maskOffset, null);
        mask.color = Color.white;
        ApplyProps(mask, Color.clear, 0f, 0f);
        SetupMaskComponent(mask.gameObject);
        UpdateShineEffectsAlpha(mask.transform);

        // 3. HIGHLIGHT LAYER: Uses the gold texture as base but applies highlight color
        SyncBase(hlt, hltOffset, goldTex);
        hlt.color = hltColor;
        ApplyProps(hlt, hltColor, hltOutlineWidth, hltFaceDilate);

        // 4. HIGHLIGHT BASE LAYER
        SyncBase(hltBase, hltBaseOffset, null);
        hltBase.color = hltBaseOutlineColor;
        ApplyProps(hltBase, hltBaseOutlineColor, hltBaseOutlineWidth, 0);

        // 5. MIDDLE LAYER
        SyncBase(mid, midOffset, null);
        mid.color = midFaceColor;
        ApplyProps(mid, midOutlineColor, midOutlineWidth, 0);

        // 6. BOTTOM LAYER & SHADOW: Preserve underlay/shadow settings
        SyncBase(bot, botOffset, null);
        bot.color = botFaceColor;

        Material botMat = bot.fontSharedMaterial;
        if (botMat != null)
        {
            botMat.SetColor(OutlineColorID, botOutlineColor);
            botMat.SetFloat(OutlineWidthID, botOutlineWidth);
            botMat.EnableKeyword("UNDERLAY_ON");
            botMat.SetColor(UnderlayColorID, shadowColor);
            botMat.SetFloat(UnderlayOffsetXID, shadowOffset.x);
            botMat.SetFloat(UnderlayOffsetYID, shadowOffset.y);
            botMat.SetFloat(UnderlayDilateID, shadowSpread);
            botMat.SetFloat(UnderlaySoftnessID, shadowSoftness);
        }
    }

    private void SyncBase(TMP_Text target, Vector2 offset, Texture customTex)
    {
        if (target == null) return;

        // Sync basic TMP properties
        target.text = _master.text;
        target.font = _master.font;
        target.fontSize = _master.fontSize;
        target.fontStyle = _master.fontStyle;
        target.alignment = _master.alignment;
        target.lineSpacing = _master.lineSpacing;
        target.characterSpacing = _master.characterSpacing;
        target.wordSpacing = _master.wordSpacing;
        target.paragraphSpacing = _master.paragraphSpacing;
        target.horizontalMapping = _master.horizontalMapping;
        target.verticalMapping = _master.verticalMapping;
        target.enableAutoSizing = _master.enableAutoSizing;
        target.fontSizeMin = _master.fontSizeMin;
        target.fontSizeMax = _master.fontSizeMax;
        target.margin = _master.margin;
        target.extraPadding = true;
        target.raycastTarget = false;

        // RectTransform sync
        RectTransform rt = target.rectTransform;
        RectTransform mRT = _master.rectTransform;
        rt.anchorMin = mRT.anchorMin;
        rt.anchorMax = mRT.anchorMax;
        rt.pivot = mRT.pivot;
        rt.sizeDelta = mRT.sizeDelta;
        rt.anchoredPosition = offset;

        // Material instance management
        if (target.fontSharedMaterial == null || target.fontSharedMaterial == _master.fontSharedMaterial || !target.fontSharedMaterial.name.Contains("(Clone)"))
        {
            target.fontSharedMaterial = new Material(_master.fontSharedMaterial);
        }

        // Only apply texture if specifically provided, otherwise keep default font atlas
        if (customTex != null)
        {
            target.fontSharedMaterial.SetTexture(FaceTexID, customTex);
        }
    }

    private void ApplyProps(TMP_Text target, Color outCol, float outWidth, float dilate)
    {
        if (target == null || target.fontSharedMaterial == null) return;
        target.fontSharedMaterial.SetColor(OutlineColorID, outCol);
        target.fontSharedMaterial.SetFloat(OutlineWidthID, outWidth);
        target.fontSharedMaterial.SetFloat(FaceDilateID, dilate);
    }

    private void SetupMaskComponent(GameObject go)
    {
        if (!go.GetComponent<Mask>())
        {
            Mask m = go.AddComponent<Mask>();
            m.showMaskGraphic = false;
        }
    }

    private void UpdateShineEffectsAlpha(Transform maskTransform)
    {
        for (int i = 0; i < maskTransform.childCount; i++)
        {
            Transform child = maskTransform.GetChild(i);
            if (child != null && child.name.Contains("Shine"))
            {
                Image img = child.GetComponent<Image>();
                if (img != null)
                {
                    Color c = img.color;
                    c.a = shineAlpha;
                    img.color = c;
                }
            }
        }
    }

    private TMP_Text GetOrCreateLayer(string name, int index)
    {
        Transform t = transform.Find(name);
        if (t == null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(this.transform, false);
            TMP_Text tmp = go.AddComponent<TextMeshProUGUI>();
            t = go.transform;
        }
        if (t.GetSiblingIndex() != index) t.SetSiblingIndex(index);
        return t.GetComponent<TMP_Text>();
    }
}
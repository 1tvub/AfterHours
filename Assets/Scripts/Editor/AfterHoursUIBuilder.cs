using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editör aracı: Kairo'nun UI tasarım sistemini (AfterHours_Claude_UI_Spec.md) sahneye kurar.
// Menü: AfterHours > Arayüzü Kur (UI v2)
// - Mevcut arayüze ve oyun scriptlerine DOKUNMAZ.
// - Her şeyi Canvas altında "UI_v2" adlı yeni bir objeye kurar; gruplar kapalı başlar.
// - Ölçüler 1920x1080 referansında, sol üst köşeden (x sağa, y aşağı).
public static class AfterHoursUIBuilder
{
    // ---------- Renk token'ları ----------
    static readonly Color MAT          = Hex(0x211A16, 255);
    static readonly Color PANEL        = Hex(0x211A16, 246);
    static readonly Color CARD         = Hex(0x392B24, 255);
    static readonly Color NOTE         = Hex(0x2A211C, 255);
    static readonly Color WOOD         = Hex(0x79523A, 255);
    static readonly Color CREAM        = Hex(0xE7D6B5, 255);
    static readonly Color MUTED        = Hex(0xC9B99F, 255);
    static readonly Color AMBER        = Hex(0xCB914C, 255);
    static readonly Color HOVER        = Hex(0xDDAA67, 255);
    static readonly Color PRESS        = Hex(0xB77B3C, 255);
    static readonly Color SUCCESS      = Hex(0xA7C5AA, 255);
    static readonly Color BLUE         = Hex(0x384C64, 255);
    static readonly Color SECOND_PRESS = Hex(0x2A211C, 255);
    static readonly Color DISABLED_BG  = Hex(0x403631, 255);
    static readonly Color SCRIM        = Hex(0x100D0B, 184);
    static readonly Color DIALOG_SCRIM = Hex(0x100D0B, 38);
    static readonly Color SHADOW       = Hex(0x000000, 115);

    static TMP_FontAsset interRegular, interBold, playfair;

    [MenuItem("AfterHours/Arayüzü Kur (UI v2)")]
    public static void Kur()
    {
        interRegular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/inter/Inter_400Regular SDF.asset");
        interBold    = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/inter/Inter_700Bold SDF.asset");
        playfair     = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/playfair-display/PlayfairDisplay_700Bold SDF.asset");

        if (interRegular == null || interBold == null || playfair == null)
        {
            EditorUtility.DisplayDialog("AfterHours UI", "Font assetleri bulunamadı. Assets/Fonts klasöründeki SDF dosyalarını kontrol et.", "Tamam");
            return;
        }

        Canvas canvas = AnaCanvasiBul();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("AfterHours UI", "Sahnede Screen Space - Overlay bir Canvas bulunamadı.", "Tamam");
            return;
        }

        Transform eski = canvas.transform.Find("UI_v2");
        if (eski != null)
        {
            if (!EditorUtility.DisplayDialog("AfterHours UI", "UI_v2 zaten var. Silip yeniden kurulsun mu?", "Evet, yeniden kur", "Vazgeç")) return;
            Undo.DestroyObjectImmediate(eski.gameObject);
        }

        // Canvas Scaler: 1920x1080, Match 0.5
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            Undo.RecordObject(scaler, "Canvas Scaler");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        RectTransform root = Grup("UI_v2", canvas.transform, true);
        root.SetAsLastSibling();

        HudKur(root);
        BildirimKur(root);
        KonusmaKur(root);
        SonucKur(root);
        AcilisKur(root);

        Undo.RegisterCreatedObjectUndo(root.gameObject, "AfterHours UI v2");
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = root.gameObject;

        EditorUtility.DisplayDialog("AfterHours UI",
            "UI_v2 kuruldu. Gruplar şimdilik kapalı; oyunda hiçbir şey değişmedi.\nSahneyi kaydetmeyi unutma (Ctrl+S).", "Tamam");
    }

    // ---------- Ekranlar ----------

    static void HudKur(RectTransform root)
    {
        RectTransform hud = Grup("HUD", root, false);

        // Görev paneli
        RectTransform q = Panel("QuestPanel", hud, "TL", 36, 32, 548, 264, PANEL, WOOD, true);
        Kutu("QuestAccent", q, 36, 32, 36, 32, 4, 264, AMBER);
        Yazi("Loop", q, 36, 32, 60, 48, 500, 28, "GÜN 1  ·  DÖNGÜ 1", interBold, 20, AMBER, "left");
        Yazi("QuestTitle", q, 36, 32, 60, 84, 500, 40, "DJ ile konuş", interBold, 28, CREAM, "left");
        Yazi("Goal1", q, 36, 32, 60, 140, 500, 32, "Etkinlik hakkında bilgi al.", interRegular, 23, MUTED, "left");
        Yazi("Goal2", q, 36, 32, 60, 178, 500, 32, "Süre konuşma bitince başlar.", interRegular, 23, MUTED, "left");
        Kutu("QuestDivider", q, 36, 32, 60, 224, 500, 2, WOOD);
        Yazi("Hint", q, 36, 32, 60, 240, 500, 36, "[H]  İpucu", interBold, 22, AMBER, "left");
        TextMeshProUGUI hintBody = Yazi("HintBody", q, 36, 32, 60, 281, 500, 56, "", interRegular, 21, MUTED, "left", true);
        hintBody.gameObject.SetActive(false);

        // Sayaç
        RectTransform t = Panel("TimerPanel", hud, "TC", 840, 20, 240, 88, PANEL, WOOD, true);
        Yazi("TimerLabel", t, 840, 20, 856, 26, 208, 24, "KEŞİF", interBold, 18, MUTED, "center");
        Yazi("TimerValue", t, 840, 20, 856, 50, 208, 56, "—:—", interBold, 46, CREAM, "center");

        // Etkileşim ipucu (yalnızca geçerli etkileşim varsa görünür)
        RectTransform p = Panel("Prompt", hud, "BC", 690, 918, 540, 64, PANEL, WOOD, true);
        RectTransform key = Panel("PromptKey", p, 690, 918, 702, 928, 64, 44, BLUE, WOOD, false);
        Yazi("KeyText", key, 702, 928, 702, 928, 64, 44, "F", interBold, 24, CREAM, "center");
        Yazi("PromptAction", p, 690, 918, 782, 928, 432, 44, "Al: Gece Yarısı Seti · 13.12", interBold, 24, CREAM, "left");
        p.gameObject.SetActive(false);

        // Kontrol şeridi
        RectTransform c = Panel("Controls", hud, "BL", 36, 1000, 1180, 48, PANEL, WOOD, false);
        Yazi("Control_WASD",  c, 36, 1000, 52,  1008, 160, 32, "WASD  Hareket", interRegular, 18, CREAM, "left");
        Yazi("Control_Shift", c, 36, 1000, 220, 1008, 128, 32, "Shift  Koş", interRegular, 18, CREAM, "left");
        Yazi("Control_F",     c, 36, 1000, 356, 1008, 226, 32, "F  Al / Bırak / Yerleştir", interRegular, 18, CREAM, "left");
        Yazi("Control_E",     c, 36, 1000, 590, 1008, 218, 32, "E  Konuş / Teslim", interRegular, 18, CREAM, "left");
        Yazi("Control_H",     c, 36, 1000, 816, 1008, 127, 32, "H  İpucu", interRegular, 18, CREAM, "left");
        Yazi("Control_R",     c, 36, 1000, 951, 1008, 225, 32, "R  Yeniden dene", interRegular, 18, CREAM, "left");
    }

    // Spec'te yok: "GÖREV BAŞLADI", "SES KONTROLÜ" gibi kısa bildirimler için sayaç altında şerit
    static void BildirimKur(RectTransform root)
    {
        RectTransform n = Panel("Notice", root, "TC", 610, 124, 700, 56, PANEL, WOOD, true);
        Yazi("NoticeText", n, 610, 124, 626, 124, 668, 56, "GÖREV BAŞLADI · 90 saniye", interBold, 24, CREAM, "center");
        n.gameObject.SetActive(false);
    }

    static void KonusmaKur(RectTransform root)
    {
        RectTransform d = Grup("Dialogue", root, false);
        Kaplama("DialogueScrim", d, DIALOG_SCRIM, false);

        RectTransform panel = Panel("DialoguePanel", d, "BC", 320, 794, 1280, 248, PANEL, WOOD, true);
        Kutu("DialogueAccent", panel, 320, 794, 320, 794, 1280, 4, AMBER);
        Yazi("Speaker", panel, 320, 794, 360, 814, 1200, 38, "DJ", interBold, 28, AMBER, "left");
        Yazi("DialogueText", panel, 320, 794, 360, 866, 1200, 100,
             "Bu akşamki yayın için doğru kaydı hazırlamalıyız.", interRegular, 30, CREAM, "left", true);
        Kutu("DialogueRule", panel, 320, 794, 360, 982, 1200, 2, WOOD);
        Yazi("Continue", panel, 320, 794, 1210, 994, 350, 32, "[E]  Devam et", interBold, 23, AMBER, "right");
    }

    static void SonucKur(RectTransform root)
    {
        RectTransform r = Grup("Result", root, false);
        Kaplama("ResultScrim", r, SCRIM, true);

        RectTransform card = Panel("ResultCard", r, "C", 480, 228, 960, 624, CARD, WOOD, true);
        Kutu("AccentTop", card, 480, 228, 480, 228, 960, 4, AMBER);
        Yazi("Title", card, 480, 228, 524, 256, 872, 88, "Gün 1 tamamlandı", playfair, 56, CREAM, "left");
        Yazi("Description", card, 480, 228, 524, 348, 872, 56, "Doğru kayıtla yayın başladı.", interRegular, 26, MUTED, "left", true);
        Kutu("Rule", card, 480, 228, 524, 420, 872, 2, WOOD);
        Yazi("ResultGoal1", card, 480, 228, 524, 436, 872, 42, "[x]  Afişteki kayıt DJ'e ulaşsın", interBold, 25, SUCCESS, "left");
        Yazi("ResultGoal2", card, 480, 228, 524, 484, 872, 42, "[x]  Teknisyen kablosunu alsın", interBold, 25, SUCCESS, "left");

        RectTransform note = Panel("NoteBox", card, 480, 228, 524, 548, 872, 128, NOTE, WOOD, false);
        Kutu("NoteAccent", note, 524, 548, 524, 548, 4, 128, AMBER);
        Yazi("NoteLabel", note, 524, 548, 548, 560, 824, 28, "HİKÂYE", interBold, 18, AMBER, "left");
        Yazi("NoteText", note, 524, 548, 548, 596, 824, 64, "DJ afişe bakıp bir an duraksadı.", interRegular, 24, CREAM, "left", true);

        Buton("Retry",    card, 480, 228, 524,  748, 280, 64, "Yeniden dene [R]", false);
        Buton("NextDay",  card, 480, 228, 820,  748, 280, 64, "Sonraki gün", true);
        Buton("MainMenu", card, 480, 228, 1116, 748, 280, 64, "Ana menü", false);
    }

    static void AcilisKur(RectTransform root)
    {
        RectTransform a = Grup("Intro", root, false);
        Kaplama("IntroBackground", a, MAT, true);

        TextMeshProUGUI baslik = Yazi("GameTitle", a, "C", 240, 344, 1440, 166, "AFTER HOURS", playfair, 116, CREAM, "center");
        baslik.characterSpacing = 0;
        Kutu("TitleRule", a, "C", 800, 524, 320, 2, AMBER);
        Yazi("DayTitle", a, "C", 360, 548, 1200, 56, "Gün 1 — Sıradan Bir Gün", interRegular, 34, AMBER, "center");
        Buton("Start", a, "C", 800, 668, 320, 72, "[Enter] Başla", true);
    }

    // ---------- Yardımcılar ----------

    static Color Hex(int rgb, int a)
    {
        return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a / 255f);
    }

    static Canvas AnaCanvasiBul()
    {
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
        {
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay) return c;
        }
        return null;
    }

    static RectTransform Yeni(string ad, Transform parent)
    {
        GameObject go = new GameObject(ad, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void TamEkran(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Ekran köküne yerleşim (TL / TC / BL / BC / C)
    static void KokYerlesim(RectTransform rt, string anchor, float x, float y, float w, float h)
    {
        Vector2 a;
        Vector2 pos;
        switch (anchor)
        {
            case "TL": a = new Vector2(0f, 1f);   pos = new Vector2(x, -y); break;
            case "TC": a = new Vector2(0.5f, 1f); pos = new Vector2(x + w / 2f - 960f, -y); break;
            case "BL": a = new Vector2(0f, 0f);   pos = new Vector2(x, 1080f - y - h); break;
            case "BC": a = new Vector2(0.5f, 0f); pos = new Vector2(x + w / 2f - 960f, 1080f - y - h); break;
            default:   a = new Vector2(0.5f, 0.5f); pos = new Vector2(x + w / 2f - 960f, 540f - y - h / 2f); break;
        }
        rt.anchorMin = a;
        rt.anchorMax = a;
        rt.pivot = a;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(w, h);
    }

    // Parent içi yerleşim (TL*): ekran koordinatından parent'ın sol üstünü çıkar
    static void CocukYerlesim(RectTransform rt, float px, float py, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x - px, -(y - py));
        rt.sizeDelta = new Vector2(w, h);
    }

    static RectTransform Grup(string ad, Transform parent, bool aktif)
    {
        RectTransform rt = Yeni(ad, parent);
        TamEkran(rt);
        rt.gameObject.SetActive(aktif);
        return rt;
    }

    static Image ImageEkle(RectTransform rt, Color renk, bool raycast)
    {
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = renk;
        img.raycastTarget = raycast;
        return img;
    }

    static void Kaplama(string ad, RectTransform parent, Color renk, bool raycast)
    {
        RectTransform rt = Yeni(ad, parent);
        TamEkran(rt);
        ImageEkle(rt, renk, raycast);
    }

    // Çerçeveli panel: dış Image = kenarlık, içte 2 px içeriden dolgu
    static RectTransform PanelOlustur(string ad, Transform parent, Color dolgu, Color kenar, bool golge)
    {
        RectTransform rt = Yeni(ad, parent);
        ImageEkle(rt, kenar, false);
        if (golge)
        {
            Shadow s = rt.gameObject.AddComponent<Shadow>();
            s.effectColor = SHADOW;
            s.effectDistance = new Vector2(4f, -4f);
            s.useGraphicAlpha = true;
        }

        RectTransform fill = Yeni("Fill", rt);
        TamEkran(fill);
        fill.offsetMin = new Vector2(2f, 2f);
        fill.offsetMax = new Vector2(-2f, -2f);
        ImageEkle(fill, dolgu, false);
        return rt;
    }

    static RectTransform Panel(string ad, Transform parent, string anchor, float x, float y, float w, float h, Color dolgu, Color kenar, bool golge)
    {
        RectTransform rt = PanelOlustur(ad, parent, dolgu, kenar, golge);
        KokYerlesim(rt, anchor, x, y, w, h);
        return rt;
    }

    static RectTransform Panel(string ad, Transform parent, float px, float py, float x, float y, float w, float h, Color dolgu, Color kenar, bool golge)
    {
        RectTransform rt = PanelOlustur(ad, parent, dolgu, kenar, golge);
        CocukYerlesim(rt, px, py, x, y, w, h);
        return rt;
    }

    static void Kutu(string ad, Transform parent, float px, float py, float x, float y, float w, float h, Color renk)
    {
        RectTransform rt = Yeni(ad, parent);
        CocukYerlesim(rt, px, py, x, y, w, h);
        ImageEkle(rt, renk, false);
    }

    static void Kutu(string ad, Transform parent, string anchor, float x, float y, float w, float h, Color renk)
    {
        RectTransform rt = Yeni(ad, parent);
        KokYerlesim(rt, anchor, x, y, w, h);
        ImageEkle(rt, renk, false);
    }

    static TextMeshProUGUI YaziOlustur(RectTransform rt, string metin, TMP_FontAsset font, float boyut, Color renk, string hiza, bool sar)
    {
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = metin;
        t.fontSize = boyut;
        t.enableAutoSizing = false;
        t.fontStyle = FontStyles.Normal;
        t.color = renk;
        t.raycastTarget = false;
        t.margin = Vector4.zero;
        t.textWrappingMode = sar ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        t.alignment = hiza == "center" ? TextAlignmentOptions.Center
                    : hiza == "right" ? TextAlignmentOptions.MidlineRight
                    : TextAlignmentOptions.MidlineLeft;
        return t;
    }

    static TextMeshProUGUI Yazi(string ad, Transform parent, float px, float py, float x, float y, float w, float h,
                                string metin, TMP_FontAsset font, float boyut, Color renk, string hiza, bool sar = false)
    {
        RectTransform rt = Yeni(ad, parent);
        CocukYerlesim(rt, px, py, x, y, w, h);
        return YaziOlustur(rt, metin, font, boyut, renk, hiza, sar);
    }

    static TextMeshProUGUI Yazi(string ad, Transform parent, string anchor, float x, float y, float w, float h,
                                string metin, TMP_FontAsset font, float boyut, Color renk, string hiza, bool sar = false)
    {
        RectTransform rt = Yeni(ad, parent);
        KokYerlesim(rt, anchor, x, y, w, h);
        return YaziOlustur(rt, metin, font, boyut, renk, hiza, sar);
    }

    // Buton: dış kenarlık + iç dolgu (Color Tint hedefi) + yazı
    static Button ButonOlustur(RectTransform rt, string etiket, bool birincil)
    {
        ImageEkle(rt, birincil ? AMBER : WOOD, true);

        RectTransform fill = Yeni("Fill", rt);
        TamEkran(fill);
        fill.offsetMin = new Vector2(2f, 2f);
        fill.offsetMax = new Vector2(-2f, -2f);
        Image ic = ImageEkle(fill, Color.white, true);

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = ic;
        ColorBlock cb = b.colors;
        cb.normalColor      = birincil ? AMBER : CARD;
        cb.highlightedColor = birincil ? HOVER : WOOD;
        cb.selectedColor    = birincil ? HOVER : WOOD;
        cb.pressedColor     = birincil ? PRESS : SECOND_PRESS;
        cb.disabledColor    = DISABLED_BG;
        cb.colorMultiplier  = 1f;
        cb.fadeDuration     = 0.06f;
        b.colors = cb;

        RectTransform yazi = Yeni("Label", rt);
        TamEkran(yazi);
        YaziOlustur(yazi, etiket, interBold, 24, birincil ? MAT : CREAM, "center", false);
        return b;
    }

    static Button Buton(string ad, Transform parent, float px, float py, float x, float y, float w, float h, string etiket, bool birincil)
    {
        RectTransform rt = Yeni(ad, parent);
        CocukYerlesim(rt, px, py, x, y, w, h);
        return ButonOlustur(rt, etiket, birincil);
    }

    static Button Buton(string ad, Transform parent, string anchor, float x, float y, float w, float h, string etiket, bool birincil)
    {
        RectTransform rt = Yeni(ad, parent);
        KokYerlesim(rt, anchor, x, y, w, h);
        return ButonOlustur(rt, etiket, birincil);
    }
}

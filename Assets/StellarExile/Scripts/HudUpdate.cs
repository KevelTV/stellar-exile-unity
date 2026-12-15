using UnityEngine;
using UnityEngine.UI;

// Окно обновления игры и кнопка с номером версии. Часть Hud. Логика в AppUpdater.cs
public partial class Hud
{
    AppUpdater updater;
    RectTransform updateOverlay;
    Text updateTitle, updateBody, versionText;
    Image updateBar, versionDot;
    StellarButton updateButtonA, updateButtonB;

    // Маленькая кнопка с версией справа под шапкой: тап проверяет обновления
    void BuildVersionButton(RectTransform parent)
    {
        var rt = Fx.UI("VersionButton", parent);
        Put(rt, TopRight, TopRight, new Vector2(-24f, -TopH - 12f), new Vector2(220f, 44f));
        var bg = rt.gameObject.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.35f);
        rt.gameObject.AddComponent<Button>().onClick.AddListener(() => updater?.Check(true));

        versionText = MakeText(rt, "v" + Application.version + " >", 22, Grey);
        Fx.Stretch(versionText.rectTransform);

        var dot = Fx.UI("Dot", rt);
        Put(dot, TopRight, TopRight, new Vector2(-4f, -4f), new Vector2(18f, 18f));
        versionDot = dot.gameObject.AddComponent<Image>();
        versionDot.color = Fx.Red;
        versionDot.raycastTarget = false;
        versionDot.gameObject.SetActive(false);
    }

    // Окно поверх всего: новая версия, скачивание, установка, ошибки
    void BuildUpdatePanel()
    {
        updateOverlay = Fx.UI("UpdateOverlay", root);
        Fx.Stretch(updateOverlay);
        updateOverlay.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);   // затемнение и блокировка касаний

        var card = Fx.UI("Card", updateOverlay);
        Put(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940f, 600f));
        card.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.08f, 0.14f, 0.98f);
        var line = card.gameObject.AddComponent<Outline>();
        line.effectColor = new Color(Fx.Cyan.r, Fx.Cyan.g, Fx.Cyan.b, 0.6f);
        line.effectDistance = new Vector2(3f, -3f);

        updateTitle = MakeText(card, "", 40, Color.white, TextAnchor.MiddleLeft);
        Put(updateTitle.rectTransform, TopLeft, TopLeft, new Vector2(32f, -24f), new Vector2(876f, 56f));

        updateBody = MakeText(card, "", 28, Grey, TextAnchor.UpperLeft);
        updateBody.horizontalOverflow = HorizontalWrapMode.Wrap;
        Put(updateBody.rectTransform, TopLeft, TopLeft, new Vector2(32f, -100f), new Vector2(876f, 300f));

        var barBg = Fx.UI("Bar", card);
        Put(barBg, TopLeft, TopLeft, new Vector2(32f, -410f), new Vector2(876f, 24f));
        barBg.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.05f, 0.09f, 0.95f);
        var fill = Fx.UI("Fill", barBg);
        Fx.Stretch(fill, 3f);
        updateBar = fill.gameObject.AddComponent<Image>();
        updateBar.color = Fx.Cyan;
        updateBar.type = Image.Type.Filled;
        updateBar.fillMethod = Image.FillMethod.Horizontal;
        updateBar.fillOrigin = (int)Image.OriginHorizontal.Left;

        updateButtonA = StellarButton.Create(card, font, "");
        Put((RectTransform)updateButtonA.transform, BottomLeft, BottomLeft, new Vector2(32f, 28f), new Vector2(420f, 96f));
        updateButtonA.Clicked += OnUpdatePrimary;
        updateButtonB = StellarButton.Create(card, font, "");
        updateButtonB.Tint = Muted;
        Put((RectTransform)updateButtonB.transform, BottomRight, BottomRight, new Vector2(-32f, 28f), new Vector2(420f, 96f));
        updateButtonB.Clicked += () => updater?.Dismiss();

        updateOverlay.gameObject.SetActive(false);
    }

    public void BindUpdater(AppUpdater u)
    {
        updater = u;
        u.Changed += RefreshUpdate;
        RefreshUpdate();
    }

    void OnUpdatePrimary()
    {
        if (updater == null) return;
        switch (updater.Current)
        {
            case AppUpdater.State.Available: updater.StartDownload(); break;
            case AppUpdater.State.Ready:
            case AppUpdater.State.NeedPermission: updater.Install(); break;
            case AppUpdater.State.Error: updater.Retry(); break;
        }
    }

    void RefreshUpdate()
    {
        var u = updater;
        if (u == null || updateOverlay == null) return;

        if (versionDot != null) versionDot.gameObject.SetActive(u.HasUpdate);
        if (versionText != null) versionText.color = u.HasUpdate ? Fx.Amber : Grey;

        // Ручная проверка: «обновлений нет» показываем подписью, окно не нужно
        if (u.Current == AppUpdater.State.UpToDate) FloatText("Установлена последняя версия", Fx.Cyan);

        var st = u.Current;
        bool show = st == AppUpdater.State.Available || st == AppUpdater.State.Downloading || st == AppUpdater.State.Ready ||
                    st == AppUpdater.State.NeedPermission || st == AppUpdater.State.Installing || st == AppUpdater.State.Error;
        updateOverlay.gameObject.SetActive(show);
        if (!show) return;

        string name = u.Latest != null ? u.Latest.versionName : "";
        string mb = u.Latest != null && u.Latest.size > 0 ? "  ·  " + (u.Latest.size / 1048576f).ToString("0.0") + " МБ" : "";
        bool canClose = !u.Mandatory || st == AppUpdater.State.Error;
        string primary = null, secondary = canClose ? "ПОЗЖЕ" : null;

        switch (st)
        {
            case AppUpdater.State.Available:
                updateTitle.text = "ДОСТУПНО ОБНОВЛЕНИЕ";
                updateBody.text = "Версия " + name + mb + "\n\n" + (u.Latest.notes ?? "") +
                                  "\n\nСохранения останутся." + (u.Mandatory ? "\nЭто обновление обязательное." : "");
                primary = "ОБНОВИТЬ";
                break;
            case AppUpdater.State.Downloading:
                updateTitle.text = "СКАЧИВАНИЕ";
                updateBody.text = "Скачано " + Mathf.RoundToInt(u.Progress * 100f) + "%\nНе закрывай игру до конца загрузки.";
                secondary = null;
                break;
            case AppUpdater.State.Ready:
                updateTitle.text = "ГОТОВО К УСТАНОВКЕ";
                updateBody.text = "Обновление скачано. Нажми «УСТАНОВИТЬ»: Android спросит подтверждение, игра перезапустится, прогресс сохранится.";
                primary = "УСТАНОВИТЬ";
                break;
            case AppUpdater.State.NeedPermission:
                updateTitle.text = "НУЖНО РАЗРЕШЕНИЕ";
                updateBody.text = "Разреши игре устанавливать обновления: включи переключатель на открывшейся странице и вернись в игру.";
                primary = "ОТКРЫТЬ НАСТРОЙКИ";
                break;
            case AppUpdater.State.Installing:
                updateTitle.text = "УСТАНОВКА";
                updateBody.text = string.IsNullOrEmpty(u.Message) ? "Подтверди установку в системном окне" : u.Message;
                secondary = null;
                break;
            default:
                updateTitle.text = "ОШИБКА";
                updateBody.text = u.Message;
                primary = "ПОВТОРИТЬ";
                secondary = "ЗАКРЫТЬ";
                break;
        }

        updateBar.transform.parent.gameObject.SetActive(st == AppUpdater.State.Downloading);
        updateBar.fillAmount = u.Progress;
        SetUpdateButton(updateButtonA, primary);
        SetUpdateButton(updateButtonB, secondary);
    }

    static void SetUpdateButton(StellarButton b, string label)
    {
        b.gameObject.SetActive(label != null);
        if (label != null) b.Label.text = label;
    }
}

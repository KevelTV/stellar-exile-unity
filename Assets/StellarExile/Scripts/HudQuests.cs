using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Окно заданий: главы, ежедневные задания с сундуками активности и награда за вход.
// Часть Hud: пользуется его помощниками (MakeText, MakeRow, Put) и общим шрифтом.
// Логика и таблицы наград лежат в Quests.cs
public partial class Hud
{
    public const int QuestTabChapter = 0, QuestTabDaily = 1, QuestTabLogin = 2;

    // Игрок нажал «Забрать»: категория (Quests.Cat*) и номер задания
    public event Action<int, int> QuestClaimClicked;

    const int QuestRowPool = 24;    // строк с запасом: самый длинный список не должен её превышать

    RectTransform questPanel, questContent;
    Text questHeader;
    Image questDot;                 // красная точка на полосе задания: ждёт награда
    int questTab;
    readonly StellarButton[] questTabButtons = new StellarButton[3];
    readonly List<Row> questRows = new List<Row>();
    readonly int[] questRowCat = new int[QuestRowPool];
    readonly int[] questRowIdx = new int[QuestRowPool];

    void BuildQuestPanel()
    {
        questPanel = Fx.UI("Quests", root);
        Fx.Stretch(questPanel);
        questPanel.offsetMin = new Vector2(0f, NavH);
        questPanel.offsetMax = new Vector2(0f, -TopH);
        questPanel.gameObject.AddComponent<Image>().color = new Color(Fx.Panel.r, Fx.Panel.g, Fx.Panel.b, 0.97f);

        var title = MakeText(questPanel, "ЗАДАНИЯ", 44, Color.white, TextAnchor.MiddleLeft);
        Put(title.rectTransform, TopLeft, TopLeft, new Vector2(40f, -30f), new Vector2(600f, 60f));

        var close = StellarButton.Create(questPanel, font, "X");
        close.Tint = Muted;
        Put((RectTransform)close.transform, TopRight, TopRight, new Vector2(-30f, -24f), new Vector2(80f, 72f));
        close.Clicked += HideQuests;

        string[] names = { "ГЛАВА", "ЕЖЕДНЕВНЫЕ", "ВХОД" };
        for (int i = 0; i < 3; i++)
        {
            int tab = i;
            var b = StellarButton.Create(questPanel, font, names[i]);
            b.Label.fontSize = 26;
            Put((RectTransform)b.transform, TopLeft, TopLeft, new Vector2(40f + i * 320f, -110f), new Vector2(300f, 70f));
            b.Clicked += () => { questTab = tab; RefreshQuests(); };
            questTabButtons[i] = b;
        }

        questHeader = MakeText(questPanel, "", 26, Fx.Amber, TextAnchor.MiddleLeft);
        Put(questHeader.rectTransform, TopLeft, TopLeft, new Vector2(40f, -190f), new Vector2(1000f, 40f));

        // Прокручиваемый список: окно с маской и длинное содержимое внутри
        var view = Fx.UI("Viewport", questPanel);
        Fx.Stretch(view);
        view.offsetMax = new Vector2(0f, -240f);
        view.gameObject.AddComponent<RectMask2D>();
        view.gameObject.AddComponent<Image>().color = Color.clear;   // принимает касания для прокрутки

        questContent = Fx.UI("Content", view);
        questContent.anchorMin = new Vector2(0f, 1f);
        questContent.anchorMax = new Vector2(1f, 1f);
        questContent.pivot = new Vector2(0.5f, 1f);
        questContent.anchoredPosition = Vector2.zero;
        questContent.sizeDelta = Vector2.zero;

        var scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = view;
        scroll.content = questContent;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Elastic;
        scroll.scrollSensitivity = 40f;

        for (int i = 0; i < QuestRowPool; i++)
        {
            int slot = i;
            questRows.Add(MakeRow(questContent, i, () => QuestClaimClicked?.Invoke(questRowCat[slot], questRowIdx[slot])));
        }
        questPanel.gameObject.SetActive(false);
    }

    public void ShowQuests(int tab = QuestTabChapter)
    {
        if (state == null) return;
        HideBuildingCard();
        questTab = tab;
        questPanel.gameObject.SetActive(true);
        RefreshQuests();
    }

    public void HideQuests()
    {
        if (questPanel != null) questPanel.gameObject.SetActive(false);
    }

    // Красная точка на полосе задания и обновление открытого окна
    void UpdateQuestWidgets(GameState s)
    {
        if (questDot != null) questDot.gameObject.SetActive(Quests.ClaimableCount(s) > 0);
        if (questPanel != null && questPanel.gameObject.activeSelf) RefreshQuests();
    }

    void RefreshQuests()
    {
        if (state == null) return;
        var s = state;
        Quests.Normalize(s);
        for (int i = 0; i < questTabButtons.Length; i++) questTabButtons[i].Tint = i == questTab ? Fx.Cyan : Muted;

        int n = questTab == QuestTabChapter ? FillChapters(s) : questTab == QuestTabDaily ? FillDaily(s) : FillLogin(s);

        for (int i = 0; i < questRows.Count; i++)
            questRows[i].title.transform.parent.gameObject.SetActive(i < n);
        questContent.sizeDelta = new Vector2(0f, n * RowStep + 20f);
    }

    // Строка списка: заголовок, прогресс, награда и кнопка. state: 0 можно забрать, 1 в процессе, 2 получено
    int QuestRow(int n, int cat, int idx, string title, string progress, string reward, int status)
    {
        var r = questRows[n];
        questRowCat[n] = cat;
        questRowIdx[n] = idx;
        r.title.text = title;
        r.line1.text = progress;
        r.line2.text = reward;
        SetBtn(r.button, status == 0 ? "ЗАБРАТЬ" : status == 1 ? "В ПРОЦЕССЕ" : "ПОЛУЧЕНО", status == 0);
        r.button.Pulse = status == 0;
        return n + 1;
    }

    int FillChapters(GameState s)
    {
        int n = 0;
        // Сначала то, что можно забрать, потом задания в процессе, внизу уже полученные
        for (int pass = 0; pass < 3; pass++)
            for (int i = 0; i < Quests.Chapters.Length && n < QuestRowPool; i++)
            {
                if (Quests.ChapterStatus(s, i) != pass) continue;
                var c = Quests.Chapters[i];
                int value = Mathf.Min(Quests.ChapterValue(s, i), c.Target);
                n = QuestRow(n, Quests.CatChapter, i, Quests.ChapterTitle(i),
                    "Прогресс: " + value + "/" + c.Target, "Награда: " + Quests.RewardText(c.Reward), pass);
            }
        questHeader.text = "ВЫПОЛНЕНО " + Quests.ChapterDone(s) + " / " + Quests.Chapters.Length;
        return n;
    }

    int FillDaily(GameState s)
    {
        int n = 0;
        for (int i = 0; i < Quests.Dailies.Length; i++)
        {
            var d = Quests.Dailies[i];
            int value = Mathf.Min(Quests.DailyValue(s, i), d.Target);
            int status = Quests.DailyClaimed(s, i) ? 2 : Quests.DailyReady(s, i) ? 0 : 1;
            n = QuestRow(n, Quests.CatDaily, i, d.Title,
                "Прогресс: " + value + "/" + d.Target + " · +" + d.Activity + " очков",
                "Награда: " + Quests.RewardText(d.Reward), status);
        }
        for (int k = 0; k < Quests.ChestAt.Length; k++)
        {
            int need = Quests.ChestAt[k];
            int status = Quests.ChestClaimed(s, k) ? 2 : Quests.ChestReady(s, k) ? 0 : 1;
            n = QuestRow(n, Quests.CatChest, k, "СУНДУК АКТИВНОСТИ: " + need + " очков",
                "Очки: " + Mathf.Min(s.qActivity, need) + "/" + need,
                "Награда: " + Quests.RewardText(Quests.ChestReward[k]), status);
        }
        questHeader.text = "АКТИВНОСТЬ СЕГОДНЯ: " + s.qActivity + " / " + Quests.ChestAt[Quests.ChestAt.Length - 1] +
                           " · задания обновятся завтра";
        return n;
    }

    int FillLogin(GameState s)
    {
        int next = Quests.LoginNext(s);
        int done = Quests.LoginDone(s);
        int n = 0;
        for (int d = 0; d < Quests.LoginReward.Length; d++)
        {
            int status = d < done ? 2 : d == next ? 0 : 1;
            string when = status == 2 ? "Получено" : status == 0 ? "Сегодня" : "Впереди";
            n = QuestRow(n, Quests.CatLogin, d, "ДЕНЬ " + (d + 1), when,
                "Награда: " + Quests.RewardText(Quests.LoginReward[d]), status);
        }
        questHeader.text = next >= 0 ? "НАГРАДА ЗА ВХОД ЖДЁТ ТЕБЯ" : "СЕГОДНЯ УЖЕ ПОЛУЧЕНО · заходи завтра";
        return n;
    }
}

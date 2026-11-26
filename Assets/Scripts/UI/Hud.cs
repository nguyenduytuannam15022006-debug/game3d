using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SunnyFarm
{
    /// <summary>Top and bottom game HUD: currencies, quests, seeds and shortcuts.</summary>
    public class Hud : MonoBehaviour
    {
        public FarmGame Game { get; private set; }
        public RectTransform Root { get; private set; }
        public RectTransform Effects { get; private set; }

        Text coinsText, gemsText, levelText, xpText, questTitle, questText, questProgress, seedHint;
        RectTransform xpFill;
        const float XpBarWidth = 148f;
        Image orderBadge;
        Button soundButton;
        Image soundIcon;
        readonly List<SeedSlot> seeds = new List<SeedSlot>();

        RectTransform toastRoot;
        CanvasGroup toastGroup;
        Text toastText;
        Image toastIcon;
        Coroutine toastRoutine;
        readonly Queue<ToastItem> toastQueue = new Queue<ToastItem>();

        public static Hud Create(FarmGame game, Transform parent)
        {
            var go = new GameObject("HUD", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var hud = go.AddComponent<Hud>();
            hud.Game = game;
            hud.Build();
            return hud;
        }

        void Build()
        {
            Root = (RectTransform)transform;
            Root.anchorMin = Vector2.zero;
            Root.anchorMax = Vector2.one;
            Root.offsetMin = Vector2.zero;
            Root.offsetMax = Vector2.zero;
            Root.gameObject.AddComponent<SafeAreaFitter>();

            BuildLevelCard();
            BuildCurrencies();
            BuildQuestCard();
            BuildSeedDock();
            BuildShortcuts();
            BuildEffects();
            BuildToast();

            Game.OnHudBuilt(this);
            RefreshAll();
        }

        // ---------------------------------------------------------------- top left

        void BuildLevelCard()
        {
            var fill = UIF.Card(Root, "LevelCard", new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -14), new Vector2(232, 66), UIF.Cream, UIF.WoodDark, true);
            var root = fill.transform.parent;

            var badge = UIF.ImageAt(root, "badge", Art.Circle, UIF.Gold, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(34, 0), new Vector2(52, 52));
            UIF.ImageAt(badge.transform, "star", Art.Icon("star"), Color.white, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(38, 38));
            levelText = UIF.LabelAt(root, "level", "Cấp 1", 21, UIF.TextDark, TextAnchor.MiddleLeft, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(66, 13), new Vector2(100, 30), true);

            var barBg = UIF.ImageAt(root, "xpBg", Art.Bar, new Color(.32f, .20f, .10f, .25f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(66, -17), new Vector2(XpBarWidth, 13), true);
            xpFill = UIF.ImageAt(barBg.transform, "xpFill", Art.Bar, UIF.Green, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(1, 0), new Vector2(XpBarWidth - 2, 10), true).rectTransform;
            xpText = UIF.LabelAt(root, "xpText", "0/50 XP", 12, UIF.TextDark, TextAnchor.MiddleRight, new Vector2(1, .5f), new Vector2(1, .5f), new Vector2(-13, 13), new Vector2(96, 24), true);
            xpText.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        // -------------------------------------------------------------- top right

        void BuildCurrencies()
        {
            // Coin pill.
            var coinFill = UIF.Card(Root, "Coins", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-262, -14), new Vector2(150, 52), UIF.Cream, UIF.GoldDark, true);
            var coinRoot = coinFill.transform.parent;
            UIF.ImageAt(coinRoot, "icon", Art.Icon("coin"), Color.white, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(27, 0), new Vector2(37, 37));
            coinsText = UIF.LabelAt(coinRoot, "text", "0", 21, UIF.TextDark, TextAnchor.MiddleLeft, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(49, 0), new Vector2(92, 34), true);
            coinsText.horizontalOverflow = HorizontalWrapMode.Overflow;

            // Gem pill.
            var gemFill = UIF.Card(Root, "Gems", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-136, -14), new Vector2(120, 52), UIF.Cream, new Color(.24f, .55f, .70f), true);
            var gemRoot = gemFill.transform.parent;
            UIF.ImageAt(gemRoot, "icon", Art.Icon("gem"), Color.white, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(26, 0), new Vector2(36, 36));
            gemsText = UIF.LabelAt(gemRoot, "text", "0", 21, UIF.TextDark, TextAnchor.MiddleLeft, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(47, 0), new Vector2(68, 34), true);
            gemsText.horizontalOverflow = HorizontalWrapMode.Overflow;

            soundButton = UIF.IconButton(Root, "Sound", "sound", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-78, -14), new Vector2(52, 52), UIF.Wood, ToggleSound);
            soundIcon = soundButton.transform.Find("icon")?.GetComponent<Image>();

            UIF.IconButton(Root, "Settings", "gear", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-16, -14), new Vector2(52, 52), UIF.Wood, () => Game.OpenSettings());

            // A subtle wooden rail behind the top-right cluster.
            var rail = UIF.ImageAt(Root, "topRail", Art.Rounded, new Color(.36f, .21f, .09f, .16f), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-126, -40), new Vector2(280, 4), true);
            rail.transform.SetAsFirstSibling();
        }

        // ------------------------------------------------------------- quest card

        void BuildQuestCard()
        {
            var fill = UIF.Card(Root, "QuestCard", new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -92), new Vector2(334, 100), UIF.Cream, UIF.WoodDark, true);
            var root = fill.transform.parent;
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = fill;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => { UIF.ClickHook?.Invoke(); Game.OpenQuests(); });
            root.gameObject.AddComponent<ButtonJuice>();

            UIF.ImageAt(root, "icon", Art.Icon("scroll"), Color.white, new Vector2(0, 1), new Vector2(0, 1), new Vector2(37, -33), new Vector2(48, 48));
            questTitle = UIF.LabelAt(root, "header", "Nhiệm vụ", 15, new Color(.55f, .34f, .12f), TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(66, -16), new Vector2(180, 24), true);
            questText = UIF.LabelAt(root, "quest", "", 15, UIF.TextDark, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(66, -33), new Vector2(246, 44));

            var barBg = UIF.ImageAt(root, "questBg", Art.Bar, new Color(.32f, .20f, .10f, .22f), new Vector2(0, 0), new Vector2(0, 0), new Vector2(66, 16), new Vector2(246, 12), true);
            questProgress = UIF.LabelAt(root, "progress", "0/3", 14, UIF.GoldDark, TextAnchor.MiddleRight, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-12, 24), new Vector2(70, 26), true);
            var questFill = UIF.ImageAt(barBg.transform, "fill", Art.Bar, UIF.Green, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(1, 0), new Vector2(244, 9), true);
            questFill.name = "questFill";
            _questFill = questFill.rectTransform;
            UIF.ImageAt(root, "chevron", Art.Icon("sparkle"), new Color(1f, .86f, .40f, .85f), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-22, -22), new Vector2(24, 24));
        }

        RectTransform _questFill;

        // --------------------------------------------------------------- seed dock

        void BuildSeedDock()
        {
            var fill = UIF.Card(Root, "SeedDock", new Vector2(0, 0), new Vector2(0, 0), new Vector2(14, 14), new Vector2(508, 124), new Color(1f, .95f, .82f, .96f), UIF.WoodDark, true);
            var root = fill.transform.parent;
            UIF.LabelAt(root, "dockTitle", "HẠT GIỐNG", 14, new Color(.55f, .34f, .12f), TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -8), new Vector2(150, 22), true);

            for (int i = 0; i < GameDB.Crops.Count; i++)
            {
                var crop = GameDB.Crops[i];
                float x = 12 + i * 81;
                var slot = BuildSeedSlot(root, crop, x, 10);
                seeds.Add(slot);
            }
        }

        SeedSlot BuildSeedSlot(Transform parent, CropDef crop, float x, float y)
        {
            var anchor = new Vector2(0, 0);
            var fill = UIF.Card(parent, "Seed_" + crop.id, anchor, anchor, new Vector2(x, y), new Vector2(73, 78), UIF.Cream, UIF.WoodDark, false);
            var root = fill.transform.parent;
            var border = root.GetComponent<Image>();
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = fill;
            btn.transition = Selectable.Transition.ColorTint;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, .96f);
            cb.pressedColor = new Color(.88f, .86f, .80f, 1f);
            cb.disabledColor = new Color(.65f, .63f, .58f, .8f);
            cb.fadeDuration = .07f;
            btn.colors = cb;
            btn.onClick.AddListener(() => { UIF.ClickHook?.Invoke(); Game.SelectSeed(crop.id); });
            root.gameObject.AddComponent<ButtonJuice>();

            var icon = UIF.ImageAt(root, "icon", Art.Icon(crop.icon), Color.white, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -6), new Vector2(46, 46));
            var name = UIF.LabelAt(root, "name", ShortName(crop.name), 13, UIF.TextDark, TextAnchor.MiddleCenter, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 5), new Vector2(68, 22), true);
            name.horizontalOverflow = HorizontalWrapMode.Overflow;

            var selected = UIF.ImageAt(root, "selected", Art.Icon("check"), UIF.Gold, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-3, -3), new Vector2(20, 20));
            selected.gameObject.SetActive(false);

            var lockGo = new GameObject("lock", typeof(RectTransform), typeof(Image));
            lockGo.transform.SetParent(root, false);
            var lrt = (RectTransform)lockGo.transform;
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(3, 3); lrt.offsetMax = new Vector2(-3, -3);
            var lbg = lockGo.GetComponent<Image>();
            lbg.sprite = Art.Rounded; lbg.type = Image.Type.Sliced;
            lbg.color = new Color(.20f, .14f, .08f, .64f);
            lbg.raycastTarget = false;
            UIF.ImageAt(lockGo.transform, "icon", Art.Icon("lock"), Color.white, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, 8), new Vector2(28, 28));
            var lockText = UIF.LabelAt(lockGo.transform, "level", "Cấp 2", 13, Color.white, TextAnchor.MiddleCenter, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 7), new Vector2(64, 20), true);
            lockGo.SetActive(false);

            return new SeedSlot
            {
                CropId = crop.id,
                UnlockLevel = crop.unlockLevel,
                Border = border,
                Fill = fill,
                Icon = icon,
                Name = name,
                Selected = selected.gameObject,
                Lock = lockGo,
                LockText = lockText
            };
        }

        static string ShortName(string n)
        {
            if (n == "Lúa mì") return "Lúa";
            if (n == "Cà rốt") return "Cà rốt";
            if (n == "Cà chua") return "Cà chua";
            if (n == "Dâu tây") return "Dâu";
            if (n == "Bí ngô") return "Bí";
            return n;
        }

        // --------------------------------------------------------------- shortcuts

        void BuildShortcuts()
        {
            float y = 14f;
            var shop = Shortcut("Shop", "Cửa hàng", "stall", new Vector2(-292, y), UIF.Green, () => Game.OpenShop());
            var inv = Shortcut("Inventory", "Túi đồ", "bag", new Vector2(-198, y), new Color(.86f, .55f, .18f), () => Game.OpenInventory());
            var orders = Shortcut("Orders", "Đơn hàng", "truck", new Vector2(-104, y), UIF.Blue, () => Game.OpenOrders());

            orderBadge = UIF.ImageAt(orders.transform.parent, "badge", Art.Circle, UIF.Red, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-5, -5), new Vector2(22, 22));
            UIF.LabelAt(orderBadge.transform, "n", "!", 15, Color.white, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(20, 20), true);
            orderBadge.gameObject.SetActive(false);

            // Seed hint text above the dock.
            seedHint = UIF.LabelAt(Root, "seedHint", "", 16, Color.white, TextAnchor.MiddleLeft, new Vector2(0, 0), new Vector2(0, 0), new Vector2(22, 146), new Vector2(560, 28), true);
            seedHint.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, .55f);
        }

        Image Shortcut(string name, string label, string icon, Vector2 pos, Color fillColor, Action action)
        {
            var fill = UIF.Card(Root, name, new Vector2(1, 0), new Vector2(1, 0), pos, new Vector2(88, 92), fillColor, fillColor * .55f, true);
            var root = fill.transform.parent;
            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = fill;
            btn.transition = Selectable.Transition.ColorTint;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, .97f);
            cb.pressedColor = new Color(.85f, .85f, .85f, 1f);
            cb.fadeDuration = .07f;
            btn.colors = cb;
            btn.onClick.AddListener(() => { UIF.ClickHook?.Invoke(); action(); });
            root.gameObject.AddComponent<ButtonJuice>();

            UIF.ImageAt(root, "icon", Art.Icon(icon), Color.white, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -8), new Vector2(48, 48));
            UIF.LabelAt(root, "label", label, 14, Color.white, TextAnchor.MiddleCenter, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 7), new Vector2(82, 22), true);
            return fill;
        }

        // ---------------------------------------------------------------- effects

        void BuildEffects()
        {
            Effects = UIF.Stretch(transform, "Effects", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        void BuildToast()
        {
            var fill = UIF.Card(Root, "Toast", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 142), new Vector2(560, 66), new Color(.28f, .17f, .08f, .95f), new Color(.16f, .10f, .04f, 1f), true);
            toastRoot = (RectTransform)fill.transform.parent;
            toastGroup = toastRoot.gameObject.AddComponent<CanvasGroup>();
            toastGroup.blocksRaycasts = false;
            toastGroup.interactable = false;
            toastIcon = UIF.ImageAt(toastRoot, "icon", Art.Icon("info"), Color.white, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(35, 0), new Vector2(34, 34));
            toastText = UIF.LabelAt(toastRoot, "text", "", 18, UIF.TextCream, TextAnchor.MiddleLeft, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(58, 0), new Vector2(482, 52), true);
            toastGroup.alpha = 0f;
            toastRoot.gameObject.SetActive(false);

            // Keep toasts below modal windows but above world.
            toastRoot.SetAsLastSibling();
        }

        // ---------------------------------------------------------------- refresh

        public void RefreshAll()
        {
            RefreshCurrency();
            RefreshLevel();
            RefreshQuest();
            RefreshSeeds();
            RefreshOrdersBadge();
            RefreshSound();
        }

        public void RefreshCurrency()
        {
            coinsText.text = GameDB.Number(Game.Save.coins);
            gemsText.text = GameDB.Number(Game.Save.gems);
        }

        public void RefreshLevel()
        {
            levelText.text = "Cấp " + Game.Save.level;
            int need = GameDB.XpToNext(Game.Save.level);
            float ratio = need > 0 ? Mathf.Clamp01(Game.Save.xp / (float)need) : 0f;
            if (xpFill != null) xpFill.sizeDelta = new Vector2(Mathf.Max(0f, (XpBarWidth - 2) * ratio), 10);
            xpText.text = Game.Save.xp + "/" + need + " XP";
        }

        public void RefreshQuest()
        {
            int i = Game.Save.questStep;
            if (i < 0) i = 0;
            if (i >= GameDB.Quests.Count)
            {
                questTitle.text = "Nông trại vui vẻ";
                questText.text = "Bạn đã hoàn thành mọi nhiệm vụ!";
                questText.fontSize = 14;
                questProgress.text = "Xong";
                if (_questFill != null) _questFill.sizeDelta = new Vector2(244, 9);
                return;
            }
            var q = GameDB.Quests[i];
            questTitle.text = "Nhiệm vụ " + (i + 1) + "/" + GameDB.Quests.Count;
            questText.text = q.title;
            questText.fontSize = 15;
            int metric = Game.Save.QuestMetric(q.metric);
            int target = Mathf.Max(1, q.target);
            int done = Mathf.Clamp(metric, 0, target);
            questProgress.text = done + "/" + target;
            if (_questFill != null) _questFill.sizeDelta = new Vector2(244f * Mathf.Clamp01(metric / (float)target), 9);
        }

        public void RefreshSeeds()
        {
            string selected = Game.SelectedSeedId;
            for (int i = 0; i < seeds.Count; i++)
            {
                var s = seeds[i];
                bool unlocked = Game.Save.level >= s.UnlockLevel;
                s.Icon.color = unlocked ? Color.white : new Color(.55f, .55f, .55f, 1f);
                s.Name.color = unlocked ? UIF.TextDark : new Color(.45f, .42f, .36f);
                s.Lock.SetActive(!unlocked);
                if (!unlocked) s.LockText.text = "Cấp " + s.UnlockLevel;
                s.Selected.SetActive(unlocked && s.CropId == selected);
                s.Border.color = (unlocked && s.CropId == selected) ? UIF.Gold : UIF.WoodDark;
            }

            var selectedCrop = string.IsNullOrEmpty(selected) ? null : GameDB.Crop(selected);
            if (selectedCrop != null && Game.Save.level >= selectedCrop.unlockLevel)
            {
                seedHint.text = "Đang chọn: " + selectedCrop.name + "  •  chạm ô đất trống";
                seedHint.color = new Color(1f, .96f, .78f);
            }
            else
            {
                seedHint.text = "Chọn một loại hạt giống để gieo trồng";
                seedHint.color = new Color(1f, .96f, .84f, .9f);
            }
        }

        public void RefreshOrdersBadge()
        {
            if (orderBadge == null) return;
            bool show = false;
            if (Game.Save.orders != null)
            {
                for (int i = 0; i < Game.Save.orders.Count; i++)
                {
                    if (Game.CanFulfill(Game.Save.orders[i])) { show = true; break; }
                }
            }
            orderBadge.gameObject.SetActive(show);
        }

        public void RefreshSound()
        {
            if (soundButton == null) return;
            if (soundIcon == null) soundIcon = soundButton.transform.Find("icon")?.GetComponent<Image>();
            if (soundIcon != null) soundIcon.color = Sound.Muted ? new Color(.72f, .68f, .60f, 1f) : Color.white;
            soundButton.interactable = true;
            var label = soundButton.transform.Find("label")?.GetComponent<Text>();
            if (label != null) label.text = "";
        }

        void ToggleSound()
        {
            Game.ToggleSound();
        }

        // ----------------------------------------------------------------- toast

        public void ShowToast(string message, string icon = "info", float seconds = 2.5f)
        {
            toastQueue.Enqueue(new ToastItem { Message = message, Icon = icon, Seconds = seconds });
            if (toastRoutine == null) toastRoutine = StartCoroutine(ToastLoop());
        }

        IEnumerator ToastLoop()
        {
            while (toastQueue.Count > 0)
            {
                var item = toastQueue.Dequeue();
                toastRoot.gameObject.SetActive(true);
                toastRoot.SetAsLastSibling();
                toastText.text = item.Message;
                toastIcon.sprite = Art.Icon(item.Icon);
                toastIcon.enabled = true;
                var c = toastGroup;
                c.alpha = 0f;
                float t = 0f;
                while (t < 0.18f)
                {
                    t += Time.unscaledDeltaTime;
                    c.alpha = Mathf.Clamp01(t / 0.18f);
                    yield return null;
                }
                c.alpha = 1f;
                yield return new WaitForSecondsRealtime(Mathf.Max(0.8f, item.Seconds));
                t = 0f;
                while (t < 0.25f)
                {
                    t += Time.unscaledDeltaTime;
                    c.alpha = 1f - Mathf.Clamp01(t / 0.25f);
                    yield return null;
                }
                c.alpha = 0f;
                toastRoot.gameObject.SetActive(false);
            }
            toastRoutine = null;
        }

        // ----------------------------------------------------------------- floats

        public void ShowFloat(Vector3 worldPos, string text, Color color)
        {
            if (Game.Cam == null) return;
            Vector3 screen = Game.Cam.WorldToScreenPoint(worldPos + new Vector3(0f, 0.2f, 0f));
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Effects, screen, null, out local)) return;
            var label = UIF.LabelAt(Effects, "Float", text, 24, color, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), local, new Vector2(240, 40), true);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            var f = label.gameObject.AddComponent<FloatText>();

            // Add a tiny icon before the text for coins / XP.
            if (text.StartsWith("+"))
            {
                label.alignment = TextAnchor.MiddleCenter;
            }
        }

        public void ShowFloatScreen(Vector2 anchored, string text, Color color)
        {
            var label = UIF.LabelAt(Effects, "Float", text, 22, color, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), anchored, new Vector2(240, 40), true);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.gameObject.AddComponent<FloatText>();
        }

        public void Burst(Vector3 worldPos, string icon, int count = 7)
        {
            if (Game.Cam == null) return;
            Vector3 screen = Game.Cam.WorldToScreenPoint(worldPos);
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Effects, screen, null, out local)) return;
            for (int i = 0; i < count; i++)
            {
                var img = UIF.ImageAt(Effects, "Burst", Art.Icon(icon), Color.white, new Vector2(.5f, .5f), new Vector2(.5f, .5f), local, new Vector2(28, 28));
                var f = img.gameObject.AddComponent<FlyIcon>();
                float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float s = UnityEngine.Random.Range(90f, 240f);
                f.Velocity = new Vector2(Mathf.Cos(a) * s, Mathf.Sin(a) * s + 90f);
                f.Life = UnityEngine.Random.Range(0.55f, 0.9f);
            }
        }

        // ------------------------------------------------------------------ types

        class SeedSlot
        {
            public string CropId;
            public int UnlockLevel;
            public Image Border;
            public Image Fill;
            public Image Icon;
            public Text Name;
            public GameObject Selected;
            public GameObject Lock;
            public Text LockText;
        }

        struct ToastItem
        {
            public string Message;
            public string Icon;
            public float Seconds;
        }
    }

    public class FloatText : MonoBehaviour
    {
        public float Life = 1.0f;
        float age;
        Text text;
        Vector3 start;
        void Awake()
        {
            text = GetComponent<Text>();
            start = transform.localPosition;
        }
        void Update()
        {
            age += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(age / Life);
            transform.localPosition = start + new Vector3(0f, 60f * t, 0f);
            if (text != null)
            {
                var c = text.color;
                c.a = 1f - Mathf.SmoothStep(0.45f, 1f, t);
                text.color = c;
            }
            transform.localScale = Vector3.one * (1f + 0.16f * Mathf.Sin(Mathf.Min(1f, t * 3f) * Mathf.PI));
            if (age >= Life) Destroy(gameObject);
        }
    }

    public class FlyIcon : MonoBehaviour
    {
        public Vector2 Velocity = new Vector2(0f, 120f);
        public float Life = 0.7f;
        float age;
        Image img;
        Vector2 start;
        RectTransform rt;
        void Awake()
        {
            rt = transform as RectTransform;
            img = GetComponent<Image>();
            start = rt != null ? rt.anchoredPosition : Vector2.zero;
        }
        void Update()
        {
            age += Time.unscaledDeltaTime;
            Velocity += new Vector2(0f, -260f) * Time.unscaledDeltaTime;
            start += Velocity * Time.unscaledDeltaTime;
            if (rt != null) rt.anchoredPosition = start;
            if (img != null)
            {
                var c = img.color;
                c.a = Mathf.Clamp01(1f - age / Life);
                img.color = c;
            }
            transform.Rotate(0f, 0f, 90f * Time.unscaledDeltaTime);
            if (age >= Life) Destroy(gameObject);
        }
    }

    public class SafeAreaFitter : MonoBehaviour
    {
        Rect last;
        RectTransform rt;
        void Awake()
        {
            rt = transform as RectTransform;
            Apply();
        }
        void Update()
        {
            if (Screen.safeArea != last) Apply();
        }
        void Apply()
        {
            if (rt == null) return;
            var sa = Screen.safeArea;
            last = sa;
            Vector2 min = sa.position;
            Vector2 max = sa.position + sa.size;
            min.x /= Screen.width; min.y /= Screen.height;
            max.x /= Screen.width; max.y /= Screen.height;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}

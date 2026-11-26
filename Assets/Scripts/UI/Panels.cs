using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SunnyFarm
{
    /// <summary>All modal windows and the top-most toast layer.</summary>
    public class Panels : MonoBehaviour
    {
        public FarmGame Game;

        RectTransform root;
        GameObject overlay;
        RectTransform window;
        RectTransform body;
        Text windowTitle;
        float bodyW, bodyH;
        Action tick;
        readonly Queue<Action> popups = new Queue<Action>();
        float nextPopupTime;

        RectTransform toastRoot;
        CanvasGroup toastGroup;
        Text toastText;
        Image toastIcon;
        Coroutine toastRoutine;
        readonly Queue<ToastItem> toastQueue = new Queue<ToastItem>();

        public bool IsOpen { get { return overlay != null; } }

        public static Panels Create(FarmGame game, Transform parent)
        {
            var go = new GameObject("Panels", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<Panels>();
            p.Game = game;
            p.Build();
            return p;
        }

        void Build()
        {
            root = (RectTransform)transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
            BuildToast();
        }

        void Update()
        {
            if (tick != null) tick();
            if (overlay == null && popups.Count > 0 && Time.unscaledTime >= nextPopupTime)
            {
                var a = popups.Dequeue();
                nextPopupTime = Time.unscaledTime + 0.25f;
                if (a != null) a();
            }
            if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        public void Enqueue(Action popup)
        {
            if (popup != null) popups.Enqueue(popup);
        }

        public void ShowToast(string message, string icon = "info", float seconds = 2.4f)
        {
            toastQueue.Enqueue(new ToastItem { Message = message, Icon = icon, Seconds = seconds });
            if (toastRoutine == null) toastRoutine = StartCoroutine(ToastLoop());
        }

        IEnumerator ToastLoop()
        {
            while (toastQueue.Count > 0)
            {
                var item = toastQueue.Dequeue();
                toastRoot.SetAsLastSibling();
                toastRoot.gameObject.SetActive(true);
                toastText.text = item.Message;
                toastIcon.sprite = Art.Icon(item.Icon);
                float t = 0f;
                while (t < 0.16f)
                {
                    t += Time.unscaledDeltaTime;
                    toastGroup.alpha = Mathf.Clamp01(t / 0.16f);
                    yield return null;
                }
                toastGroup.alpha = 1f;
                yield return new WaitForSecondsRealtime(Mathf.Max(0.8f, item.Seconds));
                t = 0f;
                while (t < 0.22f)
                {
                    t += Time.unscaledDeltaTime;
                    toastGroup.alpha = 1f - Mathf.Clamp01(t / 0.22f);
                    yield return null;
                }
                toastGroup.alpha = 0f;
                toastRoot.gameObject.SetActive(false);
            }
            toastRoutine = null;
        }

        void BuildToast()
        {
            var fill = UIF.Card(root, "PanelToast", new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(640, 62), new Color(.24f, .14f, .06f, .96f), new Color(.12f, .07f, .03f, 1f), true);
            toastRoot = (RectTransform)fill.transform.parent;
            toastGroup = toastRoot.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;
            toastGroup.interactable = false;
            toastIcon = UIF.ImageAt(toastRoot, "icon", Art.Icon("info"), Color.white, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(34, 0), new Vector2(32, 32));
            toastText = UIF.LabelAt(toastRoot, "text", "", 18, UIF.TextCream, TextAnchor.MiddleLeft, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(56, 0), new Vector2(560, 50), true);
            toastRoot.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ base

        class Win
        {
            public RectTransform Root;
            public RectTransform Body;
            public float W;
            public float H;
        }

        Win Begin(string title, float w, float h)
        {
            CloseImmediate();
            var ov = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
            ov.transform.SetParent(root, false);
            var ort = (RectTransform)ov.transform;
            ort.anchorMin = Vector2.zero; ort.anchorMax = Vector2.one;
            ort.offsetMin = Vector2.zero; ort.offsetMax = Vector2.zero;
            var oi = ov.GetComponent<Image>();
            oi.color = new Color(.10f, .07f, .04f, .62f);
            oi.raycastTarget = true;
            overlay = ov;

            var fill = UIF.Card(root, "Window", new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(w, h), UIF.Cream, UIF.WoodDark, true);
            window = (RectTransform)fill.transform.parent;
            window.SetParent(root, false);
            window.SetAsLastSibling();
            windowTitle = UIF.Label(window, "title", title, 28, UIF.TextCream, TextAnchor.MiddleCenter, new Vector2(0, 1), Vector2.one, new Vector2(30, -70), new Vector2(-92, -14), true);
            UIF.ImageAt(window, "headerBar", Art.Rounded, new Color(.36f, .21f, .09f, 1f), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -10), new Vector2(w - 18, 58), true);
            UIF.ImageAt(window, "headerFlowerL", Art.Icon("flower"), new Color(1f, .88f, .52f, .95f), new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -40), new Vector2(28, 28));
            UIF.ImageAt(window, "headerFlowerR", Art.Icon("flower"), new Color(1f, .88f, .52f, .95f), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-76, -40), new Vector2(28, 28));
            windowTitle.transform.SetAsLastSibling();
            var close = UIF.IconButton(window, "close", "close", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-12, -20), new Vector2(42, 42), UIF.Red, Close);
            close.transform.SetAsLastSibling();

            body = UIF.Stretch(window, "body", Vector2.zero, Vector2.one, new Vector2(22, 20), new Vector2(-22, -84));
            bodyW = w - 44;
            bodyH = h - 104;

            // Entrance animation.
            window.localScale = Vector3.one * 0.88f;
            StartCoroutine(PopIn(window));
            toastRoot.SetAsLastSibling();
            Sound.Play("open");
            tick = null;
            return new Win { Root = window, Body = body, W = bodyW, H = bodyH };
        }

        IEnumerator PopIn(Transform t)
        {
            float a = 0f;
            while (a < 0.16f)
            {
                a += Time.unscaledDeltaTime;
                float s = Mathf.SmoothStep(0.88f, 1f, Mathf.Clamp01(a / 0.16f));
                if (t != null) t.localScale = Vector3.one * s;
                yield return null;
            }
            if (t != null) t.localScale = Vector3.one;
        }

        public void Close()
        {
            if (overlay == null) return;
            Sound.Play("close");
            CloseImmediate();
            nextPopupTime = Time.unscaledTime + 0.18f;
        }

        void CloseImmediate()
        {
            tick = null;
            if (overlay != null)
            {
                Destroy(overlay);
                overlay = null;
            }
            if (window != null)
            {
                Destroy(window.gameObject);
                window = null;
            }
            body = null;
        }

        void Later(Action a)
        {
            StartCoroutine(LaterCo(a));
        }

        IEnumerator LaterCo(Action a)
        {
            yield return null;
            if (a != null) a();
        }

        // --------------------------------------------------------------- helpers

        Text Txt(Transform p, string name, string s, int size, Color c, TextAnchor align, float x, float y, float w, float h, bool bold = false)
        {
            return UIF.LabelAt(p, name, s, size, c, align, Vector2.zero, Vector2.zero, new Vector2(x, y), new Vector2(w, h), bold);
        }

        Button Btn(Transform p, string name, string label, string icon, float x, float y, float w, float h, Color fill, Action click, int fontSize = 18)
        {
            return UIF.Button(p, name, label, icon, Vector2.zero, Vector2.zero, new Vector2(x, y), new Vector2(w, h), fill, UIF.TextCream, click, fontSize);
        }

        Image CardAt(Transform p, string name, float x, float y, float w, float h, Color fill, bool shadow = false)
        {
            return UIF.Card(p, name, Vector2.zero, Vector2.zero, new Vector2(x, y), new Vector2(w, h), fill, UIF.WoodDark, shadow);
        }

        Image IconAt(Transform p, string name, string icon, float x, float y, float size)
        {
            return UIF.ImageAt(p, name, Art.Icon(icon), Color.white, Vector2.zero, Vector2.zero, new Vector2(x, y), new Vector2(size, size));
        }

        void ClearContent(RectTransform content)
        {
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                var c = content.GetChild(i).gameObject;
                c.SetActive(false);
                Destroy(c);
            }
        }

        ScrollRect MakeScroll(float x, float y, float w, float h, out RectTransform content)
        {
            var vp = new GameObject("scroll", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
            vp.transform.SetParent(body, false);
            var vrt = (RectTransform)vp.transform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.zero;
            vrt.pivot = Vector2.zero;
            vrt.anchoredPosition = new Vector2(x, y);
            vrt.sizeDelta = new Vector2(w, h);
            var bg = vp.GetComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.002f);
            bg.raycastTarget = true;

            var sr = vp.GetComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 26f;
            sr.inertia = true;
            sr.decelerationRate = .12f;

            content = UIF.Node(vp.transform, "content", new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), Vector2.zero, new Vector2(0, h));
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, h);

            var sbGo = new GameObject("scrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            sbGo.transform.SetParent(vp.transform, false);
            var srt = (RectTransform)sbGo.transform;
            srt.anchorMin = new Vector2(1, 0);
            srt.anchorMax = new Vector2(1, 1);
            srt.pivot = new Vector2(1, .5f);
            srt.anchoredPosition = new Vector2(0, 0);
            srt.sizeDelta = new Vector2(7, -8);
            var sImg = sbGo.GetComponent<Image>();
            sImg.sprite = Art.Rounded;
            sImg.type = Image.Type.Sliced;
            sImg.color = new Color(.35f, .22f, .10f, .22f);
            var sb = sbGo.GetComponent<Scrollbar>();
            sb.direction = Scrollbar.Direction.BottomToTop;
            var handleGo = new GameObject("handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(sbGo.transform, false);
            var hrt = (RectTransform)handleGo.transform;
            hrt.anchorMin = Vector2.zero; hrt.anchorMax = Vector2.one;
            hrt.offsetMin = new Vector2(1, 1); hrt.offsetMax = new Vector2(-1, -1);
            var hImg = handleGo.GetComponent<Image>();
            hImg.sprite = Art.Rounded;
            hImg.type = Image.Type.Sliced;
            hImg.color = new Color(.55f, .34f, .15f, .82f);
            sb.handleRect = hrt;
            sb.targetGraphic = hImg;
            sb.size = .35f;
            sr.verticalScrollbar = sb;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            content.SetAsFirstSibling();
            return sr;
        }

        void AddScrolled(RectTransform content, RectTransform row)
        {
            row.SetParent(content, false);
        }

        // ------------------------------------------------------------ seed picker

        public void ShowSeeds(int fieldIndex)
        {
            var win = Begin("Chọn hạt giống", 800, 580);
            Txt(win.Body, "hint", "Ô đất trống. Chọn một loại cây để gieo — hạt giống hoàn toàn miễn phí!", 16, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 8, win.H - 32, win.W - 16, 26);

            for (int i = 0; i < GameDB.Crops.Count; i++)
            {
                var crop = GameDB.Crops[i];
                int index = i;
                int col = i % 3;
                int row = i / 3;
                float x = 8 + col * 248;
                float y = 20 + (1 - row) * 200;
                BuildSeedCard(win, crop, x, y, () =>
                {
                    if (Game.Save.level < crop.unlockLevel)
                    {
                        ShowToast("Cây này mở khóa ở cấp " + crop.unlockLevel + ".", "lock");
                        Sound.Play("error");
                        return;
                    }
                    if (Game.Plant(fieldIndex, crop.id)) Close();
                });
            }
        }

        void BuildSeedCard(Win win, CropDef crop, float x, float y, Action click)
        {
            var fill = CardAt(win.Body, "seed_" + crop.id, x, y, 236, 184, UIF.Cream, true);
            var card = fill.transform.parent;
            var btn = card.gameObject.AddComponent<Button>();
            btn.targetGraphic = fill;
            btn.transition = Selectable.Transition.ColorTint;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, .97f);
            cb.pressedColor = new Color(.9f, .88f, .83f, 1f);
            cb.fadeDuration = .07f;
            btn.colors = cb;
            btn.onClick.AddListener(() => { UIF.ClickHook?.Invoke(); click(); });
            card.gameObject.AddComponent<ButtonJuice>();

            IconAt(card, "icon", crop.icon, 12, 104, 66);
            Txt(card, "name", crop.name, 21, UIF.TextDark, TextAnchor.MiddleLeft, 86, 142, 140, 28, true);
            Txt(card, "time", GameDB.ShortTime(crop.growSeconds) + "  •  " + crop.xp + " XP", 14, new Color(.48f, .33f, .18f), TextAnchor.MiddleLeft, 86, 118, 142, 22);
            Txt(card, "price", "Bán " + crop.sellPrice + " xu/quả", 14, UIF.GoldDark, TextAnchor.MiddleLeft, 86, 96, 142, 22, true);
            Txt(card, "desc", crop.desc, 13, new Color(.40f, .28f, .17f), TextAnchor.UpperLeft, 12, 48, 212, 42);
            Txt(card, "cta", "Chạm để trồng", 14, new Color(.38f, .62f, .24f), TextAnchor.MiddleCenter, 12, 12, 212, 26, true);

            if (Game.Save.level < crop.unlockLevel)
            {
                var ov = new GameObject("locked", typeof(RectTransform), typeof(Image));
                ov.transform.SetParent(card, false);
                var rt = (RectTransform)ov.transform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(3, 3); rt.offsetMax = new Vector2(-3, -3);
                var img = ov.GetComponent<Image>();
                img.sprite = Art.Rounded; img.type = Image.Type.Sliced;
                img.color = new Color(.18f, .13f, .08f, .72f);
                img.raycastTarget = false;
                IconAt(ov.transform, "lock", "lock", 94, 76, 50);
                Txt(ov.transform, "lockText", "Mở khóa ở cấp " + crop.unlockLevel, 17, Color.white, TextAnchor.MiddleCenter, 18, 38, 200, 26, true);
            }
        }

        // ------------------------------------------------------------- expansion

        public void ShowExpand(int fieldIndex)
        {
            var win = Begin("Mở rộng đồng ruộng", 660, 480);
            var art = UIF.ImageAt(win.Body, "lockedField", WorldArt.LockedField(), Color.white, Vector2.zero, Vector2.zero, new Vector2(30, 174), new Vector2(250, 156));
            art.preserveAspect = true;

            Txt(win.Body, "a", "Ô đất số " + (Game.Save.fieldCount + 1), 24, UIF.TextDark, TextAnchor.MiddleLeft, 306, win.H - 80, 300, 32, true);
            Txt(win.Body, "b", "Mở rộng nông trại để trồng thêm nhiều loại cây. Mỗi ô đất mới giúp bạn có thêm nông sản để bán và giao hàng.", 15, new Color(.40f, .28f, .17f), TextAnchor.UpperLeft, 306, win.H - 170, 300, 90);
            Txt(win.Body, "c", "Bạn đang có " + Game.Save.fieldCount + "/9 ô đất.", 16, new Color(.48f, .33f, .18f), TextAnchor.MiddleLeft, 306, win.H - 200, 300, 26);

            if (Game.Save.fieldCount >= 9)
            {
                Txt(win.Body, "max", "Bạn đã sở hữu toàn bộ 9 ô đất!", 20, UIF.GreenDark, TextAnchor.MiddleCenter, 30, 100, 576, 40, true);
                Btn(win.Body, "close2", "Đóng", "", 180, 30, 276, 50, UIF.Wood, Close);
                return;
            }

            int cost = Game.NextFieldCost;
            bool enough = Game.Save.coins >= cost;
            Txt(win.Body, "cost", "Giá mua: " + GameDB.Number(cost) + " xu", 22, enough ? UIF.GoldDark : UIF.Red, TextAnchor.MiddleCenter, 30, 132, 576, 30, true);
            var buy = Btn(win.Body, "buy", enough ? "Mua ô đất" : "Không đủ xu", "coin", 158, 42, 320, 58, enough ? UIF.Green : new Color(.55f, .50f, .42f), () =>
            {
                if (Game.BuyField()) Close();
            }, 21);
            buy.interactable = enough;
            if (!enough) Txt(win.Body, "note", "Hãy bán nông sản hoặc giao đơn hàng để có thêm xu.", 14, new Color(.48f, .33f, .18f), TextAnchor.MiddleCenter, 30, 12, 576, 24);
        }

        // ------------------------------------------------------------------ shop

        public void ShowShop()
        {
            var win = Begin("Quầy Bán Hàng", 900, 620);
            Txt(win.Body, "hint", "Bán nông sản để lấy xu. Chạm “Bán 1” hoặc “Bán hết”.", 15, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 4, win.H - 30, win.W - 8, 24);

            RectTransform content;
            MakeScroll(0, 130, win.W, win.H - 166, out content);

            var items = new List<ItemDef>();
            for (int i = 0; i < GameDB.AllItems.Count; i++)
            {
                if (Game.Save.Count(GameDB.AllItems[i].id) > 0) items.Add(GameDB.AllItems[i]);
            }

            float rowH = 96f, gap = 10f, rowW = 390f;
            int rows = Mathf.CeilToInt(items.Count / 2f);
            float contentH = Mathf.Max(win.H - 166, 8 + rows * (rowH + gap));
            content.sizeDelta = new Vector2(0, contentH);

            if (items.Count == 0)
            {
                Txt(content, "empty", "Túi nông sản đang trống.\nHãy trồng trọt, cho vật nuôi ăn rồi quay lại nhé!", 18, new Color(.45f, .31f, .18f), TextAnchor.MiddleCenter, 20, -140, win.W - 40, 80);
            }

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                int col = i % 2;
                int row = i / 2;
                float x = 4 + col * (rowW + 12) - 2;
                float y = -8 - row * (rowH + gap);
                int count = Game.Save.Count(item.id);
                var rowFill = UIF.Card(content, "shop_" + item.id, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, y), new Vector2(rowW, rowH), UIF.Cream, UIF.WoodDark, false);
                var rr = rowFill.transform.parent;

                UIF.ImageAt(rr, "icon", Art.Icon(item.icon), Color.white, Vector2.zero, Vector2.zero, new Vector2(8, 24), new Vector2(50, 50));
                Txt(rr, "name", item.name, 18, UIF.TextDark, TextAnchor.MiddleLeft, 66, 52, 188, 24, true);
                Txt(rr, "count", "Trong túi: " + count, 14, new Color(.48f, .33f, .18f), TextAnchor.MiddleLeft, 66, 31, 188, 20);
                Txt(rr, "price", item.sellPrice + " xu / món", 14, UIF.GoldDark, TextAnchor.MiddleLeft, 66, 10, 188, 20, true);

                var b1 = Btn(rr, "sell1", "Bán 1", "", 260, 54, 118, 32, UIF.Green, () =>
                {
                    Game.Sell(item.id, 1);
                    Later(ShowShop);
                }, 14);
                var b2 = Btn(rr, "sellAll", "Bán hết", "", 260, 14, 118, 32, UIF.Blue, () =>
                {
                    Game.Sell(item.id, Game.Save.Count(item.id));
                    Later(ShowShop);
                }, 14);
                b1.interactable = count > 0;
                b2.interactable = count > 0;
            }

            // Expansion strip.
            var strip = CardAt(win.Body, "expandStrip", 0, 4, win.W, 114, new Color(1f, .91f, .72f), false);
            var sr = strip.transform.parent;
            IconAt(sr, "coin", "coin", 14, 52, 52);
            Txt(sr, "title", "Mở rộng đồng ruộng", 19, UIF.TextDark, TextAnchor.MiddleLeft, 76, 62, 320, 26, true);
            if (Game.Save.fieldCount < 9)
            {
                Txt(sr, "sub", "Còn " + (9 - Game.Save.fieldCount) + " ô đất • Giá ô tiếp theo: " + GameDB.Number(Game.NextFieldCost) + " xu", 14, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 76, 34, 430, 22);
                Btn(sr, "buyField", "Mua ô đất", "", win.W - 180, 34, 160, 46, UIF.Green, () =>
                {
                    if (Game.BuyField()) Later(ShowShop);
                }, 17);
            }
            else
            {
                Txt(sr, "sub", "Bạn đã mở khóa toàn bộ 9 ô đất. Nông trại thật rộng lớn!", 15, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 76, 34, 600, 22);
            }
        }

        // -------------------------------------------------------------- inventory

        public void ShowInventory()
        {
            var win = Begin("Túi Nông Sản", 860, 620);
            Txt(win.Body, "hint", "Tất cả nông sản, thức ăn và món ăn bạn đang có.", 15, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 4, win.H - 30, win.W - 8, 24);
            Text detail = Txt(win.Body, "detail", "Chạm vào một món để xem mô tả.", 14, new Color(.43f, .30f, .17f), TextAnchor.MiddleCenter, 0, 4, win.W, 34);

            int cols = 4;
            float cardW = 186f, cardH = 102f, gapX = 12f, gapY = 10f;
            float startX = (win.W - (cols * cardW + (cols - 1) * gapX)) * .5f;
            float startY = 48f;
            Image selectedBorder = null;

            for (int i = 0; i < GameDB.AllItems.Count; i++)
            {
                var item = GameDB.AllItems[i];
                int col = i % cols;
                int row = i / cols;
                float x = startX + col * (cardW + gapX);
                float y = startY + (3 - row) * (cardH + gapY);
                int count = Game.Save.Count(item.id);
                var fill = CardAt(win.Body, "inv_" + item.id, x, y, cardW, cardH, count > 0 ? UIF.Cream : new Color(.93f, .89f, .79f), false);
                var card = fill.transform.parent;
                var border = card.GetComponent<Image>();
                var btn = card.gameObject.AddComponent<Button>();
                btn.targetGraphic = fill;
                btn.transition = Selectable.Transition.None;
                btn.onClick.AddListener(() =>
                {
                    UIF.ClickHook?.Invoke();
                    if (selectedBorder != null) selectedBorder.color = UIF.WoodDark;
                    selectedBorder = border;
                    border.color = UIF.Gold;
                    detail.text = "<b>" + item.name + "</b>  •  " + item.desc + (count > 0 ? "  (Đang có " + count + ")" : "  (Chưa có)");
                });
                card.gameObject.AddComponent<ButtonJuice>().enabled = false;

                var ic = UIF.ImageAt(card, "icon", Art.Icon(item.icon), count > 0 ? Color.white : new Color(.62f, .6f, .55f), Vector2.zero, Vector2.zero, new Vector2(9, 48), new Vector2(44, 44));
                Txt(card, "name", item.name, 16, count > 0 ? UIF.TextDark : new Color(.5f, .47f, .4f), TextAnchor.MiddleLeft, 56, 70, 120, 22, true);
                Txt(card, "count", "x" + count, 20, count > 0 ? UIF.GoldDark : new Color(.55f, .5f, .44f), TextAnchor.MiddleLeft, 56, 44, 120, 26, true);
                string kind = item.kind == ItemKind.Crop ? "Nông sản" : (item.kind == ItemKind.AnimalProduct ? "Vật nuôi" : "Chế biến");
                Txt(card, "kind", kind, 12, new Color(.53f, .42f, .30f), TextAnchor.MiddleLeft, 9, 12, 120, 20);
                IconAt(card, "coin", "coin", 136, 12, 18);
                Txt(card, "price", "" + item.sellPrice, 13, UIF.GoldDark, TextAnchor.MiddleLeft, 156, 12, 28, 20, true);
            }
        }

        // ----------------------------------------------------------------- orders

        public void ShowOrders()
        {
            var win = Begin("Đơn Hàng", 900, 640);
            Txt(win.Body, "hint", "Giao đủ nông sản cho khách để nhận xu và kinh nghiệm.", 15, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 4, win.H - 30, win.W - 8, 24);

            var orders = Game.Save.orders;
            if (orders == null || orders.Count == 0)
            {
                Txt(win.Body, "empty", "Chưa có đơn hàng nào. Hãy quay lại sau nhé!", 19, UIF.TextDark, TextAnchor.MiddleCenter, 0, win.H / 2f - 20, win.W, 40);
                return;
            }

            float cardH = 146f, gap = 10f;
            for (int i = 0; i < orders.Count; i++)
            {
                var order = orders[i];
                int index = i;
                float y = win.H - 42 - cardH - i * (cardH + gap);
                var fill = CardAt(win.Body, "order_" + i, 0, y, win.W, cardH, UIF.Cream, true);
                var card = fill.transform.parent;

                var avatar = UIF.ImageAt(card, "avatar", Art.Avatar(order.avatar), Color.white, Vector2.zero, Vector2.zero, new Vector2(14, 64), new Vector2(68, 68));
                Txt(card, "name", order.customer, 20, UIF.TextDark, TextAnchor.MiddleLeft, 94, 112, 260, 26, true);
                Txt(card, "sub", "Khách quen của nông trại", 13, new Color(.52f, .39f, .24f), TextAnchor.MiddleLeft, 94, 92, 260, 20);

                for (int j = 0; j < order.items.Count && j < 3; j++)
                {
                    var need = order.items[j];
                    int have = Game.Save.Count(need.itemId);
                    bool enough = have >= need.count;
                    float cx = 94 + j * 112;
                    var chip = UIF.Card(card, "chip" + j, Vector2.zero, Vector2.zero, new Vector2(cx, 30), new Vector2(104, 52), enough ? new Color(.92f, .98f, .82f) : new Color(1f, .90f, .84f), enough ? new Color(.55f, .72f, .34f) : new Color(.83f, .40f, .32f), false);
                    var cr = chip.transform.parent;
                    var it = GameDB.Item(need.itemId);
                    UIF.ImageAt(cr, "icon", Art.Icon(it != null ? it.icon : "bag"), Color.white, Vector2.zero, Vector2.zero, new Vector2(5, 10), new Vector2(32, 32));
                    Txt(cr, "n", "x" + need.count, 16, UIF.TextDark, TextAnchor.MiddleLeft, 40, 26, 60, 22, true);
                    Txt(cr, "have", enough ? "đủ" : "còn " + have, 11, enough ? UIF.GreenDark : UIF.Red, TextAnchor.MiddleLeft, 40, 9, 60, 16);
                }

                UIF.ImageAt(card, "coin", Art.Icon("coin"), Color.white, Vector2.zero, Vector2.zero, new Vector2(win.W - 360, 94), new Vector2(26, 26));
                Txt(card, "coins", "+" + order.coins, 18, UIF.GoldDark, TextAnchor.MiddleLeft, win.W - 328, 92, 90, 26, true);
                UIF.ImageAt(card, "star", Art.Icon("star"), Color.white, Vector2.zero, Vector2.zero, new Vector2(win.W - 360, 58), new Vector2(26, 26));
                Txt(card, "xp", "+" + order.xp + " XP", 16, new Color(.48f, .33f, .18f), TextAnchor.MiddleLeft, win.W - 328, 58, 110, 26, true);

                bool can = Game.CanFulfill(order);
                var btn = Btn(card, "deliver", can ? "Giao hàng" : "Chưa đủ", "", win.W - 196, 34, 170, 54, can ? UIF.Green : new Color(.58f, .54f, .47f), () =>
                {
                    if (Game.FulfillOrder(index)) Later(ShowOrders);
                }, 18);
                btn.interactable = can;
            }
        }

        // ---------------------------------------------------------------- animals

        public void ShowAnimals(string type)
        {
            var def = GameDB.Animals[type];
            bool chickens = type == "chicken";
            var win = Begin(chickens ? "Chuồng Gà" : "Chuồng Bò", 860, 640);

            // Info card.
            var info = CardAt(win.Body, "info", 0, win.H - 108, win.W, 108, new Color(1f, .92f, .74f), false);
            var ir = info.transform.parent;
            IconAt(ir, "icon", chickens ? "chicken" : "cow", 12, 52, 54);
            Txt(ir, "name", def.name, 21, UIF.TextDark, TextAnchor.MiddleLeft, 80, 70, 300, 26, true);
            Txt(ir, "desc", chickens ? "Gà đẻ trứng sau " + GameDB.ShortTime(def.seconds) + ". Cho ăn " + def.feedCount + " " + GameDB.ItemName(def.feedItemId) + "." : "Bò cho sữa sau " + GameDB.ShortTime(def.seconds) + ". Cho ăn " + def.feedCount + " " + GameDB.ItemName(def.feedItemId) + ".", 14, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 80, 46, 390, 22);
            var infoFeed = Txt(ir, "feed", "Trong túi: " + Game.Save.Count(def.feedItemId) + " " + GameDB.ItemName(def.feedItemId), 14, UIF.GoldDark, TextAnchor.MiddleLeft, 80, 22, 300, 20);
            var rows = new List<AnimalRow>();
            Btn(ir, "feedAll", "Cho ăn tất cả", "wheat", win.W - 352, 54, 154, 42, UIF.Green, () =>
            {
                int n = Game.FeedAll(type);
                if (n <= 0) ShowToast("Không đủ thức ăn cho đàn " + def.name.ToLower() + ".", "error");
                RefreshAnimalTexts();
            }, 14);
            Btn(ir, "collectAll", "Thu hoạch tất cả", "", win.W - 186, 54, 170, 42, UIF.Blue, () =>
            {
                int n = Game.CollectAll(type);
                if (n <= 0) ShowToast("Chưa có sản phẩm nào để thu hoạch.", "clock");
                RefreshAnimalTexts();
            }, 14);

            // Rows.
            RectTransform content;
            MakeScroll(0, 88, win.W, 326, out content);
            var indices = new List<int>();
            for (int i = 0; i < Game.Save.animals.Count; i++) if (Game.Save.animals[i].type == type) indices.Add(i);
            float rowH = 76f, gap = 8f;
            float contentH = Mathf.Max(326, 8 + indices.Count * (rowH + gap));
            content.sizeDelta = new Vector2(0, contentH);

            for (int k = 0; k < indices.Count; k++)
            {
                int index = indices[k];
                int ordinal = k;
                float y = -8 - k * (rowH + gap);
                var rowFill = UIF.Card(content, "animal_" + index, new Vector2(0, 1), new Vector2(0, 1), new Vector2(4, y), new Vector2(win.W - 18, rowH), UIF.Cream, UIF.WoodDark, false);
                var row = rowFill.transform.parent;
                IconAt(row, "icon", chickens ? "chicken" : "cow", 10, 16, 44);
                string petName = def.animalNames != null && def.animalNames.Length > 0 ? def.animalNames[ordinal % def.animalNames.Length] : def.name;
                Txt(row, "name", petName, 18, UIF.TextDark, TextAnchor.MiddleLeft, 66, 42, 220, 24, true);
                var stateText = Txt(row, "state", "", 14, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 66, 18, 330, 22);
                var btn = Btn(row, "action", "Cho ăn", "", win.W - 204, 16, 170, 44, UIF.Green, () => RowAction(index, type), 15);
                var rowData = new AnimalRow { Index = index, State = stateText, Action = btn, ActionText = btn.transform.Find("label")?.GetComponent<Text>() };
                rows.Add(rowData);
            }

            // Footer: buy more.
            var foot = CardAt(win.Body, "foot", 0, 4, win.W, 76, new Color(.93f, .85f, .68f), false);
            var fr = foot.transform.parent;
            int count = Game.AnimalCount(type);
            int max = Game.AnimalMax(type);
            int cost = Game.AnimalCost(type);
            Txt(fr, "title", "Mở rộng đàn", 17, UIF.TextDark, TextAnchor.MiddleLeft, 14, 40, 300, 24, true);
            Txt(fr, "sub", "Đang có " + count + "/" + max + " " + (chickens ? "gà mái" : "bò sữa") + ".", 13, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 14, 16, 420, 20);
            var buy = Btn(fr, "buy", count < max ? "Mua thêm (" + GameDB.Number(cost) + " xu)" : "Đàn đã đông đủ", "plus", win.W - 250, 18, 236, 42, count < max ? UIF.Green : new Color(.58f, .54f, .47f), () =>
            {
                if (Game.BuyAnimal(type)) Later(() => ShowAnimals(type));
            }, 15);
            buy.interactable = count < max && Game.Save.coins >= cost;

            void RefreshAnimalTexts()
            {
                for (int k = 0; k < rows.Count; k++) UpdateAnimalRow(rows[k], type);
                infoFeed.text = "Trong túi: " + Game.Save.Count(def.feedItemId) + " " + GameDB.ItemName(def.feedItemId);
                Game.RefreshAllUI();
            }

            for (int k = 0; k < rows.Count; k++) UpdateAnimalRow(rows[k], type);
            tick = () =>
            {
                for (int k = 0; k < rows.Count; k++) UpdateAnimalRow(rows[k], type);
            };
        }

        void RowAction(int index, string type)
        {
            if (index < 0 || index >= Game.Save.animals.Count) return;
            var a = Game.Save.animals[index];
            if (a.hasProduct) Game.CollectAnimal(index);
            else if (a.IsProducing) Game.SpeedUpAnimal(index);
            else Game.FeedAnimal(index);
            Game.RefreshAllUI();
        }

        void UpdateAnimalRow(AnimalRow row, string type)
        {
            if (row.Index >= Game.Save.animals.Count) return;
            var a = Game.Save.animals[row.Index];
            var def = GameDB.Animals[type];
            if (a.hasProduct)
            {
                row.State.text = "Sẵn sàng thu hoạch " + GameDB.ItemName(def.productItemId) + "!";
                row.State.color = UIF.GreenDark;
                if (row.ActionText != null) row.ActionText.text = "Thu hoạch";
                row.Action.interactable = true;
            }
            else if (a.IsProducing)
            {
                double remain = (new DateTime(a.readyTicks) - DateTime.UtcNow).TotalSeconds;
                if (remain <= 0) remain = 0;
                int gems = Game.GemsFor((float)remain);
                row.State.text = "Đang cho sản phẩm • còn " + GameDB.ShortTime((float)remain);
                row.State.color = new Color(.47f, .36f, .22f);
                if (row.ActionText != null) row.ActionText.text = "Tăng tốc (" + gems + " gem)";
                row.Action.interactable = Game.Save.gems >= gems;
            }
            else
            {
                bool enough = Game.Save.Count(def.feedItemId) >= def.feedCount;
                row.State.text = enough ? "Đang đói • sẵn sàng cho ăn" : "Đang đói • cần " + def.feedCount + " " + GameDB.ItemName(def.feedItemId);
                row.State.color = enough ? new Color(.55f, .42f, .20f) : UIF.Red;
                if (row.ActionText != null) row.ActionText.text = "Cho ăn";
                row.Action.interactable = enough;
            }
        }

        // ------------------------------------------------------------- production

        public void ShowProduction(string buildingId)
        {
            var bdef = GameDB.Building(buildingId);
            string title = bdef != null ? bdef.name : buildingId;
            var win = Begin(title, 900, 650);

            if (Game.Save.level < bdef.unlockLevel)
            {
                IconAt(win.Body, "lock", "lock", win.W / 2f - 55, win.H - 210, 110);
                Txt(win.Body, "locked", "Công trình này mở khóa ở cấp " + bdef.unlockLevel + ".", 22, UIF.TextDark, TextAnchor.MiddleCenter, 20, win.H - 260, win.W - 40, 34, true);
                Txt(win.Body, "locked2", bdef.desc, 16, new Color(.45f, .31f, .18f), TextAnchor.MiddleCenter, 60, win.H - 300, win.W - 120, 50);
                Btn(win.Body, "closeL", "Đã hiểu", "", win.W / 2f - 120, 30, 240, 50, UIF.Wood, Close);
                return;
            }

            var active = CardAt(win.Body, "active", 0, win.H - 174, win.W, 166, new Color(1f, .93f, .76f), false);
            var ar = active.transform.parent;
            var activeIcon = UIF.ImageAt(ar, "icon", Art.Icon(bdef.icon), Color.white, Vector2.zero, Vector2.zero, new Vector2(16, 82), new Vector2(64, 64));
            var activeName = Txt(ar, "name", "Chưa có gì đang làm", 21, UIF.TextDark, TextAnchor.MiddleLeft, 94, 128, 430, 28, true);
            var activeStatus = Txt(ar, "status", "Chọn một công thức bên dưới để bắt đầu.", 14, new Color(.47f, .35f, .20f), TextAnchor.MiddleLeft, 94, 106, 430, 22);
            var barBg = UIF.ImageAt(ar, "barBg", Art.Bar, new Color(.35f, .23f, .11f, .22f), Vector2.zero, Vector2.zero, new Vector2(94, 78), new Vector2(430, 16), true);
            var barFill = UIF.ImageAt(barBg.transform, "fill", Art.Bar, UIF.Green, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(1, 0), new Vector2(0, 13), true).rectTransform;
            var detail = Txt(ar, "detail", "", 13, new Color(.52f, .40f, .26f), TextAnchor.MiddleLeft, 94, 52, 430, 20);
            Button collectBtn = null;
            Button speedBtn = null;
            var recipeRows = new List<RecipeRow>();
            collectBtn = Btn(ar, "collect", "Nhận", "check", win.W - 214, 100, 186, 48, UIF.Green, () =>
            {
                Game.CollectProduction(buildingId);
                UpdateProduction();
            }, 17);
            speedBtn = Btn(ar, "speed", "Tăng tốc", "gem", win.W - 214, 100, 186, 48, UIF.Blue, () =>
            {
                Game.SpeedUpProduction(buildingId);
                UpdateProduction();
            }, 16);
            collectBtn.gameObject.SetActive(false);

            // Recipe cards below the active strip.
            float cardH = 158f, gap = 10f;
            float startY = win.H - 174f - 166f - 24f;
            var recipes = GameDB.RecipesByBuilding.TryGetValue(buildingId, out var list) ? list : new List<RecipeDef>();
            for (int i = 0; i < recipes.Count; i++)
            {
                var recipe = recipes[i];
                float y = startY - i * (cardH + gap);
                var fill = CardAt(win.Body, "recipe_" + recipe.id, 0, y, win.W, cardH, UIF.Cream, true);
                var card = fill.transform.parent;

                var icon = UIF.ImageAt(card, "icon", Art.Icon(recipe.icon), Color.white, Vector2.zero, Vector2.zero, new Vector2(14, 80), new Vector2(62, 62));
                Txt(card, "name", recipe.name, 21, UIF.TextDark, TextAnchor.MiddleLeft, 90, 120, 260, 26, true);
                Txt(card, "desc", recipe.desc, 13, new Color(.45f, .31f, .18f), TextAnchor.MiddleLeft, 90, 98, 400, 20);

                var ings = new List<Text>();
                var ingIcons = new List<Image>();
                for (int j = 0; j < recipe.ingredients.Length; j++)
                {
                    var ing = recipe.ingredients[j];
                    float ix = 90 + j * 118;
                    var chip = UIF.Card(card, "ing" + j, Vector2.zero, Vector2.zero, new Vector2(ix, 48), new Vector2(110, 42), new Color(.95f, .90f, .80f), new Color(.65f, .52f, .35f), false);
                    var cr = chip.transform.parent;
                    var item = GameDB.Item(ing.itemId);
                    var ic = UIF.ImageAt(cr, "icon", Art.Icon(item != null ? item.icon : "bag"), Color.white, Vector2.zero, Vector2.zero, new Vector2(4, 6), new Vector2(30, 30));
                    var tx = Txt(cr, "n", "x" + ing.count, 15, UIF.TextDark, TextAnchor.MiddleLeft, 38, 10, 68, 22, true);
                    ings.Add(tx);
                    ingIcons.Add(ic);
                }

                Txt(card, "time", GameDB.ShortTime(recipe.seconds) + "  •  " + recipe.xp + " XP", 14, UIF.GoldDark, TextAnchor.MiddleLeft, 90, 20, 260, 22, true);
                int levelLock = recipe.unlockLevel;
                var craft = Btn(card, "craft", "Chế biến", "", win.W - 194, 54, 170, 52, UIF.Green, () =>
                {
                    if (Game.StartCraft(buildingId, recipe.id)) UpdateProduction();
                }, 17);
                if (Game.Save.level < levelLock)
                {
                    craft.interactable = false;
                    var ct = craft.transform.Find("label")?.GetComponent<Text>();
                    if (ct != null) ct.text = "Cấp " + levelLock;
                }

                recipeRows.Add(new RecipeRow
                {
                    Def = recipe,
                    Button = craft,
                    Label = craft.transform.Find("label")?.GetComponent<Text>(),
                    Ingredients = ings,
                    Icons = ingIcons
                });
            }

            void UpdateProduction()
            {
                var prod = Game.Save.ProductionFor(buildingId);
                bool activeProd = prod != null;
                for (int i = 0; i < recipeRows.Count; i++)
                {
                    var rr = recipeRows[i];
                    bool locked = Game.Save.level < rr.Def.unlockLevel;
                    bool enough = Game.CanCraft(rr.Def);
                    rr.Button.interactable = !locked && !activeProd && enough;
                    if (rr.Label != null) rr.Label.text = locked ? "Cấp " + rr.Def.unlockLevel : (activeProd ? "Đang bận" : "Chế biến");
                    for (int j = 0; j < rr.Def.ingredients.Length && j < rr.Ingredients.Count; j++)
                    {
                        var ing = rr.Def.ingredients[j];
                        bool has = Game.Save.Count(ing.itemId) >= ing.count;
                        rr.Ingredients[j].color = has ? UIF.GreenDark : UIF.Red;
                        if (j < rr.Icons.Count) rr.Icons[j].color = has ? Color.white : new Color(.6f, .55f, .5f);
                    }
                }

                if (prod == null)
                {
                    activeIcon.sprite = Art.Icon(bdef.icon);
                    activeIcon.color = new Color(.75f, .72f, .64f);
                    activeName.text = "Chưa có gì đang làm";
                    activeStatus.text = "Chọn một công thức bên dưới để bắt đầu.";
                    detail.text = "";
                    barFill.sizeDelta = new Vector2(0, 13);
                    collectBtn.gameObject.SetActive(false);
                    speedBtn.gameObject.SetActive(false);
                    return;
                }

                var recipe = GameDB.Recipe(prod.recipeId);
                if (recipe == null) return;
                var outItem = GameDB.Item(recipe.outputItemId);
                activeIcon.sprite = Art.Icon(outItem != null ? outItem.icon : recipe.icon);
                activeIcon.color = Color.white;
                activeName.text = recipe.name;
                detail.text = "Sản phẩm: " + recipe.outputCount + " " + (outItem != null ? outItem.name : recipe.outputItemId);
                float total = Mathf.Max(1f, (float)(prod.readyTicks - prod.startedTicks) / TimeSpan.TicksPerSecond);
                double remain = (new DateTime(prod.readyTicks) - DateTime.UtcNow).TotalSeconds;
                float ratio = Mathf.Clamp01(1f - (float)remain / total);
                barFill.sizeDelta = new Vector2(428f * ratio, 13);
                if (prod.IsReady)
                {
                    activeStatus.text = "Đã hoàn thành! Nhận sản phẩm thôi.";
                    activeStatus.color = UIF.GreenDark;
                    collectBtn.gameObject.SetActive(true);
                    speedBtn.gameObject.SetActive(false);
                }
                else
                {
                    activeStatus.text = "Đang làm... còn " + GameDB.ShortTime((float)Math.Max(0d, remain));
                    activeStatus.color = new Color(.47f, .35f, .20f);
                    int gems = Game.GemsFor((float)Math.Max(0d, remain));
                    var st = speedBtn.transform.Find("label")?.GetComponent<Text>();
                    if (st != null) st.text = "Tăng tốc (" + gems + " gem)";
                    collectBtn.gameObject.SetActive(false);
                    speedBtn.gameObject.SetActive(true);
                    speedBtn.interactable = Game.Save.gems >= gems;
                }
            }

            UpdateProduction();
            tick = UpdateProduction;
        }

        // ----------------------------------------------------------------- quests

        public void ShowQuests()
        {
            var win = Begin("Nhiệm Vụ", 800, 640);
            int step = Game.Save.questStep;

            var card = CardAt(win.Body, "current", 0, win.H - 210, win.W, 202, new Color(1f, .92f, .73f), true);
            var cr = card.transform.parent;
            if (step >= GameDB.Quests.Count)
            {
                IconAt(cr, "trophy", "trophy", 22, 64, 76);
                Txt(cr, "title", "Bạn đã hoàn thành tất cả nhiệm vụ!", 23, UIF.TextDark, TextAnchor.MiddleLeft, 116, 140, 600, 30, true);
                Txt(cr, "desc", "Nông trại đã rộng lớn và đông vui. Hãy tiếp tục giao hàng, chế biến và mở rộng nhé!", 15, new Color(.43f, .30f, .17f), TextAnchor.UpperLeft, 116, 80, 610, 50);
            }
            else
            {
                var q = GameDB.Quests[step];
                int metric = Game.Save.QuestMetric(q.metric);
                int target = Mathf.Max(1, q.target);
                IconAt(cr, "icon", "scroll", 22, 64, 72);
                Txt(cr, "step", "NHIỆM VỤ " + (step + 1) + " / " + GameDB.Quests.Count, 13, new Color(.55f, .34f, .12f), TextAnchor.MiddleLeft, 112, 166, 420, 22, true);
                Txt(cr, "title", q.title, 23, UIF.TextDark, TextAnchor.MiddleLeft, 112, 132, 600, 30, true);
                Txt(cr, "desc", q.text, 15, new Color(.43f, .30f, .17f), TextAnchor.UpperLeft, 112, 78, 560, 48);
                var barBg = UIF.ImageAt(cr, "barBg", Art.Bar, new Color(.35f, .23f, .11f, .22f), Vector2.zero, Vector2.zero, new Vector2(112, 54), new Vector2(330, 15), true);
                UIF.ImageAt(barBg.transform, "fill", Art.Bar, UIF.Green, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(1, 0), new Vector2(329f * Mathf.Clamp01(metric / (float)target), 12), true);
                Txt(cr, "progress", Mathf.Min(metric, target) + "/" + target, 16, UIF.GreenDark, TextAnchor.MiddleLeft, 452, 48, 100, 24, true);

                UIF.ImageAt(cr, "coin", Art.Icon("coin"), Color.white, Vector2.zero, Vector2.zero, new Vector2(112, 18), new Vector2(24, 24));
                Txt(cr, "coinTxt", "+" + q.coinReward, 15, UIF.GoldDark, TextAnchor.MiddleLeft, 138, 18, 80, 22, true);
                UIF.ImageAt(cr, "star", Art.Icon("star"), Color.white, Vector2.zero, Vector2.zero, new Vector2(220, 18), new Vector2(24, 24));
                Txt(cr, "xpTxt", "+" + q.xpReward + " XP", 15, new Color(.46f, .32f, .18f), TextAnchor.MiddleLeft, 246, 18, 90, 22, true);

                Btn(cr, "go", "Đi tới", "sparkle", win.W - 186, 48, 160, 46, UIF.Green, () =>
                {
                    Close();
                    Game.ShowQuestGuide();
                }, 16);
            }

            RectTransform content;
            MakeScroll(0, 0, win.W, win.H - 220, out content);
            float rowH = 54f, gap = 6f;
            float contentH = Mathf.Max(win.H - 220, 8 + GameDB.Quests.Count * (rowH + gap));
            content.sizeDelta = new Vector2(0, contentH);
            for (int i = 0; i < GameDB.Quests.Count; i++)
            {
                var q = GameDB.Quests[i];
                float y = -8 - i * (rowH + gap);
                bool done = i < step;
                bool current = i == step;
                var rowFill = UIF.Card(content, "q" + i, new Vector2(0, 1), new Vector2(0, 1), new Vector2(4, y), new Vector2(win.W - 18, rowH), done ? new Color(.89f, .95f, .79f) : (current ? new Color(1f, .93f, .75f) : UIF.Cream), UIF.WoodDark, false);
                var row = rowFill.transform.parent;
                IconAt(row, "mark", done ? "check" : (current ? "star" : "scroll"), 8, 10, 34);
                Txt(row, "title", (i + 1) + ". " + q.title, 16, done ? UIF.GreenDark : (current ? UIF.TextDark : new Color(.52f, .44f, .34f)), TextAnchor.MiddleLeft, 50, 14, 430, 26, done || current);
                string state = done ? "Hoàn thành" : (current ? Mathf.Min(Game.Save.QuestMetric(q.metric), q.target) + "/" + q.target : "Chưa mở");
                Txt(row, "state", state, 14, done ? UIF.GreenDark : (current ? UIF.GoldDark : new Color(.55f, .47f, .36f)), TextAnchor.MiddleRight, win.W - 140, 14, 110, 26, true);
            }
        }

        // ---------------------------------------------------------------- profile

        public void ShowProfile()
        {
            var win = Begin("Nhà Nông Trại", 820, 600);
            var s = Game.Save;

            var avatarFill = CardAt(win.Body, "avatarCard", 18, win.H - 138, 128, 128, UIF.Cream, false);
            UIF.ImageAt(avatarFill.transform.parent, "avatar", Art.Avatar(0), Color.white, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(116, 116));
            Txt(win.Body, "name", "Bác Nông Dân", 30, UIF.TextDark, TextAnchor.MiddleLeft, 166, win.H - 64, 400, 34, true);
            Txt(win.Body, "lvl", "Cấp " + s.level + "  •  Nông trại Nắng Mai", 17, UIF.GoldDark, TextAnchor.MiddleLeft, 166, win.H - 92, 420, 26, true);
            Txt(win.Body, "since", "Bắt đầu làm nông từ " + new DateTime(s.createdTicks).ToLocalTime().ToString("dd/MM/yyyy"), 14, new Color(.48f, .35f, .21f), TextAnchor.MiddleLeft, 166, win.H - 114, 440, 22);

            string[] labels = { "Thu hoạch", "Đơn đã giao", "Lượt cho ăn", "Món chế biến", "Xu kiếm được", "Ô đất" };
            int[] values = { s.statHarvests, s.statOrders, s.statFeeds, s.statCrafts, s.statCoinsEarned, s.fieldCount };
            string[] icons = { "wheat", "truck", "chicken", "bakery", "coin", "leaf" };
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float x = 16 + col * 258;
                float y = 240 - row * 96;
                var card2 = CardAt(win.Body, "stat" + i, x, y, 238, 92, UIF.Cream, false);
                var cardRoot = card2.transform.parent;
                IconAt(cardRoot, "icon", icons[i], 10, 24, 42);
                Txt(cardRoot, "value", GameDB.Number(values[i]), 26, UIF.TextDark, TextAnchor.MiddleLeft, 62, 44, 170, 34, true);
                Txt(cardRoot, "label", labels[i], 13, new Color(.48f, .35f, .21f), TextAnchor.MiddleLeft, 62, 20, 170, 20);
            }

            Txt(win.Body, "achTitle", "Thành tựu", 17, new Color(.55f, .34f, .12f), TextAnchor.MiddleLeft, 18, 78, 200, 24, true);
            Achievement(win, 18, 22, "Người trồng trọt", "trophy", s.statHarvests >= 1);
            Achievement(win, 206, 22, "Tay giao hàng", "truck", s.statOrders >= 1);
            Achievement(win, 394, 22, "Thợ làm bánh", "bakery", s.statCrafts >= 1);
            Btn(win.Body, "help", "Hướng dẫn", "info", win.W - 176, 24, 158, 44, UIF.Blue, () => Game.OpenHelp(), 15);
        }

        void Achievement(Win win, float x, float y, string label, string icon, bool unlocked)
        {
            var fill = CardAt(win.Body, "ach_" + label, x, y, 176, 48, unlocked ? new Color(1f, .91f, .70f) : new Color(.90f, .87f, .80f), false);
            var root = fill.transform.parent;
            UIF.ImageAt(root, "icon", Art.Icon(icon), unlocked ? Color.white : new Color(.6f, .58f, .52f), Vector2.zero, Vector2.zero, new Vector2(7, 8), new Vector2(32, 32));
            Txt(root, "label", unlocked ? label : "Chưa mở", 12, unlocked ? UIF.TextDark : new Color(.52f, .48f, .41f), TextAnchor.MiddleLeft, 42, 13, 128, 22, unlocked);
        }

        // --------------------------------------------------------------- settings

        public void ShowSettings()
        {
            var win = Begin("Cài Đặt", 660, 560);
            var soundCard = CardAt(win.Body, "soundCard", 0, win.H - 96, win.W, 84, UIF.Cream, false);
            var scr = soundCard.transform.parent;
            IconAt(scr, "icon", "sound", 14, 18, 46);
            Txt(scr, "title", "Âm thanh", 19, UIF.TextDark, TextAnchor.MiddleLeft, 74, 44, 260, 26, true);
            Txt(scr, "sub", "Nhạc nền và hiệu ứng", 13, new Color(.48f, .35f, .21f), TextAnchor.MiddleLeft, 74, 22, 300, 20);
            var status = Txt(scr, "status", Sound.Muted ? "Đang tắt" : "Đang bật", 15, Sound.Muted ? UIF.Red : UIF.GreenDark, TextAnchor.MiddleRight, win.W - 260, 30, 110, 24, true);
            Btn(scr, "toggle", Sound.Muted ? "Bật" : "Tắt", "", win.W - 136, 22, 120, 42, Sound.Muted ? UIF.Green : UIF.Red, () =>
            {
                Game.ToggleSound();
                status.text = Sound.Muted ? "Đang tắt" : "Đang bật";
                status.color = Sound.Muted ? UIF.Red : UIF.GreenDark;
                var t = scr.Find("toggle").Find("label")?.GetComponent<Text>();
                if (t != null) t.text = Sound.Muted ? "Bật" : "Tắt";
            }, 15);

            var helpCard = CardAt(win.Body, "helpCard", 0, win.H - 192, win.W, 84, UIF.Cream, false);
            var hcr = helpCard.transform.parent;
            IconAt(hcr, "icon", "scroll", 14, 18, 46);
            Txt(hcr, "title", "Cách chơi", 19, UIF.TextDark, TextAnchor.MiddleLeft, 74, 44, 300, 26, true);
            Txt(hcr, "sub", "Trồng trọt, chăn nuôi, chế biến và giao hàng", 13, new Color(.48f, .35f, .21f), TextAnchor.MiddleLeft, 74, 22, 390, 20);
            Btn(hcr, "open", "Xem hướng dẫn", "", win.W - 196, 22, 180, 42, UIF.Blue, () => Game.OpenHelp(), 14);

            var credit = CardAt(win.Body, "credit", 0, win.H - 320, win.W, 116, new Color(.93f, .87f, .72f), false);
            var ccr = credit.transform.parent;
            Txt(ccr, "title", "Về Nông Trại Nắng Mai", 16, UIF.TextDark, TextAnchor.MiddleLeft, 16, 80, 400, 24, true);
            Txt(ccr, "text", "Toàn bộ đồ họa được vẽ bằng mã C# và âm thanh được tổng hợp ngay khi chạy — không sử dụng tài nguyên có bản quyền.\nFont Be Vietnam Pro (SIL Open Font License).", 13, new Color(.42f, .31f, .20f), TextAnchor.UpperLeft, 16, 24, win.W - 32, 54);
            Txt(ccr, "version", "Phiên bản 1.0", 12, new Color(.52f, .42f, .30f), TextAnchor.MiddleRight, win.W - 150, 80, 134, 22);

            Btn(win.Body, "reset", "Đặt lại nông trại", "reset", 0, 34, 220, 52, UIF.Red, () =>
            {
                ShowConfirm("Đặt lại nông trại?", "Toàn bộ tiến trình, xu, cấp độ và nông sản sẽ bị xóa. Bạn chắc chắn chứ?", "Xóa hết", () =>
                {
                    Game.ResetGame();
                });
            }, 16);
            Txt(win.Body, "resetHint", "Chỉ dùng khi bạn muốn bắt đầu lại từ đầu.", 13, new Color(.48f, .35f, .21f), TextAnchor.MiddleLeft, 236, 44, 400, 22);
        }

        // ------------------------------------------------------------------- help

        public void ShowHelp()
        {
            var win = Begin("Cách Chơi", 820, 640);
            RectTransform content;
            MakeScroll(0, 0, win.W, win.H, out content);

            string[][] sections =
            {
                new[] { "wheat", "Trồng trọt", "Chọn hạt giống trên thanh dưới rồi chạm vào ô đất trống. Cây sẽ lớn dần theo thời gian; khi chín, chạm vào ô đất để thu hoạch." },
                new[] { "chicken", "Chăn nuôi", "Chạm vào gà hoặc bò để cho ăn. Gà ăn lúa mì để đẻ trứng, bò ăn ngô để cho sữa. Chạm lại khi có sản phẩm để thu hoạch." },
                new[] { "windmill", "Chế biến", "Chạm vào cối xay gió, lò bánh hoặc xưởng sữa để chọn công thức. Bạn cần đủ nguyên liệu và chờ một chút để nhận thành phẩm." },
                new[] { "truck", "Giao hàng", "Chạm xe tải để xem đơn của khách. Giao đủ số lượng nông sản để nhận xu và kinh nghiệm. Đơn mới sẽ đến liên tục." },
                new[] { "coin", "Bán nông sản", "Mở Cửa hàng ở góc dưới bên phải để bán nông sản lấy xu. Dùng xu để mua thêm ô đất và vật nuôi." },
                new[] { "gem", "Đá quý", "Dùng đá quý để hoàn thành ngay một mẻ sản xuất hoặc sản phẩm vật nuôi. Bạn nhận đá quý khi lên cấp." }
            };

            float sectionH = 104f;
            float contentH = 16 + sections.Length * (sectionH + 10);
            content.sizeDelta = new Vector2(0, contentH);
            for (int i = 0; i < sections.Length; i++)
            {
                var sec = sections[i];
                float y = -8 - i * (sectionH + 10);
                var fill = UIF.Card(content, "help" + i, new Vector2(0, 1), new Vector2(0, 1), new Vector2(4, y), new Vector2(win.W - 18, sectionH), UIF.Cream, UIF.WoodDark, false);
                var r = fill.transform.parent;
                IconAt(r, "icon", sec[0], 14, 28, 48);
                Txt(r, "title", sec[1], 19, UIF.TextDark, TextAnchor.MiddleLeft, 76, 64, 300, 26, true);
                Txt(r, "text", sec[2], 14, new Color(.43f, .31f, .19f), TextAnchor.UpperLeft, 76, 14, win.W - 110, 48);
            }
        }

        // ---------------------------------------------------------------- welcome

        public void ShowWelcome()
        {
            var win = Begin("Chào mừng!", 880, 620);
            Txt(win.Body, "title", "NÔNG TRẠI NẮNG MAI", 42, new Color(.50f, .29f, .09f), TextAnchor.MiddleCenter, 0, win.H - 76, win.W, 52, true);
            Txt(win.Body, "sub", "Một chút nắng, một chút mưa, và thật nhiều niềm vui.", 17, new Color(.52f, .38f, .22f), TextAnchor.MiddleCenter, 0, win.H - 106, win.W, 26);

            UIF.ImageAt(win.Body, "farmer", Art.Avatar(0), Color.white, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 236), new Vector2(116, 116));
            UIF.ImageAt(win.Body, "left", Art.Icon("windmill"), new Color(1f, 1f, 1f, .92f), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(-226, 250), new Vector2(92, 92));
            UIF.ImageAt(win.Body, "right", Art.Icon("house"), new Color(1f, 1f, 1f, .92f), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(226, 250), new Vector2(92, 92));

            string[] icons = { "wheat", "chicken", "truck" };
            string[] titles = { "Gieo hạt", "Chăm vật nuôi", "Giao đơn hàng" };
            string[] subs = { "Chọn hạt giống rồi chạm ô đất trống.", "Cho gà, bò ăn để nhận trứng và sữa.", "Giao nông sản cho khách để nhận xu." };
            for (int i = 0; i < 3; i++)
            {
                float x = 32 + i * 276;
                var fill = UIF.Card(win.Body, "feature" + i, Vector2.zero, Vector2.zero, new Vector2(x, 112), new Vector2(252, 104), new Color(1f, .93f, .76f), UIF.WoodDark, false);
                var r = fill.transform.parent;
                IconAt(r, "icon", icons[i], 12, 28, 48);
                Txt(r, "title", titles[i], 17, UIF.TextDark, TextAnchor.MiddleLeft, 70, 62, 170, 24, true);
                Txt(r, "sub", subs[i], 12, new Color(.45f, .32f, .19f), TextAnchor.UpperLeft, 70, 18, 172, 42);
            }

            Btn(win.Body, "start", "Bắt đầu làm nông!", "leaf", win.W / 2f - 150, 30, 300, 60, UIF.Green, () =>
            {
                Game.StartNewSession();
                Close();
            }, 22);
            Txt(win.Body, "note", "Miễn phí • Đồ họa và âm thanh được tạo bằng mã", 12, new Color(.55f, .43f, .30f), TextAnchor.MiddleCenter, 0, 6, win.W, 20);
        }

        // ---------------------------------------------------------------- rewards

        public void ShowQuestReward(QuestDef quest, int number)
        {
            var win = Begin("Nhiệm vụ hoàn thành!", 600, 420);
            UIF.ImageAt(win.Body, "trophy", Art.Icon("trophy"), Color.white, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 212), new Vector2(96, 96));
            UIF.ImageAt(win.Body, "s1", Art.Icon("sparkle"), new Color(1f, .8f, .3f, .9f), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(-92, 240), new Vector2(28, 28));
            UIF.ImageAt(win.Body, "s2", Art.Icon("star"), new Color(1f, .85f, .35f, .9f), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(90, 250), new Vector2(26, 26));
            Txt(win.Body, "number", "Nhiệm vụ " + number + " / " + GameDB.Quests.Count, 14, new Color(.55f, .34f, .12f), TextAnchor.MiddleCenter, 0, 182, win.W, 22, true);
            Txt(win.Body, "title", quest.title, 24, UIF.TextDark, TextAnchor.MiddleCenter, 20, 140, win.W - 40, 32, true);
            var coinCard = CardAt(win.Body, "coins", win.W / 2f - 174, 86, 160, 42, new Color(1f, .93f, .72f), false);
            IconAt(coinCard.transform.parent, "icon", "coin", 12, 8, 26);
            Txt(coinCard.transform.parent, "n", "+" + quest.coinReward + " xu", 16, UIF.GoldDark, TextAnchor.MiddleLeft, 44, 10, 108, 22, true);
            var xpCard = CardAt(win.Body, "xp", win.W / 2f + 14, 86, 160, 42, new Color(.91f, .95f, .83f), false);
            IconAt(xpCard.transform.parent, "icon", "star", 12, 8, 26);
            Txt(xpCard.transform.parent, "n", "+" + quest.xpReward + " XP", 16, UIF.GreenDark, TextAnchor.MiddleLeft, 44, 10, 108, 22, true);
            Txt(win.Body, "note", "Phần thưởng đã được cộng vào tài khoản.", 13, new Color(.48f, .35f, .21f), TextAnchor.MiddleCenter, 20, 66, win.W - 40, 20);
            Btn(win.Body, "ok", "Tuyệt vời!", "", win.W / 2f - 110, 16, 220, 44, UIF.Green, Close, 18);
        }

        public void ShowLevelUp(int level, List<string> unlocks)
        {
            var win = Begin("Lên cấp!", 620, 480);
            UIF.ImageAt(win.Body, "star", Art.Icon("star"), Color.white, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 264), new Vector2(84, 84));
            Txt(win.Body, "title", "Cấp " + level + "!", 38, new Color(.50f, .29f, .09f), TextAnchor.MiddleCenter, 0, 210, win.W, 50, true);
            Txt(win.Body, "sub", "Nông trại của bạn vừa lớn hơn một chút.", 15, new Color(.52f, .38f, .22f), TextAnchor.MiddleCenter, 0, 184, win.W, 24);
            Txt(win.Body, "unlockTitle", "Mở khóa mới", 16, UIF.GoldDark, TextAnchor.MiddleCenter, 0, 150, win.W, 24, true);
            if (unlocks != null && unlocks.Count > 0)
            {
                for (int i = 0; i < unlocks.Count && i < 3; i++)
                {
                    Txt(win.Body, "u" + i, "•  " + unlocks[i], 16, UIF.TextDark, TextAnchor.MiddleCenter, 40, 128 - i * 24, win.W - 80, 24, true);
                }
            }
            else
            {
                Txt(win.Body, "none", "Bạn đã sẵn sàng cho những mùa vụ mới!", 16, UIF.TextDark, TextAnchor.MiddleCenter, 30, 118, win.W - 60, 24, true);
            }
            Btn(win.Body, "ok", "Tuyệt vời!", "", win.W / 2f - 110, 24, 220, 50, UIF.Green, Close, 19);
        }

        public void ShowReturn(string away, int fieldsReady, int animalsReady, int craftsReady)
        {
            var win = Begin("Chào mừng trở lại!", 640, 480);
            UIF.ImageAt(win.Body, "sun", Art.Icon("sparkle"), Color.white, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 260), new Vector2(80, 80));
            Txt(win.Body, "title", "Nông trại nhớ bạn!", 30, new Color(.50f, .29f, .09f), TextAnchor.MiddleCenter, 0, 208, win.W, 40, true);
            Txt(win.Body, "away", "Bạn đã vắng " + away + ".", 16, new Color(.52f, .38f, .22f), TextAnchor.MiddleCenter, 0, 186, win.W, 24);
            SummaryRow(win, 146, "wheat", "Cây đã chín", fieldsReady);
            SummaryRow(win, 104, "egg", "Sản phẩm vật nuôi", animalsReady);
            SummaryRow(win, 62, "clock", "Mẻ chế biến hoàn thành", craftsReady);
            Btn(win.Body, "ok", "Ra đồng thôi!", "leaf", win.W / 2f - 135, 12, 270, 44, UIF.Green, Close, 18);
        }

        void SummaryRow(Win win, float y, string icon, string label, int value)
        {
            var fill = CardAt(win.Body, "sum_" + label, win.W / 2f - 210, y, 420, 38, UIF.Cream, false);
            var r = fill.transform.parent;
            IconAt(r, "icon", icon, 10, 4, 30);
            Txt(r, "label", label, 14, UIF.TextDark, TextAnchor.MiddleLeft, 48, 7, 260, 24);
            Txt(r, "value", value.ToString(), 16, value > 0 ? UIF.GreenDark : new Color(.55f, .50f, .44f), TextAnchor.MiddleRight, 330, 7, 76, 24, true);
        }

        public void ShowConfirm(string title, string message, string yesLabel, Action onYes)
        {
            var win = Begin(title, 620, 380);
            Txt(win.Body, "message", message, 17, UIF.TextDark, TextAnchor.MiddleCenter, 20, 110, win.W - 40, 130);
            Btn(win.Body, "no", "Hủy", "", 48, 30, 230, 54, UIF.Wood, Close, 18);
            Btn(win.Body, "yes", yesLabel, "", win.W - 278, 30, 230, 54, UIF.Red, () =>
            {
                Close();
                Later(() => { if (onYes != null) onYes(); });
            }, 18);
        }

        // ------------------------------------------------------------------ types

        class AnimalRow
        {
            public int Index;
            public Text State;
            public Button Action;
            public Text ActionText;
        }

        class RecipeRow
        {
            public RecipeDef Def;
            public Button Button;
            public Text Label;
            public List<Text> Ingredients = new List<Text>();
            public List<Image> Icons = new List<Image>();
        }

        struct ToastItem
        {
            public string Message;
            public string Icon;
            public float Seconds;
        }
    }
}

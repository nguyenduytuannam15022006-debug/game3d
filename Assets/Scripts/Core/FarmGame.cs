using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SunnyFarm
{
    /// <summary>
    /// The heart of the game: owns the save, the economy, the timers and
    /// wires the world together with the HUD and modal windows.
    /// </summary>
    public class FarmGame : MonoBehaviour
    {
        public static FarmGame Instance;

        public SaveData Save;
        public Camera Cam;
        public WorldView World;
        public Hud HudView;
        public Panels Panels;
        public string SelectedSeedId { get; private set; }

        const string SaveFileName = "nong-trai-nang-mai-save.json";
        const int MaxFields = 9;
        const int MaxChickens = 6;
        const int MaxCows = 3;

        int nextOrderId = 1;
        bool dirty;
        bool readyForPlay;
        bool quitting;
        float nextWorldTick;
        float nextHudTick;
        float nextQuestCheck;
        float nextSaveTime;

        float awaySeconds;
        int awayFields;
        int awayAnimals;
        int awayCrafts;
        bool hasAwaySummary;

        public bool InputBlocked
        {
            get { return Panels != null && Panels.IsOpen; }
        }

        public string GuideName
        {
            get
            {
                if (!readyForPlay || Save == null) return "";
                int step = Save.questStep;
                if (step < 0 || step >= GameDB.Quests.Count) return "";
                return GameDB.Quests[step].guide;
            }
        }

        public int NextFieldCost
        {
            get
            {
                if (Save == null) return 260;
                int[] costs = { 260, 620, 1100 };
                int i = Mathf.Clamp(Save.fieldCount - 6, 0, costs.Length - 1);
                return costs[i];
            }
        }

        // ------------------------------------------------------------------ boot

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            LoadGame();
            UIF.Init();
            UIF.ClickHook = PlayClick;
            Sound.Init(Save.muted);

            BuildCamera();
            BuildUI();
            BuildWorld();

            EnsureSelectedSeed();
            nextSaveTime = Time.unscaledTime + 10f;
        }

        void Start()
        {
            StartCoroutine(IntroRoutine());
        }

        IEnumerator IntroRoutine()
        {
            // Let the canvases finish their first layout pass.
            yield return null;
            if (Panels == null) yield break;

            if (!Save.welcomeShown)
            {
                Panels.ShowWelcome();
                yield break;
            }

            readyForPlay = true;
            RefreshAllUI();
            SetGuideFromQuest();

            if (hasAwaySummary)
            {
                Panels.ShowReturn(GameDB.ShortTime(awaySeconds), awayFields, awayAnimals, awayCrafts);
                hasAwaySummary = false;
            }
        }

        static void PlayClick()
        {
            Sound.Play("click");
        }

        void BuildCamera()
        {
            var go = new GameObject("Farm Camera");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 3.95f, -10f);
            Cam = go.AddComponent<Camera>();
            Cam.orthographic = true;
            Cam.orthographicSize = 4.95f;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = GameDB.Hex("#82CBE0");
            Cam.nearClipPlane = 0.1f;
            Cam.farClipPlane = 100f;
            Cam.depth = 0f;
            go.tag = "MainCamera";

            if (UnityEngine.Object.FindAnyObjectByType<AudioListener>() == null)
                go.AddComponent<AudioListener>();
        }

        void BuildUI()
        {
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                es.transform.SetParent(transform, false);
            }

            var hudCanvas = MakeCanvas("HUD Canvas", 10);
            var panelCanvas = MakeCanvas("Panel Canvas", 20);

            Panels = Panels.Create(this, panelCanvas.transform);
            HudView = Hud.Create(this, hudCanvas.transform);
        }

        static Canvas MakeCanvas(string name, int order)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        void BuildWorld()
        {
            World = WorldView.Create(this, Cam, transform);
        }

        public void OnHudBuilt(Hud hud)
        {
            HudView = hud;
            hud.RefreshAll();
        }

        // --------------------------------------------------------------- update

        void Update()
        {
            if (Save == null) return;

            if (Time.unscaledTime >= nextWorldTick)
            {
                nextWorldTick = Time.unscaledTime + 0.5f;
                TickWorld();
            }

            if (Time.unscaledTime >= nextHudTick)
            {
                nextHudTick = Time.unscaledTime + 1f;
                if (HudView != null) HudView.RefreshAll();
                if (World != null) World.RefreshStatusBubbles();
            }

            if (readyForPlay && Time.unscaledTime >= nextQuestCheck)
            {
                nextQuestCheck = Time.unscaledTime + 1.5f;
                CheckQuests();
            }

            if (dirty && Time.unscaledTime >= nextSaveTime)
            {
                nextSaveTime = Time.unscaledTime + 10f;
                SaveNow();
            }
        }

        void TickWorld()
        {
            long now = DateTime.UtcNow.Ticks;
            bool changed = false;
            if (Save.animals != null)
            {
                for (int i = 0; i < Save.animals.Count; i++)
                {
                    var a = Save.animals[i];
                    if (!a.hasProduct && a.readyTicks > 0 && now >= a.readyTicks)
                    {
                        a.hasProduct = true;
                        a.readyTicks = 0;
                        changed = true;
                    }
                }
            }
            if (changed) dirty = true;

            if (World != null)
            {
                World.RefreshAllFields();
                if (changed) World.RefreshAllAnimals();
                World.RefreshStatusBubbles();
                World.SetGuide(GuideName);
            }
        }

        // ---------------------------------------------------------- save / load

        static string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, SaveFileName); }
        }

        void LoadGame()
        {
            bool existed = File.Exists(SavePath);
            if (existed)
            {
                try
                {
                    string json = File.ReadAllText(SavePath);
                    Save = JsonUtility.FromJson<SaveData>(json);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("Không đọc được bản lưu, tạo nông trại mới. " + e.Message);
                    Save = null;
                }
            }

            if (Save == null)
            {
                Save = SaveData.CreateNew();
                existed = false;
            }

            Save.Normalize();
            SelectedSeedId = "wheat";

            if (Save.lastSeenTicks > 0)
            {
                var away = DateTime.UtcNow - new DateTime(Save.lastSeenTicks);
                awaySeconds = Mathf.Max(0f, (float)away.TotalSeconds);
            }
            else
            {
                awaySeconds = 0f;
            }

            ProcessFinishedAnimals();
            nextOrderId = Save.GetOrderNumber();
            EnsureOrders();

            awayFields = CountReadyFields();
            awayAnimals = CountReadyAnimalProducts();
            awayCrafts = CountReadyProductions();
            hasAwaySummary = existed && Save.welcomeShown && awaySeconds > 90f &&
                             (awayFields + awayAnimals + awayCrafts) > 0;
        }

        void ProcessFinishedAnimals()
        {
            long now = DateTime.UtcNow.Ticks;
            if (Save.animals == null) return;
            for (int i = 0; i < Save.animals.Count; i++)
            {
                var a = Save.animals[i];
                if (!a.hasProduct && a.readyTicks > 0 && now >= a.readyTicks)
                {
                    a.hasProduct = true;
                    a.readyTicks = 0;
                }
            }
        }

        int CountReadyFields()
        {
            int n = 0;
            for (int i = 0; i < Save.fieldCount && i < Save.fields.Count; i++)
            {
                var f = Save.fields[i];
                if (!f.IsEmpty && f.IsReady) n++;
            }
            return n;
        }

        int CountReadyAnimalProducts()
        {
            int n = 0;
            for (int i = 0; i < Save.animals.Count; i++) if (Save.animals[i].hasProduct) n++;
            return n;
        }

        int CountReadyProductions()
        {
            int n = 0;
            for (int i = 0; i < Save.productions.Count; i++)
                if (Save.productions[i] != null && Save.productions[i].IsReady) n++;
            return n;
        }

        public void SaveNow()
        {
            if (Save == null) return;
            try
            {
                Save.lastSeenTicks = DateTime.UtcNow.Ticks;
                string dir = Application.persistentDataPath;
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(SavePath, JsonUtility.ToJson(Save, true));
                dirty = false;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Không ghi được bản lưu: " + e.Message);
            }
        }

        void Dirty()
        {
            dirty = true;
            if (Time.unscaledTime >= nextSaveTime - 8f) nextSaveTime = Time.unscaledTime + 2f;
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) SaveNow();
            else if (Save != null) TickWorld();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) SaveNow();
            else if (Save != null) TickWorld();
        }

        void OnApplicationQuit()
        {
            quitting = true;
            SaveNow();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (!quitting && Application.isPlaying) SaveNow();
        }

        // --------------------------------------------------------------- orders

        void EnsureOrders()
        {
            if (Save.orders == null) Save.orders = new List<OrderState>();

            for (int i = Save.orders.Count - 1; i >= 0; i--)
            {
                var o = Save.orders[i];
                if (!IsOrderValid(o))
                {
                    Save.orders.RemoveAt(i);
                    continue;
                }
                // Merge duplicate stacks so display and completion always agree.
                for (int a = 0; a < o.items.Count; a++)
                {
                    for (int b = o.items.Count - 1; b > a; b--)
                    {
                        if (o.items[a].itemId == o.items[b].itemId)
                        {
                            o.items[a].count += o.items[b].count;
                            o.items.RemoveAt(b);
                        }
                    }
                }
            }

            while (Save.orders.Count > 3) Save.orders.RemoveAt(Save.orders.Count - 1);
            while (Save.orders.Count < 3) Save.orders.Add(GenerateOrder());
        }

        static bool IsOrderValid(OrderState o)
        {
            if (o == null || o.items == null || o.items.Count == 0 || o.coins <= 0) return false;
            for (int i = 0; i < o.items.Count; i++)
            {
                var it = o.items[i];
                if (it == null || it.count <= 0 || GameDB.Item(it.itemId) == null) return false;
            }
            return !string.IsNullOrEmpty(o.customer);
        }

        OrderState GenerateOrder()
        {
            int level = Save != null ? Save.level : 1;
            var pool = new List<string>();

            // Crops are always the backbone of an order.
            for (int i = 0; i < GameDB.Crops.Count; i++)
                if (GameDB.Crops[i].unlockLevel <= level) pool.Add(GameDB.Crops[i].id);

            // Animal goods appear once the farm starts to diversify.
            if (level >= 2) pool.Add("egg");
            if (level >= 3) pool.Add("milk");

            // Prepared goods become interesting a little later.
            if (level >= 2) pool.Add("flour");
            if (level >= 3) pool.Add("bread");
            if (level >= 4) { pool.Add("butter"); pool.Add("cheese"); }
            if (level >= 5) pool.Add("cookie");

            int types = level <= 2 ? (UnityEngine.Random.value < 0.6f ? 1 : 2) : UnityEngine.Random.Range(2, 4);
            types = Mathf.Clamp(types, 1, Mathf.Min(3, pool.Count));

            var order = new OrderState
            {
                id = nextOrderId++,
                customer = GameDB.Customers[UnityEngine.Random.Range(0, GameDB.Customers.Length)],
                avatar = UnityEngine.Random.Range(0, 6),
                coins = 0,
                xp = 0
            };

            int totalValue = 0, totalXp = 0;
            for (int t = 0; t < types && pool.Count > 0; t++)
            {
                int pick = UnityEngine.Random.Range(0, pool.Count);
                string id = pool[pick];
                pool.RemoveAt(pick);

                var item = GameDB.Item(id);
                if (item == null) continue;
                int count;
                if (item.kind == ItemKind.Crop) count = UnityEngine.Random.Range(2, level >= 4 ? 6 : 5);
                else count = UnityEngine.Random.Range(1, 3);

                order.items.Add(new OrderItemState { itemId = id, count = count });
                totalValue += item.sellPrice * count;
                totalXp += item.xp * count;
            }

            if (order.items.Count == 0)
            {
                order.items.Add(new OrderItemState { itemId = "wheat", count = 2 });
                totalValue = GameDB.SellPrice("wheat") * 2;
                totalXp = 4;
            }

            float coinValue = totalValue * 1.6f + 8f + level * 3f;
            order.coins = Mathf.Max(12, Mathf.RoundToInt(coinValue / 5f) * 5);
            order.xp = Mathf.Max(5, Mathf.RoundToInt(totalXp * 1.6f + level * 2f));
            return order;
        }

        public bool CanFulfill(OrderState order)
        {
            if (!IsOrderValid(order)) return false;
            var needed = new Dictionary<string, int>();
            for (int i = 0; i < order.items.Count; i++)
            {
                var it = order.items[i];
                int have;
                needed.TryGetValue(it.itemId, out have);
                needed[it.itemId] = have + it.count;
            }
            foreach (var pair in needed)
                if (Save.Count(pair.Key) < pair.Value) return false;
            return true;
        }

        public bool FulfillOrder(int index)
        {
            if (Save.orders == null || index < 0 || index >= Save.orders.Count) return false;
            var order = Save.orders[index];
            if (!CanFulfill(order))
            {
                Toast("Chưa đủ nông sản cho đơn hàng này.", "error");
                Sound.Play("error");
                return false;
            }

            var needed = new Dictionary<string, int>();
            for (int i = 0; i < order.items.Count; i++)
            {
                var it = order.items[i];
                int have;
                needed.TryGetValue(it.itemId, out have);
                needed[it.itemId] = have + it.count;
            }
            foreach (var pair in needed) Save.TryRemove(pair.Key, pair.Value);

            EarnCoins(order.coins);
            Save.statOrders++;
            CheckQuests();
            AddXp(order.xp);

            Save.orders[index] = GenerateOrder();
            Sound.Play("order");
            Toast("Đã giao đơn cho " + order.customer + " • +" + GameDB.Number(order.coins) + " xu", "coin", 2.8f);
            Dirty();
            RefreshAllUI();
            return true;
        }

        // ---------------------------------------------------------------- fields

        public void OnFieldClicked(int index)
        {
            if (Save == null) return;
            if (index < 0 || index >= MaxFields) return;

            if (index >= Save.fieldCount)
            {
                if (Panels != null) Panels.ShowExpand(index);
                return;
            }

            var field = Save.Field(index);
            if (field.IsEmpty)
            {
                var crop = GameDB.Crop(SelectedSeedId);
                if (crop != null && Save.level >= crop.unlockLevel)
                {
                    if (!Plant(index, crop.id) && Panels != null) Panels.ShowSeeds(index);
                }
                else if (Panels != null)
                {
                    Panels.ShowSeeds(index);
                }
                return;
            }

            if (field.IsReady)
            {
                Harvest(index);
                return;
            }

            var def = GameDB.Crop(field.cropId);
            float remain = (float)((new DateTime(field.readyTicks) - DateTime.UtcNow).TotalSeconds);
            string name = def != null ? def.name : "Cây trồng";
            Toast(name + " còn " + GameDB.ShortTime(Mathf.Max(0f, remain)) + " nữa mới chín.", "clock", 2f);
        }

        public bool Plant(int fieldIndex, string cropId)
        {
            if (Save == null) return false;
            if (fieldIndex < 0 || fieldIndex >= Save.fieldCount || fieldIndex >= MaxFields) return false;
            var field = Save.Field(fieldIndex);
            if (!field.IsEmpty) return false;

            var crop = GameDB.Crop(cropId);
            if (crop == null) return false;
            if (Save.level < crop.unlockLevel)
            {
                Toast("Loại cây này mở khóa ở cấp " + crop.unlockLevel + ".", "lock");
                Sound.Play("error");
                return false;
            }

            long now = DateTime.UtcNow.Ticks;
            field.cropId = crop.id;
            field.plantedTicks = now;
            field.readyTicks = now + (long)(crop.growSeconds * TimeSpan.TicksPerSecond);

            if (crop.id == "wheat") Save.statWheatPlanted++;
            SelectedSeedId = crop.id;
            Sound.Play("plant");

            if (World != null)
            {
                var pos = WorldView.FieldPosition(fieldIndex) + new Vector3(0f, 0.3f, 0f);
                World.Sparkle(pos, new Color(0.86f, 0.95f, 0.48f), 6);
                if (HudView != null) HudView.ShowFloat(pos, "+" + crop.name, new Color(0.94f, 1f, 0.74f));
            }

            CheckQuests();
            Dirty();
            RefreshAllUI();
            return true;
        }

        void Harvest(int index)
        {
            var field = Save.Field(index);
            if (field.IsEmpty) return;

            var crop = GameDB.Crop(field.cropId);
            if (crop == null)
            {
                field.cropId = "";
                field.plantedTicks = 0;
                field.readyTicks = 0;
                return;
            }

            int amount = 2;
            Save.AddItem(crop.id, amount);
            Save.statHarvests++;
            if (crop.id == "wheat") Save.statWheatHarvested++;

            field.cropId = "";
            field.plantedTicks = 0;
            field.readyTicks = 0;

            Sound.Play("harvest");
            if (World != null)
            {
                var pos = WorldView.FieldPosition(index) + new Vector3(0f, 0.35f, 0f);
                World.Sparkle(pos, crop.color, 9);
                if (HudView != null)
                {
                    HudView.ShowFloat(pos, "+" + amount + " " + crop.name, new Color(1f, 0.97f, 0.78f));
                    HudView.Burst(pos, crop.icon, 6);
                }
            }

            CheckQuests();
            AddXp(crop.xp);
            Dirty();
            RefreshAllUI();
        }

        public bool BuyField()
        {
            if (Save == null || Save.fieldCount >= MaxFields) return false;
            int cost = NextFieldCost;
            if (Save.coins < cost)
            {
                Toast("Bạn cần thêm " + GameDB.Number(cost - Save.coins) + " xu để mua ô đất.", "coin");
                Sound.Play("error");
                return false;
            }

            Save.coins -= cost;
            Save.fieldCount = Mathf.Min(MaxFields, Save.fieldCount + 1);
            Save.statFieldsBought++;
            Save.Field(Save.fieldCount - 1);

            Sound.Play("coin");
            Toast("Đã mở rộng! Bạn có " + Save.fieldCount + "/9 ô đất.", "leaf", 2.6f);
            CheckQuests();
            Dirty();
            RefreshAllUI();
            return true;
        }

        // ----------------------------------------------------------------- seeds

        public void SelectSeed(string cropId)
        {
            var crop = GameDB.Crop(cropId);
            if (crop == null) return;
            if (Save.level < crop.unlockLevel)
            {
                Toast("Hạt giống " + crop.name + " mở khóa ở cấp " + crop.unlockLevel + ".", "lock");
                Sound.Play("error");
                return;
            }
            SelectedSeedId = crop.id;
            if (HudView != null) HudView.RefreshSeeds();
            if (World != null) World.RefreshAllFields();
        }

        void EnsureSelectedSeed()
        {
            var crop = GameDB.Crop(SelectedSeedId);
            if (crop != null && Save.level >= crop.unlockLevel) return;
            SelectedSeedId = "wheat";
            for (int i = GameDB.Crops.Count - 1; i >= 0; i--)
            {
                if (GameDB.Crops[i].unlockLevel <= Save.level)
                {
                    SelectedSeedId = GameDB.Crops[i].id;
                    break;
                }
            }
        }

        // --------------------------------------------------------------- animals

        public void OnAnimalClicked(int index)
        {
            if (Save.animals == null || index < 0 || index >= Save.animals.Count) return;
            var a = Save.animals[index];
            if (a.hasProduct)
            {
                CollectAnimal(index);
                return;
            }
            if (a.IsProducing)
            {
                if (Panels != null) Panels.ShowAnimals(a.type);
                return;
            }
            FeedAnimal(index);
        }

        public bool FeedAnimal(int index)
        {
            return FeedAnimalInternal(index, true);
        }

        bool FeedAnimalInternal(int index, bool feedback)
        {
            if (Save.animals == null || index < 0 || index >= Save.animals.Count) return false;
            var a = Save.animals[index];
            if (a.hasProduct || a.IsProducing) return false;

            var def = GameDB.Animals[a.type];
            if (def == null) return false;
            if (Save.Count(def.feedItemId) < def.feedCount)
            {
                if (feedback)
                {
                    Toast("Cần " + def.feedCount + " " + GameDB.ItemName(def.feedItemId) + " để cho " + def.name.ToLower() + " ăn.", "error");
                    Sound.Play("error");
                }
                return false;
            }

            Save.TryRemove(def.feedItemId, def.feedCount);
            a.readyTicks = DateTime.UtcNow.Ticks + (long)(def.seconds * TimeSpan.TicksPerSecond);
            a.hasProduct = false;
            Save.statFeeds++;

            if (feedback)
            {
                Sound.Play("feed");
                if (World != null)
                    World.Sparkle(AnimalEffectPos(a.type), new Color(1f, 0.9f, 0.6f), 5);
                Toast(AnimalName(index) + " đang cho sản phẩm • " + GameDB.ShortTime(def.seconds) + ".", def.feedItemId, 2f);
                CheckQuests();
                Dirty();
                RefreshAllUI();
            }
            return true;
        }

        public int FeedAll(string type)
        {
            if (Save.animals == null) return 0;
            int fed = 0;
            for (int i = 0; i < Save.animals.Count; i++)
            {
                var a = Save.animals[i];
                if (a.type != type || a.hasProduct || a.IsProducing) continue;
                var def = GameDB.Animals[type];
                if (Save.Count(def.feedItemId) < def.feedCount) break;
                if (FeedAnimalInternal(i, false)) fed++;
            }

            if (fed > 0)
            {
                var def = GameDB.Animals[type];
                Sound.Play("feed");
                if (World != null)
                    World.Sparkle(AnimalEffectPos(type), new Color(1f, 0.9f, 0.6f), 8);
                Toast("Đã cho " + fed + " con ăn. Chờ thu hoạch nhé!", def.feedItemId, 2.4f);
                CheckQuests();
                Dirty();
                RefreshAllUI();
            }
            return fed;
        }

        public bool CollectAnimal(int index)
        {
            if (Save.animals == null || index < 0 || index >= Save.animals.Count) return false;
            var a = Save.animals[index];
            if (!a.hasProduct) return false;

            var def = GameDB.Animals[a.type];
            if (def == null) return false;

            Save.AddItem(def.productItemId, 1);
            a.hasProduct = false;
            a.readyTicks = 0;

            Sound.Play("collect");
            if (World != null)
            {
                var pos = AnimalEffectPos(a.type);
                World.Sparkle(pos, new Color(1f, 0.95f, 0.72f), 7);
                if (HudView != null)
                {
                    HudView.ShowFloat(pos, "+1 " + GameDB.ItemName(def.productItemId), new Color(1f, 0.98f, 0.82f));
                    HudView.Burst(pos, def.productItemId, 5);
                }
            }

            AddXp(def.xp);
            Dirty();
            RefreshAllUI();
            return true;
        }

        public int CollectAll(string type)
        {
            if (Save.animals == null) return 0;
            int got = 0;
            int xp = 0;
            var def = GameDB.Animals[type];
            if (def == null) return 0;
            for (int i = 0; i < Save.animals.Count; i++)
            {
                var a = Save.animals[i];
                if (a.type != type || !a.hasProduct) continue;
                Save.AddItem(def.productItemId, 1);
                a.hasProduct = false;
                a.readyTicks = 0;
                got++;
                xp += def.xp;
            }

            if (got > 0)
            {
                Sound.Play("collect");
                if (World != null)
                {
                    var pos = AnimalEffectPos(type);
                    World.Sparkle(pos, new Color(1f, 0.95f, 0.72f), 10);
                    if (HudView != null) HudView.ShowFloat(pos, "+" + got + " " + GameDB.ItemName(def.productItemId), new Color(1f, 0.98f, 0.82f));
                }
                Toast("Đã thu hoạch " + got + " " + GameDB.ItemName(def.productItemId) + ".", def.productItemId, 2.2f);
                AddXp(xp);
                Dirty();
                RefreshAllUI();
            }
            return got;
        }

        public bool SpeedUpAnimal(int index)
        {
            if (Save.animals == null || index < 0 || index >= Save.animals.Count) return false;
            var a = Save.animals[index];
            if (!a.IsProducing) return false;

            double remain = (new DateTime(a.readyTicks) - DateTime.UtcNow).TotalSeconds;
            int gems = GemsFor((float)Mathf.Max(0f, (float)remain));
            if (Save.gems < gems)
            {
                Toast("Bạn cần " + gems + " đá quý để tăng tốc.", "gem");
                Sound.Play("error");
                return false;
            }

            Save.gems -= gems;
            a.hasProduct = true;
            a.readyTicks = 0;
            Sound.Play("gem");
            if (World != null) World.Sparkle(AnimalEffectPos(a.type), new Color(0.55f, 0.86f, 1f), 8);
            Toast("Đã tăng tốc! " + AnimalName(index) + " sẵn sàng thu hoạch.", "gem", 2.2f);
            Dirty();
            RefreshAllUI();
            return true;
        }

        public int AnimalCount(string type)
        {
            return Save != null ? Save.CountAnimals(type) : 0;
        }

        public int AnimalMax(string type)
        {
            return type == "cow" ? MaxCows : MaxChickens;
        }

        public int AnimalCost(string type)
        {
            int count = AnimalCount(type);
            if (type == "cow") return 280 + Mathf.Max(0, count - 1) * 180;
            return 150 + Mathf.Max(0, count - 3) * 120;
        }

        public bool BuyAnimal(string type)
        {
            if (Save == null || (type != "chicken" && type != "cow")) return false;
            int count = AnimalCount(type);
            int max = AnimalMax(type);
            if (count >= max)
            {
                Toast("Chuồng đã đông đủ rồi.", "info");
                return false;
            }
            if (type == "cow" && Save.level < 2)
            {
                Toast("Chuồng Bò mở khóa ở cấp 2.", "lock");
                Sound.Play("error");
                return false;
            }

            int cost = AnimalCost(type);
            if (Save.coins < cost)
            {
                Toast("Bạn cần thêm " + GameDB.Number(cost - Save.coins) + " xu.", "coin");
                Sound.Play("error");
                return false;
            }

            Save.coins -= cost;
            Save.animals.Add(new AnimalState { type = type });
            Sound.Play("coin");
            Toast(type == "cow" ? "Chào mừng một chú bò mới!" : "Một chú gà mới đã về chuồng!", type, 2.4f);
            Dirty();
            if (World != null) World.RebuildAnimals();
            RefreshAllUI();
            return true;
        }

        string AnimalName(int index)
        {
            if (Save.animals == null || index < 0 || index >= Save.animals.Count) return "Vật nuôi";
            var a = Save.animals[index];
            var def = GameDB.Animals[a.type];
            if (def == null) return "Vật nuôi";
            int ordinal = 0;
            for (int i = 0; i < index; i++) if (Save.animals[i].type == a.type) ordinal++;
            if (def.animalNames != null && def.animalNames.Length > 0)
                return def.animalNames[ordinal % def.animalNames.Length];
            return def.name;
        }

        Vector3 AnimalEffectPos(string type)
        {
            if (type == "cow") return new Vector3(4.15f, 1.55f, 0f);
            return new Vector3(-3.25f, 1.45f, 0f);
        }

        // ------------------------------------------------------------- crafting

        public bool CanCraft(RecipeDef recipe)
        {
            if (recipe == null || Save == null) return false;
            if (Save.level < recipe.unlockLevel) return false;
            if (Save.ProductionFor(recipe.buildingId) != null) return false;
            for (int i = 0; i < recipe.ingredients.Length; i++)
            {
                var ing = recipe.ingredients[i];
                if (Save.Count(ing.itemId) < ing.count) return false;
            }
            return true;
        }

        public bool StartCraft(string buildingId, string recipeId)
        {
            var recipe = GameDB.Recipe(recipeId);
            var building = GameDB.Building(buildingId);
            if (recipe == null || building == null || recipe.buildingId != buildingId) return false;
            if (Save.level < building.unlockLevel || Save.level < recipe.unlockLevel)
            {
                Toast("Công thức này chưa được mở khóa.", "lock");
                Sound.Play("error");
                return false;
            }
            if (Save.ProductionFor(buildingId) != null)
            {
                Toast("Công trình này đang bận.", "clock");
                Sound.Play("error");
                return false;
            }
            if (!CanCraft(recipe))
            {
                Toast("Chưa đủ nguyên liệu để chế biến " + recipe.name + ".", "error");
                Sound.Play("error");
                return false;
            }

            for (int i = 0; i < recipe.ingredients.Length; i++)
                Save.TryRemove(recipe.ingredients[i].itemId, recipe.ingredients[i].count);

            long now = DateTime.UtcNow.Ticks;
            Save.productions.Add(new ProductionState
            {
                buildingId = buildingId,
                recipeId = recipe.id,
                startedTicks = now,
                readyTicks = now + (long)(recipe.seconds * TimeSpan.TicksPerSecond),
                collected = false
            });

            Sound.Play("craft");
            Toast(recipe.name + " đang được chế biến • " + GameDB.ShortTime(recipe.seconds) + ".", building.icon, 2.4f);
            Dirty();
            RefreshAllUI();
            return true;
        }

        public bool CollectProduction(string buildingId)
        {
            var prod = Save.ProductionFor(buildingId);
            if (prod == null || !prod.IsReady) return false;
            var recipe = GameDB.Recipe(prod.recipeId);
            if (recipe == null)
            {
                Save.productions.Remove(prod);
                return false;
            }

            Save.productions.Remove(prod);
            Save.AddItem(recipe.outputItemId, recipe.outputCount);
            Save.statCrafts++;

            Sound.Play("collect");
            if (World != null)
                World.Sparkle(BuildingEffectPos(buildingId), new Color(1f, 0.93f, 0.62f), 9);

            Toast("Đã nhận " + recipe.outputCount + " " + GameDB.ItemName(recipe.outputItemId) + ".", recipe.outputItemId, 2.2f);
            CheckQuests();
            AddXp(recipe.xp);
            Dirty();
            RefreshAllUI();
            return true;
        }

        public bool SpeedUpProduction(string buildingId)
        {
            var prod = Save.ProductionFor(buildingId);
            if (prod == null || prod.IsReady) return false;
            double remain = (new DateTime(prod.readyTicks) - DateTime.UtcNow).TotalSeconds;
            int gems = GemsFor((float)Mathf.Max(0f, (float)remain));
            if (Save.gems < gems)
            {
                Toast("Bạn cần " + gems + " đá quý để tăng tốc.", "gem");
                Sound.Play("error");
                return false;
            }

            Save.gems -= gems;
            prod.readyTicks = DateTime.UtcNow.Ticks;
            Sound.Play("gem");
            if (World != null) World.Sparkle(BuildingEffectPos(buildingId), new Color(0.55f, 0.86f, 1f), 8);
            Toast("Đã tăng tốc! Mẻ chế biến hoàn thành.", "gem", 2.2f);
            Dirty();
            RefreshAllUI();
            return true;
        }

        public int GemsFor(float seconds)
        {
            if (seconds <= 0f) return 1;
            return Mathf.Clamp(Mathf.CeilToInt(seconds / 45f), 1, 20);
        }

        Vector3 BuildingEffectPos(string buildingId)
        {
            switch (buildingId)
            {
                case "windmill": return new Vector3(-6f, 5.6f, 0f);
                case "bakery": return new Vector3(0.45f, 5.5f, 0f);
                case "dairy": return new Vector3(-3.55f, 3.55f, 0f);
                default: return new Vector3(0f, 4.4f, 0f);
            }
        }

        // --------------------------------------------------------------- selling

        public bool Sell(string itemId, int amount)
        {
            if (Save == null || string.IsNullOrEmpty(itemId) || amount <= 0) return false;
            int have = Save.Count(itemId);
            if (have <= 0) return false;
            amount = Mathf.Min(amount, have);
            if (!Save.TryRemove(itemId, amount)) return false;

            int gain = GameDB.SellPrice(itemId) * amount;
            EarnCoins(gain);
            Save.statGoodsSold += amount;
            Sound.Play("coin");
            if (Panels != null)
                Panels.ShowToast("Bán " + amount + " " + GameDB.ItemName(itemId) + " • +" + GameDB.Number(gain) + " xu", "coin", 1.4f);
            Dirty();
            if (HudView != null) HudView.RefreshCurrency();
            return true;
        }

        void EarnCoins(int amount)
        {
            if (amount <= 0) return;
            Save.coins += amount;
            Save.statCoinsEarned += amount;
        }

        // ----------------------------------------------------------------- xp

        public void AddXp(int amount)
        {
            if (Save == null || amount <= 0) return;
            Save.xp += amount;
            bool leveled = false;

            while (Save.xp >= GameDB.XpToNext(Save.level))
            {
                int need = GameDB.XpToNext(Save.level);
                Save.xp -= need;
                Save.level++;
                Save.gems += 3;
                leveled = true;

                int newLevel = Save.level;
                var unlocks = LevelUnlocks(newLevel);
                if (Panels != null)
                    Panels.Enqueue(delegate { if (Panels != null) Panels.ShowLevelUp(newLevel, unlocks); });
            }

            if (leveled)
            {
                Sound.Play("level");
                EnsureSelectedSeed();
                Dirty();
                RefreshAllUI();
            }
            else if (HudView != null)
            {
                HudView.RefreshLevel();
            }
        }

        public List<string> LevelUnlocks(int level)
        {
            var list = new List<string>();
            for (int i = 0; i < GameDB.Crops.Count; i++)
                if (GameDB.Crops[i].unlockLevel == level) list.Add("Hạt giống " + GameDB.Crops[i].name);
            foreach (var pair in GameDB.Buildings)
                if (pair.Value.unlockLevel == level) list.Add(pair.Value.name);
            for (int i = 0; i < GameDB.Recipes.Count; i++)
                if (GameDB.Recipes[i].unlockLevel == level) list.Add("Công thức " + GameDB.Recipes[i].name);
            return list;
        }

        // --------------------------------------------------------------- quests

        public void ShowQuestGuide()
        {
            if (Save == null) return;
            int step = Save.questStep;
            if (step < 0 || step >= GameDB.Quests.Count)
            {
                Toast("Bạn đã hoàn thành mọi nhiệm vụ! Hãy tiếp tục giao hàng nhé.", "trophy", 3f);
                return;
            }
            var q = GameDB.Quests[step];
            SetGuideFromQuest();
            Toast("Đi tới " + q.guideLabel.ToLower() + " nhé!", "sparkle", 2.6f);
        }

        void SetGuideFromQuest()
        {
            if (World == null) return;
            World.SetGuide(GuideName);
        }

        void CheckQuests()
        {
            if (!readyForPlay || Save == null) return;
            if (Save.questStep < 0 || Save.questStep >= GameDB.Quests.Count)
            {
                if (World != null) World.SetGuide("");
                return;
            }

            var q = GameDB.Quests[Save.questStep];
            if (Save.QuestMetric(q.metric) < q.target) return;

            int number = Save.questStep + 1;
            Save.questStep++;
            EarnCoins(q.coinReward);

            if (Panels != null)
                Panels.Enqueue(delegate { if (Panels != null) Panels.ShowQuestReward(q, number); });

            Sound.Play("order");
            AddXp(q.xpReward);
            Dirty();
            RefreshAllUI();
        }

        // ---------------------------------------------------------------- panels

        public void OpenShop() { if (Panels != null) Panels.ShowShop(); }
        public void OpenInventory() { if (Panels != null) Panels.ShowInventory(); }
        public void OpenOrders() { if (Panels != null) Panels.ShowOrders(); }
        public void OpenQuests() { if (Panels != null) Panels.ShowQuests(); }
        public void OpenSettings() { if (Panels != null) Panels.ShowSettings(); }
        public void OpenHelp() { if (Panels != null) Panels.ShowHelp(); }

        public void OnBuildingClicked(string id)
        {
            if (Save == null || string.IsNullOrEmpty(id)) return;
            switch (id)
            {
                case "house": if (Panels != null) Panels.ShowProfile(); break;
                case "barn":
                case "silo": if (Panels != null) Panels.ShowInventory(); break;
                case "coop": if (Panels != null) Panels.ShowAnimals("chicken"); break;
                case "cowpen": if (Panels != null) Panels.ShowAnimals("cow"); break;
                case "windmill":
                case "bakery":
                case "dairy": if (Panels != null) Panels.ShowProduction(id); break;
                case "stall": if (Panels != null) Panels.ShowShop(); break;
                case "truck":
                case "board": if (Panels != null) Panels.ShowOrders(); break;
                default:
                    var b = GameDB.Building(id);
                    if (b != null) Toast(b.name + " • " + b.desc, b.icon, 3f);
                    break;
            }
        }

        public void StartNewSession()
        {
            if (Save == null) return;
            Save.welcomeShown = true;
            readyForPlay = true;
            Sound.StartAmbient();
            SaveNow();
            EnsureSelectedSeed();
            CheckQuests();
            RefreshAllUI();
            SetGuideFromQuest();
            Toast("Chọn hạt giống bên dưới rồi chạm vào ô đất trống nhé!", "wheat", 3.6f);
        }

        public void ResetGame()
        {
            bool muted = Sound.Muted;
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Không xóa được bản lưu: " + e.Message);
            }

            Save = SaveData.CreateNew();
            Save.muted = muted;
            SelectedSeedId = "wheat";
            nextOrderId = 1;
            EnsureOrders();
            readyForPlay = false;
            dirty = false;

            if (Panels != null) Panels.Close();
            if (World != null) World.RebuildAnimals();
            RefreshAllUI();
            SaveNow();

            StartCoroutine(ResetIntro());
        }

        IEnumerator ResetIntro()
        {
            yield return null;
            if (Panels != null) Panels.ShowWelcome();
        }

        public void ToggleSound()
        {
            bool muted = !Sound.Muted;
            Sound.SetMuted(muted);
            if (Save != null)
            {
                Save.muted = muted;
                Dirty();
            }
            if (HudView != null) HudView.RefreshSound();
            if (!muted) Sound.Play("open");
        }

        // --------------------------------------------------------------- helpers

        public void Toast(string message, string icon = "info", float seconds = 2.4f)
        {
            if (Panels != null) Panels.ShowToast(message, icon, seconds);
            else if (HudView != null) HudView.ShowToast(message, icon, seconds);
        }

        public void RefreshAllUI()
        {
            if (Save == null) return;
            EnsureSelectedSeed();
            if (HudView != null) HudView.RefreshAll();
            if (World != null)
            {
                World.RefreshAllFields();
                World.RefreshAllAnimals();
                World.RefreshBuildings();
                World.SetGuide(GuideName);
            }
        }
    }

    /// <summary>Creates the whole game at runtime so the scene can stay empty.</summary>
    public static class FarmBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (UnityEngine.Object.FindAnyObjectByType<FarmGame>() != null) return;
            var go = new GameObject("Nông Trại Nắng Mai");
            go.AddComponent<FarmGame>();
        }
    }
}

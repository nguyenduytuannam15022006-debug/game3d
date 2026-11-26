using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SunnyFarm
{
    /// <summary>
    /// Builds and animates the little island farm. Every sprite is painted at runtime,
    /// so the project ships without any external art assets.
    /// </summary>
    public class WorldView : MonoBehaviour
    {
        public FarmGame Game;
        public Camera Cam;

        Transform worldRoot;
        SpriteRenderer sea;
        readonly List<FieldView> fields = new List<FieldView>();
        readonly List<AnimalActor> animals = new List<AnimalActor>();
        readonly Dictionary<string, BuildingView> buildings = new Dictionary<string, BuildingView>();
        readonly List<ButterflyActor> butterflies = new List<ButterflyActor>();

        WorldHotspot hovered;
        Vector3 lastPointer;
        bool pointerValid;
        float nextHoverCheck;

        Transform guideRoot;
        SpriteRenderer guideArrow;
        SpriteRenderer guideGlow;
        bool guideVisible;
        string guideName = "";
        Vector3 guideAnchor;
        float guideHeight = 1.8f;

        // Layout is shared by art placement and by the guide arrow.
        static readonly Vector3 FieldOrigin = new Vector3(-1.05f, 4.02f, 0f);
        const float FieldStepX = 1.15f;
        const float FieldStepY = 0.72f;
        public static readonly Vector3 TruckPos = new Vector3(1.15f, 0.72f, 0f);
        public static readonly Vector3 CoopPos = new Vector3(-4.95f, 1.82f, 0f);
        public static readonly Vector3 WindmillPos = new Vector3(-6.0f, 3.75f, 0f);

        public static Vector3 FieldPosition(int index)
        {
            int col = index % 3;
            int row = index / 3;
            return FieldOrigin + new Vector3(col * FieldStepX, -row * FieldStepY, 0f);
        }

        public static WorldView Create(FarmGame game, Camera cam, Transform parent)
        {
            var go = new GameObject("World");
            go.transform.SetParent(parent, false);
            var w = go.AddComponent<WorldView>();
            w.Game = game;
            w.Cam = cam;
            w.Build();
            return w;
        }

        void Build()
        {
            worldRoot = transform;

            var seaGo = new GameObject("Sea");
            seaGo.transform.SetParent(worldRoot, false);
            sea = seaGo.AddComponent<SpriteRenderer>();
            sea.sprite = SeaSprite();
            sea.color = Color.white;
            sea.sortingOrder = -500;
            seaGo.transform.position = new Vector3(0f, 4.1f, 0f);
            seaGo.transform.localScale = Vector3.one * 2.6f;

            var islandGo = new GameObject("Island");
            islandGo.transform.SetParent(worldRoot, false);
            var island = islandGo.AddComponent<SpriteRenderer>();
            island.sprite = WorldArt.BaseIsland();
            island.sortingOrder = -200;
            islandGo.transform.position = new Vector3(0f, 3.95f, 0f);

            BuildScenery();
            BuildBuildings();
            BuildFields();
            BuildAnimals();
            BuildAmbient();
            BuildGuide();
        }

        // ---------------------------------------------------------------- scenery

        void BuildScenery()
        {
            // Trees and flowers framing the island.
            Prop("Tree L", WorldArt.Tree(0), new Vector3(-7.05f, 5.45f), 0.95f);
            Prop("Tree R", WorldArt.Tree(1), new Vector3(6.95f, 6.15f), 0.92f);
            Prop("Tree R2", WorldArt.Tree(2), new Vector3(7.0f, 2.75f), 0.82f);

            Prop("Bush A", WorldArt.Bush(false), new Vector3(-1.55f, 6.05f), 0.75f);
            Prop("Bush B", WorldArt.Bush(true), new Vector3(2.2f, 6.15f), 0.72f);
            Prop("Bush C", WorldArt.Bush(false), new Vector3(-7.05f, 3.0f), 0.68f);
            Prop("Bush D", WorldArt.Bush(true), new Vector3(6.6f, 4.35f), 0.62f);

            Prop("Flowers A", WorldArt.FlowerBed(), new Vector3(-3.4f, 4.36f), 0.72f);
            Prop("Flowers B", WorldArt.FlowerBed(), new Vector3(5.0f, 0.6f), 0.62f);
            Prop("Flowers C", WorldArt.FlowerBed(), new Vector3(-6.55f, 2.35f), 0.58f);

            Prop("Well", WorldArt.Well(), new Vector3(-1.42f, 5.55f), 0.72f);
            Prop("Scarecrow", WorldArt.Scarecrow(), new Vector3(-1.92f, 4.22f), 0.68f);
            Prop("Lamp", WorldArt.Lamp(), new Vector3(2.05f, 4.42f), 0.72f);
            Prop("Hay", WorldArt.HayBale(), new Vector3(-5.6f, 0.98f), 0.78f);
            Prop("Barrel", WorldArt.Barrel(), new Vector3(2.72f, 2.45f), 0.7f);
            Prop("Crate", WorldArt.Crate(), new Vector3(2.22f, 2.16f), 0.62f);
            Prop("Beehive", WorldArt.Beehive(), new Vector3(6.35f, 3.75f), 0.58f);
            Prop("Rock", WorldArt.Rock(), new Vector3(6.95f, 0.82f), 0.58f);
            Prop("Pond", WorldArt.Pond(), new Vector3(-6.95f, 1.02f), 0.76f);

            Pen("ChickenYard", WorldArt.ChickenYard(), new Vector3(-3.25f, 1.2f), 1.0f, "coop", new Vector2(2.25f, 1.05f));
            Pen("CowPen", WorldArt.PenGround(), new Vector3(4.35f, 1.18f), 1.0f, "cowpen", new Vector2(3.0f, 1.45f));

            // A couple of sheep grazing on the back hill of the island.
            Prop("Sheep A", WorldArt.Sheep(0), new Vector3(-6.42f, 6.55f), 0.48f);
            Prop("Sheep B", WorldArt.Sheep(1), new Vector3(-5.94f, 6.35f), 0.42f);
        }

        void Prop(string name, Sprite sprite, Vector3 pos, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(worldRoot, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = OrderForY(pos.y);
        }

        // --------------------------------------------------------------- buildings

        void BuildBuildings()
        {
            AddBuilding("house", WorldArt.House, new Vector3(-3.35f, 4.72f), 0.82f);
            AddBuilding("bakery", WorldArt.Bakery, new Vector3(0.45f, 4.72f), 0.80f);
            AddBuilding("barn", WorldArt.Barn, new Vector3(3.45f, 4.75f), 0.82f);
            AddBuilding("silo", WorldArt.Silo, new Vector3(5.65f, 4.55f), 0.86f);
            AddBuilding("stall", WorldArt.Stall, new Vector3(4.62f, 2.68f), 0.80f);
            AddBuilding("dairy", WorldArt.Dairy, new Vector3(-3.55f, 2.72f), 0.79f);
            AddBuilding("coop", WorldArt.Coop, new Vector3(-4.95f, 1.82f), 0.86f);
            AddBuilding("truck", WorldArt.Truck, new Vector3(1.15f, 0.72f), 0.92f);
            AddBuilding("board", WorldArt.Board, new Vector3(6.55f, 1.55f), 0.70f);

            // The windmill is two animated pieces.
            var tower = AddBuilding("windmill", WorldArt.WindmillTower, new Vector3(-6.0f, 3.75f), 0.88f);
            var bladesGo = new GameObject("WindmillBlades");
            bladesGo.transform.SetParent(tower.Root, false);
            bladesGo.transform.localPosition = new Vector3(0f, 2.59f, 0f);
            var blades = bladesGo.AddComponent<SpriteRenderer>();
            blades.sprite = WorldArt.WindmillBlades();
            blades.sortingOrder = tower.Main.sortingOrder + 1;
            tower.All.Add(blades);
            bladesGo.transform.localScale = Vector3.one * 0.84f;
            bladesGo.AddComponent<RotateSlow>().speed = 9f;
        }

        void Pen(string name, Sprite sprite, Vector3 pos, float scale, string buildingId, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(worldRoot, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = OrderForY(pos.y) - 3;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
            col.offset = new Vector2(0f, 0.12f);
            AddHotspot(go, () => Game.OnBuildingClicked(buildingId), OrderForY(pos.y) - 3, 1.01f);
        }

        BuildingView AddBuilding(string id, Func<Sprite> sprite, Vector3 pos, float scale)
        {
            var go = new GameObject("Building_" + id);
            go.transform.SetParent(worldRoot, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite();
            sr.sortingOrder = OrderForY(pos.y);
            var view = new BuildingView
            {
                Id = id,
                Root = go.transform,
                Main = sr,
                Height = sr.sprite.bounds.size.y * scale,
                Top = pos + new Vector3(0f, sr.sprite.bounds.size.y * scale + 0.16f, 0f)
            };
            view.All.Add(sr);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(sr.sprite.bounds.size.x * 0.72f, sr.sprite.bounds.size.y * 0.72f);
            col.offset = new Vector2(0f, sr.sprite.bounds.size.y * 0.5f * 0.72f);
            AddHotspot(go, () => Game.OnBuildingClicked(id), OrderForY(pos.y) + 10);

            // Status bubble above the building.
            view.Bubble = MakeBubble(view.Root, new Vector3(0f, view.Height / scale + 0.18f / scale, 0f), 0.52f);
            view.Bubble.gameObject.SetActive(false);

            buildings[id] = view;
            return view;
        }

        // ------------------------------------------------------------------ fields

        void BuildFields()
        {
            for (int i = 0; i < 9; i++)
            {
                var go = new GameObject("Field_" + i);
                go.transform.SetParent(worldRoot, false);
                go.transform.position = FieldPosition(i);
                var order = OrderForY(go.transform.position.y);

                var glow = AddSprite(go.transform, "glow", GlowSprite, new Vector3(0f, 0.02f), order - 4);
                glow.color = new Color(1f, 0.86f, 0.32f, 0.0f);
                glow.transform.localScale = new Vector3(1.35f, 0.95f, 1f);

                var ground = AddSprite(go.transform, "ground", WorldArt.Field(), Vector3.zero, order - 2);
                var crop = AddSprite(go.transform, "crop", WorldArt.CropSprite("wheat", 0), new Vector3(0f, 0.10f), order);
                crop.enabled = false;

                var lockIcon = AddSprite(go.transform, "lock", Art.Icon("lock"), new Vector3(0f, 0.48f), order + 30);
                lockIcon.transform.localScale = Vector3.one * 0.26f;
                lockIcon.enabled = false;

                var ready = AddSprite(go.transform, "ready", Art.Icon("sparkle"), new Vector3(0.28f, 0.48f), order + 30);
                ready.transform.localScale = Vector3.one * 0.28f;
                ready.enabled = false;
                ready.gameObject.AddComponent<Bobber>().amplitude = 0.045f;
                ready.gameObject.AddComponent<PulseAlpha>().Speed = 2.4f;

                var col = go.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.02f, 0.66f);
                col.offset = new Vector2(0f, 0.02f);
                var index = i;
                AddHotspot(go, () => Game.OnFieldClicked(index), order + 40);

                fields.Add(new FieldView
                {
                    Index = i,
                    Root = go.transform,
                    Ground = ground,
                    Crop = crop,
                    Lock = lockIcon,
                    Ready = ready,
                    Glow = glow,
                    GroundOrder = order - 2,
                    CropOrder = order
                });
            }
        }

        // ----------------------------------------------------------------- animals

        void BuildAnimals()
        {
            for (int i = 0; i < animals.Count; i++) Destroy(animals[i].Root.gameObject);
            animals.Clear();

            var save = Game.Save;
            int chickenIndex = 0, cowIndex = 0;
            for (int i = 0; i < save.animals.Count; i++)
            {
                var st = save.animals[i];
                Vector3 home;
                float scale;
                Sprite sprite;
                float rangeX, rangeY;
                if (st.type == "cow")
                {
                    Vector3[] spots = {
                        new Vector3(4.1f, 1.12f, 0f), new Vector3(3.3f, 1.42f, 0f), new Vector3(5.0f, 1.4f, 0f)
                    };
                    home = spots[Mathf.Min(cowIndex, spots.Length - 1)];
                    scale = 0.9f;
                    sprite = WorldArt.Cow(cowIndex % 2);
                    rangeX = 0.42f; rangeY = 0.25f;
                    cowIndex++;
                }
                else
                {
                    Vector3[] spots = {
                        new Vector3(-3.85f, 1.08f, 0f), new Vector3(-3.15f, 1.35f, 0f), new Vector3(-2.38f, 1.12f, 0f),
                        new Vector3(-3.6f, 1.58f, 0f), new Vector3(-2.75f, 0.92f, 0f), new Vector3(-4.15f, 1.4f, 0f)
                    };
                    home = spots[Mathf.Min(chickenIndex, spots.Length - 1)];
                    scale = 0.8f;
                    sprite = WorldArt.Chicken(chickenIndex % 3);
                    rangeX = 0.34f; rangeY = 0.18f;
                    chickenIndex++;
                }

                var go = new GameObject("Animal_" + i + "_" + st.type);
                go.transform.SetParent(worldRoot, false);
                go.transform.position = home;
                go.transform.localScale = Vector3.one * scale;

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = OrderForY(home.y) + 5;

                var col = go.AddComponent<BoxCollider2D>();
                var bounds = sprite.bounds;
                col.size = new Vector2(bounds.size.x * 0.56f, bounds.size.y * 0.62f);
                col.offset = new Vector2(0f, bounds.size.y * 0.32f);
                var index = i;
                AddHotspot(go, () => Game.OnAnimalClicked(index), OrderForY(home.y) + 60, 1.05f);

                var actor = new AnimalActor
                {
                    Index = i,
                    Root = go.transform,
                    Sr = sr,
                    Home = home,
                    RangeX = rangeX,
                    RangeY = rangeY,
                    Phase = i * 1.73f,
                    BaseOrder = sr.sortingOrder,
                    BaseScale = scale
                };
                actor.Bubble = MakeBubble(go.transform, new Vector3(0f, 1.02f / scale, 0f), 0.44f / scale);
                actor.Bubble.gameObject.SetActive(false);
                actor.Target = home;
                actor.NextWander = Time.time + 1.5f + i * 0.8f;
                animals.Add(actor);
            }
        }

        // ----------------------------------------------------------------- ambient

        void BuildAmbient()
        {
            AddButterfly(new Vector3(-3.2f, 4.7f), 0, 0.8f);
            AddButterfly(new Vector3(4.6f, 2.2f), 1, 0.65f);
            AddButterfly(new Vector3(-6.2f, 2.1f), 2, 0.55f);
        }

        void AddButterfly(Vector3 anchor, int variant, float radius)
        {
            var go = new GameObject("Butterfly");
            go.transform.SetParent(worldRoot, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = WorldArt.Butterfly(variant);
            sr.sortingOrder = 7500;
            go.transform.localScale = Vector3.one * 0.55f;
            butterflies.Add(new ButterflyActor { Root = go.transform, Anchor = anchor, Radius = radius, Phase = variant * 2.1f });
        }

        // ------------------------------------------------------------------- guide

        void BuildGuide()
        {
            var root = new GameObject("Guide");
            root.transform.SetParent(worldRoot, false);
            guideRoot = root.transform;

            var glow = AddSprite(root.transform, "glow", GlowSprite, Vector3.zero, 7000);
            glow.color = new Color(1f, 0.8f, 0.24f, 0.5f);
            glow.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            guideGlow = glow;

            var arrow = AddSprite(root.transform, "arrow", Art.BigArrow, new Vector3(0f, 0.08f), 7100);
            arrow.transform.localScale = Vector3.one * 0.78f;
            arrow.gameObject.AddComponent<Bobber>().amplitude = 0.09f;
            arrow.gameObject.AddComponent<PulseAlpha>().Speed = 3.2f;
            guideArrow = arrow;
            root.SetActive(false);
        }

        public void SetGuide(string guide)
        {
            guideName = guide ?? "";
            if (string.IsNullOrEmpty(guideName) || guideName == "none")
            {
                guideVisible = false;
                if (guideRoot != null) guideRoot.gameObject.SetActive(false);
                return;
            }
            Vector3 p;
            float h;
            switch (guideName)
            {
                case "truck":
                    p = TruckPos; h = 2.1f; break;
                case "coop":
                    p = CoopPos; h = 2.1f; break;
                case "windmill":
                    p = WindmillPos; h = 3.25f; break;
                case "expansion":
                    p = FieldPosition(Mathf.Clamp(Game.Save.fieldCount, 0, 8)); h = 0.9f; break;
                case "field":
                default:
                    p = BestFieldGuide(out h); break;
            }
            guideVisible = true;
            guideAnchor = p;
            guideHeight = h;
            if (guideRoot != null) guideRoot.gameObject.SetActive(true);
        }

        Vector3 BestFieldGuide(out float height)
        {
            height = 0.95f;
            var save = Game.Save;
            // Prefer a field that is ready, then an empty one.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < save.fieldCount && i < 9; i++)
                {
                    var f = save.Field(i);
                    bool match = pass == 0 ? (!f.IsEmpty && f.IsReady) : f.IsEmpty;
                    if (match) return FieldPosition(i);
                }
            }
            return FieldPosition(0);
        }

        public void HideGuide()
        {
            guideVisible = false;
            if (guideRoot != null) guideRoot.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ update

        void Update()
        {
            HandlePointer();

            float t = Time.time;
            for (int i = 0; i < butterflies.Count; i++)
            {
                var b = butterflies[i];
                float a = t * 0.38f + b.Phase;
                var p = b.Anchor + new Vector3(Mathf.Cos(a) * b.Radius, Mathf.Sin(a * 1.7f) * b.Radius * 0.45f + Mathf.Sin(a * 0.9f) * 0.12f, 0f);
                b.Root.position = p;
                var sr = b.Root.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.flipX = Mathf.Cos(a) < 0f;
                    sr.sortingOrder = 7500;
                }
            }

            float scale = Mathf.Max(4.9f, 8.95f / Mathf.Max(0.2f, Cam.aspect));
            if (Mathf.Abs(Cam.orthographicSize - scale) > 0.01f) Cam.orthographicSize = scale;

            if (guideVisible && guideRoot != null)
            {
                guideRoot.position = guideAnchor + new Vector3(0f, guideHeight + 0.18f + Mathf.Sin(t * 2f) * 0.06f, 0f);
                guideGlow.transform.position = guideAnchor + new Vector3(0f, 0.12f, 0f);
                float pulse = 0.82f + Mathf.Sin(t * 3f) * 0.12f;
                guideGlow.transform.localScale = new Vector3(pulse, pulse * 0.7f, 1f);
            }

            for (int i = 0; i < animals.Count; i++) animals[i].Tick(this);
            for (int i = 0; i < fields.Count; i++) fields[i].Tick(t);

            if (guideRoot != null && guideRoot.gameObject.activeSelf)
            {
                var sr = guideArrow;
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = 0.88f + Mathf.Sin(t * 3.2f) * 0.12f;
                    sr.color = c;
                }
            }
        }

        void HandlePointer()
        {
            bool blocked = Game == null || Game.InputBlocked;
            if (blocked)
            {
                SetHover(null);
                return;
            }

            if (Time.unscaledTime < nextHoverCheck)
            {
                // Still react to clicks promptly; hover checks can be a little cheaper.
            }
            else
            {
                nextHoverCheck = Time.unscaledTime + 0.04f;
                Vector2 screen = Input.mousePosition;
                if (screen != (Vector2)lastPointer || !pointerValid)
                {
                    lastPointer = screen;
                    pointerValid = true;
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    {
                        SetHover(null);
                    }
                    else
                    {
                        Vector3 wp = Cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
                        SetHover(FindHotspot(wp));
                    }
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                Vector3 wp = Cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
                var hit = FindHotspot(wp);
                if (hit != null && hit.Click != null)
                {
                    Sound.Play("click");
                    hit.Click.Invoke();
                }
            }
        }

        WorldHotspot FindHotspot(Vector3 world)
        {
            var hits = Physics2D.OverlapPointAll(world);
            WorldHotspot best = null;
            int bestOrder = int.MinValue;
            for (int i = 0; i < hits.Length; i++)
            {
                var hs = hits[i].GetComponentInParent<WorldHotspot>();
                if (hs == null || !hs.enabled) continue;
                if (hs.Order > bestOrder)
                {
                    bestOrder = hs.Order;
                    best = hs;
                }
            }
            return best;
        }

        void SetHover(WorldHotspot target)
        {
            if (hovered == target) return;
            if (hovered != null) hovered.SetHover(false);
            hovered = target;
            if (hovered != null) hovered.SetHover(true);
        }

        // ------------------------------------------------------------------ public

        public void RefreshAllFields()
        {
            for (int i = 0; i < fields.Count; i++) fields[i].Refresh(Game.Save, Game.SelectedSeedId, Game.GuideName);
        }

        public void RefreshAllAnimals()
        {
            for (int i = 0; i < animals.Count; i++) animals[i].Refresh(Game.Save);
        }

        public void RebuildAnimals()
        {
            BuildAnimals();
            RefreshAllAnimals();
        }

        public void RefreshBuildings()
        {
            var save = Game.Save;
            foreach (var pair in buildings)
            {
                var b = pair.Value;
                bool locked = GameDB.Building(b.Id) != null && save.level < GameDB.Building(b.Id).unlockLevel;
                // The cow pen is represented by the cows themselves; keep it usable.
                if (b.Id == "cowpen") locked = false;
                for (int i = 0; i < b.All.Count; i++)
                {
                    if (b.All[i] == null) continue;
                    b.All[i].color = locked ? new Color(0.63f, 0.62f, 0.58f, 1f) : Color.white;
                }
                b.Locked = locked;
                b.SetBubble(locked ? "lock" : null);
            }
            RefreshStatusBubbles();
        }

        public void RefreshStatusBubbles()
        {
            var save = Game.Save;

            // Production buildings show a clock, a sparkle or nothing.
            string[] shops = { "windmill", "bakery", "dairy" };
            for (int i = 0; i < shops.Length; i++)
            {
                var b = buildings[shops[i]];
                if (b.Locked) { b.SetBubble("lock"); continue; }
                var prod = save.ProductionFor(shops[i]);
                if (prod == null) b.SetBubble(null);
                else if (prod.IsReady) b.SetBubble("sparkle");
                else b.SetBubble("clock");
            }

            // Animal houses.
            bool eggReady = false, chickenHungry = false, milkReady = false, cowHungry = false;
            var chickenDef = GameDB.Animals["chicken"];
            var cowDef = GameDB.Animals["cow"];
            for (int i = 0; i < save.animals.Count; i++)
            {
                var a = save.animals[i];
                if (a.type == "cow")
                {
                    if (a.hasProduct) milkReady = true;
                    else if (!a.IsProducing) cowHungry = true;
                }
                else
                {
                    if (a.hasProduct) eggReady = true;
                    else if (!a.IsProducing) chickenHungry = true;
                }
            }
            buildings["coop"].SetBubble(eggReady ? (chickenDef.productItemId) : (chickenHungry ? chickenDef.feedItemId : null));
            if (buildings["dairy"].Locked) buildings["dairy"].SetBubble("lock");

            // Orders waiting at the truck.
            bool canDeliver = false;
            if (save.orders != null)
            {
                for (int i = 0; i < save.orders.Count; i++)
                {
                    if (Game.CanFulfill(save.orders[i])) { canDeliver = true; break; }
                }
            }
            buildings["truck"].SetBubble(canDeliver ? "sparkle" : null);

            for (int i = 0; i < animals.Count; i++) animals[i].RefreshState(save);
        }

        public void Sparkle(Vector3 pos, Color color, int count = 8)
        {
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Spark");
                go.transform.SetParent(worldRoot, false);
                go.transform.position = pos + new Vector3(UnityEngine.Random.Range(-0.22f, 0.22f), UnityEngine.Random.Range(0.1f, 0.28f), 0f);
                go.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.10f, 0.19f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = i % 3 == 0 ? Art.Icon("star") : Art.Icon("sparkle");
                sr.color = color;
                sr.sortingOrder = 9000;
                var sp = go.AddComponent<WorldSpark>();
                sp.Velocity = new Vector3(UnityEngine.Random.Range(-1.1f, 1.1f), UnityEngine.Random.Range(1.1f, 2.2f), 0f);
                sp.Life = UnityEngine.Random.Range(0.45f, 0.8f);
            }
        }

        // ----------------------------------------------------------------- helpers

        public static int OrderForY(float y)
        {
            return Mathf.Clamp(5400 - Mathf.RoundToInt(y * 100f), 0, 9990);
        }

        static SpriteRenderer AddSprite(Transform parent, string name, Func<Sprite> sprite, Vector3 localPos, int order)
        {
            return AddSprite(parent, name, sprite(), localPos, order);
        }

        static SpriteRenderer AddSprite(Transform parent, string name, Sprite sprite, Vector3 localPos, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        static SpriteRenderer MakeBubble(Transform parent, Vector3 localPos, float scale)
        {
            var root = new GameObject("bubble");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localScale = Vector3.one * scale;

            var bg = root.AddComponent<SpriteRenderer>();
            bg.sprite = Art.Bubble;
            bg.sortingOrder = 8800;

            var iconGo = new GameObject("bubbleIcon");
            iconGo.transform.SetParent(root.transform, false);
            iconGo.transform.localPosition = new Vector3(0f, 0.36f, 0f);
            iconGo.transform.localScale = Vector3.one * 0.40f;
            var icon = iconGo.AddComponent<SpriteRenderer>();
            icon.sortingOrder = 8900;
            return bg;
        }

        static void AddHotspot(GameObject go, Action click, int order, float hoverScale = 1.03f)
        {
            var hs = go.AddComponent<WorldHotspot>();
            hs.Click = click;
            hs.Order = order;
            hs.HoverScale = hoverScale;
            hs.ScaleRoot = go.transform;
        }

        static Sprite _glow;
        static Sprite GlowSprite()
        {
            if (_glow != null) return _glow;
            var p = new Painter(128, 128);
            for (int i = 0; i < 34; i++)
            {
                float t = i / 34f;
                p.Ellipse(64, 64, 64f * (1f - t), 64f * (1f - t), new Color(1f, 1f, 1f, 0.017f));
            }
            _glow = p.ToSprite(128f, new Vector2(.5f, .5f));
            return _glow;
        }

        static Sprite _sea;
        static Sprite SeaSprite()
        {
            if (_sea != null) return _sea;
            var p = new Painter(512, 288);
            Color deep = GameDB.Hex("#1E6F94");
            Color mid = GameDB.Hex("#2E8DB4");
            Color light = GameDB.Hex("#55B7D1");
            for (int y = 0; y < 288; y++)
            {
                float fy = y / 287f;
                Color row = Color.Lerp(deep, mid, Mathf.SmoothStep(0f, 1f, fy));
                for (int x = 0; x < 512; x++)
                {
                    float wave = Mathf.Sin(x * 0.052f + y * 0.14f) * 0.5f + Mathf.Sin(x * 0.014f - y * 0.06f) * 0.5f;
                    Color c = row;
                    if (wave > 0.62f) c = Color.Lerp(row, light, (wave - 0.62f) * 0.45f);
                    if (y % 31 == 0 && wave > 0.5f) c = Color.Lerp(c, light, 0.25f);
                    p.Set(x, y, c);
                }
            }
            _sea = p.ToSprite(32f, new Vector2(.5f, .5f));
            return _sea;
        }

        // ------------------------------------------------------------------- views

        class BuildingView
        {
            public string Id;
            public Transform Root;
            public SpriteRenderer Main;
            public readonly List<SpriteRenderer> All = new List<SpriteRenderer>();
            public SpriteRenderer Bubble;
            public bool Locked;
            public float Height;
            public Vector3 Top;
            SpriteRenderer bubbleIcon;

            public void SetBubble(string icon)
            {
                if (Bubble == null) return;
                if (string.IsNullOrEmpty(icon))
                {
                    Bubble.gameObject.SetActive(false);
                    return;
                }
                Bubble.gameObject.SetActive(true);
                if (bubbleIcon == null) bubbleIcon = Bubble.transform.Find("bubbleIcon")?.GetComponent<SpriteRenderer>();
                if (bubbleIcon != null)
                {
                    bubbleIcon.sprite = Art.Icon(icon);
                    bubbleIcon.enabled = true;
                }
            }
        }

        class FieldView
        {
            public int Index;
            public Transform Root;
            public SpriteRenderer Ground;
            public SpriteRenderer Crop;
            public SpriteRenderer Lock;
            public SpriteRenderer Ready;
            public SpriteRenderer Glow;
            public int GroundOrder;
            public int CropOrder;
            float phase;

            public void Refresh(SaveData save, string selectedSeed, string guide)
            {
                bool unlocked = Index < save.fieldCount;
                var f = save.Field(Index);
                phase = Index * 0.71f;

                if (!unlocked)
                {
                    Ground.sprite = WorldArt.LockedField();
                    Crop.enabled = false;
                    Lock.enabled = true;
                    Ready.enabled = false;
                    Glow.color = new Color(1f, 0.86f, 0.32f, 0f);
                    return;
                }

                Ground.sprite = WorldArt.Field();
                Lock.enabled = false;
                bool showGlow = f.IsEmpty && !string.IsNullOrEmpty(selectedSeed);
                Glow.color = new Color(1f, 0.86f, 0.32f, showGlow ? 0.55f : 0f);

                if (f.IsEmpty)
                {
                    Crop.enabled = false;
                    Ready.enabled = false;
                    return;
                }

                var crop = GameDB.Crop(f.cropId);
                if (crop == null) { Crop.enabled = false; Ready.enabled = false; return; }
                float total = Mathf.Max(1f, (float)(f.readyTicks - f.plantedTicks) / TimeSpan.TicksPerSecond);
                float elapsed = (float)(DateTime.UtcNow.Ticks - f.plantedTicks) / TimeSpan.TicksPerSecond;
                float progress = Mathf.Clamp01(elapsed / total);
                int stage = f.IsReady ? 2 : (progress < 0.36f ? 0 : 1);
                Crop.sprite = WorldArt.CropSprite(f.cropId, stage);
                Crop.enabled = true;
                Crop.transform.localPosition = new Vector3(0f, 0.10f, 0f);
                Crop.transform.localScale = Vector3.one * (f.IsReady ? 1f : 0.92f + progress * 0.08f);
                Ready.enabled = f.IsReady;
                if (f.IsReady)
                {
                    Ready.color = new Color(1f, 0.94f, 0.55f, 1f);
                    Ready.transform.localPosition = new Vector3(0.28f, 0.48f, 0f);
                }
            }

            public void Tick(float t)
            {
                if (Ready != null && Ready.enabled)
                {
                    Ready.color = new Color(1f, 0.94f, 0.55f, 0.65f + Mathf.Sin(t * 3f + phase) * 0.35f);
                }
                if (Glow != null)
                {
                    var c = Glow.color;
                    if (c.a > 0.01f)
                    {
                        c.a = 0.38f + Mathf.Sin(t * 2.8f + phase) * 0.17f;
                        Glow.color = c;
                    }
                }
            }
        }

        class AnimalActor
        {
            public int Index;
            public Transform Root;
            public SpriteRenderer Sr;
            public SpriteRenderer Bubble;
            public Vector3 Home;
            public Vector3 Target;
            public float RangeX, RangeY;
            public float Phase;
            public float NextWander;
            public float BaseScale;
            public int BaseOrder;
            SpriteRenderer bubbleIcon;
            string lastIcon;
            bool worried;
            float lastState = -1;

            public void Tick(WorldView view)
            {
                var p = Root.position;
                if (Time.time >= NextWander)
                {
                    Target = Home + new Vector3(UnityEngine.Random.Range(-RangeX, RangeX), UnityEngine.Random.Range(-RangeY, RangeY), 0f);
                    NextWander = Time.time + UnityEngine.Random.Range(2.4f, 5.5f);
                }
                var delta = Target - p;
                delta.z = 0f;
                if (delta.magnitude > 0.035f)
                {
                    var step = delta.normalized * (0.16f * Time.deltaTime);
                    p += step;
                    if (Mathf.Abs(step.x) > 0.0001f) Sr.flipX = step.x < 0f;
                    p.y += Mathf.Sin(Time.time * 12f + Phase) * 0.0025f;
                }
                else
                {
                    p.y += Mathf.Sin(Time.time * 2.1f + Phase) * 0.0018f;
                }
                p.x = Mathf.Clamp(p.x, Home.x - RangeX - 0.12f, Home.x + RangeX + 0.12f);
                p.y = Mathf.Clamp(p.y, Home.y - RangeY - 0.12f, Home.y + RangeY + 0.12f);
                Root.position = p;
                Sr.sortingOrder = OrderForY(p.y) + 5 + (int)(Mathf.Sin(Phase) * 2);

                if (Bubble != null && Bubble.gameObject.activeSelf)
                {
                    Bubble.transform.localPosition = new Vector3(0f, 1.02f / BaseScale + Mathf.Sin(Time.time * 2.4f + Phase) * 0.03f / BaseScale, 0f);
                }
            }

            public void Refresh(SaveData save)
            {
                RefreshState(save);
            }

            public void RefreshState(SaveData save)
            {
                if (Index >= save.animals.Count) return;
                var a = save.animals[Index];
                var def = GameDB.Animals[a.type];
                if (def == null) return;
                string icon = null;
                if (a.hasProduct) icon = def.productItemId;
                else if (a.IsProducing) icon = "clock";
                else icon = def.feedItemId;

                if (icon == lastIcon) return;
                lastIcon = icon;
                if (Bubble == null) return;
                Bubble.gameObject.SetActive(icon != null);
                if (icon == null) return;
                if (bubbleIcon == null) bubbleIcon = Bubble.transform.Find("bubbleIcon")?.GetComponent<SpriteRenderer>();
                if (bubbleIcon != null)
                {
                    bubbleIcon.sprite = Art.Icon(icon);
                    bubbleIcon.enabled = true;
                    bubbleIcon.color = icon == "clock" ? new Color(0.95f, 0.85f, 0.62f) : Color.white;
                }
            }
        }

        class ButterflyActor
        {
            public Transform Root;
            public Vector3 Anchor;
            public float Radius;
            public float Phase;
        }

        // Small helper components live here so the world file is self contained.
        public class WorldHotspot : MonoBehaviour
        {
            public Action Click;
            public int Order;
            public float HoverScale = 1.03f;
            public Transform ScaleRoot;
            Vector3 baseScale;
            bool hovered;
            bool initialized;

            void Start()
            {
                if (ScaleRoot == null) ScaleRoot = transform;
                baseScale = ScaleRoot.localScale;
                initialized = true;
            }

            public void SetHover(bool on)
            {
                if (!initialized) { baseScale = ScaleRoot != null ? ScaleRoot.localScale : transform.localScale; initialized = true; }
                hovered = on;
            }

            void Update()
            {
                if (ScaleRoot == null) return;
                if (!initialized)
                {
                    baseScale = ScaleRoot.localScale;
                    initialized = true;
                }
                var target = baseScale * (hovered ? HoverScale : 1f);
                ScaleRoot.localScale = Vector3.Lerp(ScaleRoot.localScale, target, 1f - Mathf.Exp(-14f * Time.deltaTime));
            }
        }

        public class PulseAlpha : MonoBehaviour
        {
            public float Speed = 2f;
            public float Min = 0.35f;
            public float Max = 1f;
            SpriteRenderer sr;
            void Awake() { sr = GetComponent<SpriteRenderer>(); }
            void Update()
            {
                if (sr == null) return;
                var c = sr.color;
                c.a = Mathf.Lerp(Min, Max, (Mathf.Sin(Time.time * Speed) + 1f) * 0.5f);
                sr.color = c;
            }
        }

        public class WorldSpark : MonoBehaviour
        {
            public Vector3 Velocity;
            public float Life = 0.6f;
            float age;
            SpriteRenderer sr;
            void Awake() { sr = GetComponent<SpriteRenderer>(); }
            void Update()
            {
                age += Time.deltaTime;
                Velocity += Vector3.down * (2.3f * Time.deltaTime);
                transform.position += Velocity * Time.deltaTime;
                transform.Rotate(0f, 0f, 120f * Time.deltaTime);
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = Mathf.Clamp01(1f - age / Life);
                    sr.color = c;
                }
                if (age >= Life) Destroy(gameObject);
            }
        }
    }
}

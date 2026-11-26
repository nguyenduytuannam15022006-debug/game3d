using System.Collections.Generic;
using UnityEngine;

namespace SunnyFarm
{
    public enum ItemKind { Crop, AnimalProduct, Crafted }

    [System.Serializable]
    public class Ingredient
    {
        public string itemId;
        public int count;
        public Ingredient(string id, int c) { itemId = id; count = c; }
    }

    public class ItemDef
    {
        public string id;
        public string name;
        public ItemKind kind;
        public int sellPrice;
        public int xp;
        public string icon;
        public Color color;
        public string desc;
    }

    public class CropDef
    {
        public string id;
        public string name;
        public int unlockLevel;
        public float growSeconds;
        public int sellPrice;
        public int xp;
        public string icon;
        public Color color;
        public string desc;
    }

    public class RecipeDef
    {
        public string id;
        public string name;
        public string buildingId;
        public int unlockLevel;
        public float seconds;
        public string outputItemId;
        public int outputCount;
        public int xp;
        public string icon;
        public string desc;
        public Ingredient[] ingredients;
    }

    public class AnimalDef
    {
        public string type;
        public string name;
        public string feedItemId;
        public int feedCount;
        public float seconds;
        public string productItemId;
        public int xp;
        public string[] animalNames;
        public string icon;
    }

    public class BuildingDef
    {
        public string id;
        public string name;
        public string desc;
        public int unlockLevel;
        public string icon;

        public BuildingDef(string id, string name, string desc, int unlockLevel, string icon)
        {
            this.id = id; this.name = name; this.desc = desc;
            this.unlockLevel = unlockLevel; this.icon = icon;
        }
    }

    public class QuestDef
    {
        public string title;
        public string text;
        public string metric;
        public int target;
        public int coinReward;
        public int xpReward;
        public string guide;     // field, truck, coop, windmill, expansion
        public string guideLabel;

        public QuestDef(string title, string text, string metric, int target, int coins, int xp, string guide, string guideLabel)
        {
            this.title = title; this.text = text; this.metric = metric; this.target = target;
            coinReward = coins; xpReward = xp; this.guide = guide; this.guideLabel = guideLabel;
        }
    }

    public static class GameDB
    {
        public const string MetricWheatPlanted = "wheatPlanted";
        public const string MetricWheatHarvested = "wheatHarvested";
        public const string MetricOrders = "orders";
        public const string MetricFeeds = "feeds";
        public const string MetricCrafts = "crafts";
        public const string MetricFields = "fields";

        public static readonly Dictionary<string, ItemDef> Items = new Dictionary<string, ItemDef>();
        public static readonly List<ItemDef> AllItems = new List<ItemDef>();
        public static readonly List<CropDef> Crops = new List<CropDef>();
        public static readonly Dictionary<string, CropDef> CropById = new Dictionary<string, CropDef>();
        public static readonly List<RecipeDef> Recipes = new List<RecipeDef>();
        public static readonly Dictionary<string, List<RecipeDef>> RecipesByBuilding = new Dictionary<string, List<RecipeDef>>();
        public static readonly Dictionary<string, BuildingDef> Buildings = new Dictionary<string, BuildingDef>();
        public static readonly Dictionary<string, AnimalDef> Animals = new Dictionary<string, AnimalDef>();
        public static readonly List<QuestDef> Quests = new List<QuestDef>();

        public static readonly string[] Customers = {
            "Bác Tư", "Cô Hoa", "Anh Minh", "Chị Lan", "Bà Năm", "Chú Bảy", "Bé Na", "Ông Sáu", "Cô Thảo", "Bác Hùng"
        };

        static GameDB()
        {
            // ---------- Items ----------
            AddItem("wheat", "Lúa mì", ItemKind.Crop, 4, 2, "wheat", "#F4C94B", "Hạt lúa vàng óng, nguyên liệu của bao món ngon.");
            AddItem("corn", "Ngô", ItemKind.Crop, 6, 3, "corn", "#F7C93C", "Bắp ngô ngọt, món khoái khẩu của bò.");
            AddItem("carrot", "Cà rốt", ItemKind.Crop, 9, 4, "carrot", "#F08A3C", "Cà rốt giòn tan, tốt cho sức khỏe.");
            AddItem("tomato", "Cà chua", ItemKind.Crop, 14, 6, "tomato", "#E9573F", "Cà chua đỏ mọng, thơm ngon.");
            AddItem("strawberry", "Dâu tây", ItemKind.Crop, 20, 8, "strawberry", "#E74364", "Dâu tây ngọt lịm, hái tay.");
            AddItem("pumpkin", "Bí ngô", ItemKind.Crop, 30, 12, "pumpkin", "#F19827", "Bí ngô khổng lồ cho lễ hội.");
            AddItem("egg", "Trứng gà", ItemKind.AnimalProduct, 8, 4, "egg", "#FFF6DF", "Trứng gà tươi mỗi sáng.");
            AddItem("milk", "Sữa bò", ItemKind.AnimalProduct, 12, 5, "milk", "#F4FAFF", "Sữa bò sạch, béo ngậy.");
            AddItem("flour", "Bột mì", ItemKind.Crafted, 18, 6, "flour", "#F2E4C4", "Bột mì xay mịn từ cối xay gió.");
            AddItem("bread", "Bánh mì", ItemKind.Crafted, 36, 8, "bread", "#C98A45", "Bánh mì nướng thơm giòn.");
            AddItem("butter", "Bơ", ItemKind.Crafted, 26, 7, "butter", "#FFD45E", "Bơ vàng mịn từ sữa tươi.");
            AddItem("cheese", "Phô mai", ItemKind.Crafted, 46, 10, "cheese", "#F6C94C", "Phô mai thơm lừng, đậm vị.");
            AddItem("cookie", "Bánh quy", ItemKind.Crafted, 70, 12, "cookie", "#C7803F", "Bánh quy bơ giòn rụm.");

            // ---------- Crops ----------
            AddCrop("wheat", "Lúa mì", 1, 25f, 4, 2, "wheat", "#F4C94B", "Nhanh lớn, dễ trồng. Hạt lúa dùng để xay bột và cho gà ăn.");
            AddCrop("corn", "Ngô", 1, 45f, 6, 3, "corn", "#F7C93C", "Bắp ngô ngọt, là thức ăn yêu thích của bò.");
            AddCrop("carrot", "Cà rốt", 2, 65f, 9, 4, "carrot", "#F08A3C", "Củ cà rốt giòn ngọt, bán được giá.");
            AddCrop("tomato", "Cà chua", 3, 90f, 14, 6, "tomato", "#E9573F", "Cà chua mọng nước, thích hợp làm xốt.");
            AddCrop("strawberry", "Dâu tây", 4, 130f, 20, 8, "strawberry", "#E74364", "Quả dâu đỏ mọng, khách rất thích.");
            AddCrop("pumpkin", "Bí ngô", 5, 180f, 30, 12, "pumpkin", "#F19827", "Bí ngô to tròn, giá trị cao.");

            // ---------- Animals ----------
            Animals["chicken"] = new AnimalDef {
                type = "chicken", name = "Gà mái", feedItemId = "wheat", feedCount = 1,
                seconds = 20f, productItemId = "egg", xp = 3, icon = "chicken",
                animalNames = new[] { "Mái Mơ", "Mái Tía", "Mái Bông", "Mái Nâu", "Mái Vàng", "Mái Hồng" }
            };
            Animals["cow"] = new AnimalDef {
                type = "cow", name = "Bò sữa", feedItemId = "corn", feedCount = 1,
                seconds = 40f, productItemId = "milk", xp = 5, icon = "cow",
                animalNames = new[] { "Bò Sữa", "Bò Vàng", "Bò Khoang" }
            };

            // ---------- Recipes ----------
            AddRecipe("flour", "Bột mì", "windmill", 1, 30f, "flour", 1, 4, "flour",
                "Xay hạt lúa mì thành bột mịn.", new[] { new Ingredient("wheat", 2) });
            AddRecipe("bread", "Bánh mì", "bakery", 2, 35f, "bread", 1, 6, "bread",
                "Nướng bánh mì vàng giòn từ bột mì.", new[] { new Ingredient("flour", 2) });
            AddRecipe("cookie", "Bánh quy", "bakery", 3, 60f, "cookie", 1, 10, "cookie",
                "Bánh quy bơ thơm lừng, khách sành ăn rất chuộng.", new[] { new Ingredient("flour", 1), new Ingredient("egg", 1), new Ingredient("butter", 1) });
            AddRecipe("butter", "Bơ", "dairy", 3, 30f, "butter", 1, 6, "butter",
                "Đánh sữa tươi thành bơ vàng mịn.", new[] { new Ingredient("milk", 2) });
            AddRecipe("cheese", "Phô mai", "dairy", 4, 55f, "cheese", 1, 10, "cheese",
                "Ủ sữa thành phô mai đậm đà.", new[] { new Ingredient("milk", 3) });

            // ---------- Buildings ----------
            AddBuilding("house", "Nhà Nông Trại", "Nơi bác nông dân nghỉ ngơi và ghi lại thành tích.", 1, "house");
            AddBuilding("barn", "Kho Nông Sản", "Cất giữ nông sản và thành quả lao động.", 1, "barn");
            AddBuilding("silo", "Xi-lô", "Kho chứa thóc và hạt giống.", 1, "silo");
            AddBuilding("coop", "Chuồng Gà", "Cho gà ăn lúa mì để nhận trứng tươi.", 1, "chicken");
            AddBuilding("cowpen", "Chuồng Bò", "Cho bò ăn ngô để nhận sữa.", 2, "cow");
            AddBuilding("windmill", "Cối Xay Gió", "Xay lúa mì thành bột mì.", 1, "windmill");
            AddBuilding("bakery", "Lò Bánh", "Nướng bánh mì và bánh quy từ bột mì.", 2, "bakery");
            AddBuilding("dairy", "Xưởng Sữa", "Làm bơ và phô mai từ sữa tươi.", 3, "dairy");
            AddBuilding("stall", "Quầy Bán Hàng", "Bán nông sản lấy xu, hoặc mở kho để chọn món.", 1, "stall");
            AddBuilding("truck", "Xe Giao Hàng", "Nhận đơn đặt hàng từ khách trong vùng.", 1, "truck");
            AddBuilding("board", "Bảng Đơn Hàng", "Xem các đơn hàng khách đang chờ.", 1, "board");

            // ---------- Quests ----------
            Quests.Add(new QuestDef("Gieo những hạt đầu tiên", "Chọn hạt giống bên dưới rồi trồng 3 ô lúa mì.", MetricWheatPlanted, 3, 40, 10, "field", "Trồng lúa mì"));
            Quests.Add(new QuestDef("Mùa gặt đầu tiên", "Chờ lúa chín và thu hoạch 3 ô lúa mì.", MetricWheatHarvested, 3, 50, 15, "field", "Thu hoạch lúa mì"));
            Quests.Add(new QuestDef("Những vị khách đầu tiên", "Giao 1 đơn hàng cho khách tại xe tải.", MetricOrders, 1, 60, 20, "truck", "Giao đơn hàng"));
            Quests.Add(new QuestDef("Tiếng gà trong sân", "Cho đàn gà ăn lúa mì và thu trứng.", MetricFeeds, 1, 40, 15, "coop", "Cho gà ăn"));
            Quests.Add(new QuestDef("Hương bánh quê", "Xay bột mì tại cối xay gió, rồi nhận bột.", MetricCrafts, 1, 50, 20, "windmill", "Xay bột mì"));
            Quests.Add(new QuestDef("Mở rộng đồng ruộng", "Mua thêm 1 ô đất mới ở cửa hàng.", MetricFields, 1, 80, 25, "expansion", "Mua ô đất"));
        }

        static void AddItem(string id, string name, ItemKind kind, int price, int xp, string icon, string hex, string desc)
        {
            var d = new ItemDef { id = id, name = name, kind = kind, sellPrice = price, xp = xp, icon = icon, color = Hex(hex), desc = desc };
            Items[id] = d;
            AllItems.Add(d);
        }

        static void AddCrop(string id, string name, int unlock, float sec, int price, int xp, string icon, string hex, string desc)
        {
            var c = new CropDef { id = id, name = name, unlockLevel = unlock, growSeconds = sec, sellPrice = price, xp = xp, icon = icon, color = Hex(hex), desc = desc };
            Crops.Add(c);
            CropById[id] = c;
        }

        static void AddRecipe(string id, string name, string building, int unlock, float sec, string output, int count, int xp, string icon, string desc, Ingredient[] ingredients)
        {
            var r = new RecipeDef {
                id = id, name = name, buildingId = building, unlockLevel = unlock, seconds = sec,
                outputItemId = output, outputCount = count, xp = xp, icon = icon, desc = desc, ingredients = ingredients
            };
            Recipes.Add(r);
            if (!RecipesByBuilding.TryGetValue(building, out var list))
            {
                list = new List<RecipeDef>();
                RecipesByBuilding[building] = list;
            }
            list.Add(r);
        }

        static void AddBuilding(string id, string name, string desc, int unlock, string icon)
        {
            Buildings[id] = new BuildingDef(id, name, desc, unlock, icon);
        }

        public static ItemDef Item(string id)
        {
            return Items.TryGetValue(id, out var d) ? d : null;
        }

        public static CropDef Crop(string id)
        {
            return CropById.TryGetValue(id, out var c) ? c : null;
        }

        public static BuildingDef Building(string id)
        {
            return Buildings.TryGetValue(id, out var b) ? b : null;
        }

        public static RecipeDef Recipe(string id)
        {
            for (int i = 0; i < Recipes.Count; i++) if (Recipes[i].id == id) return Recipes[i];
            return null;
        }

        public static int SellPrice(string itemId)
        {
            var item = Item(itemId);
            return item != null ? item.sellPrice : 1;
        }

        public static string ItemName(string itemId)
        {
            var item = Item(itemId);
            return item != null ? item.name : itemId;
        }

        public static int XpToNext(int level)
        {
            return 50 + (level - 1) * 60 + Mathf.Max(0, level - 3) * 40;
        }

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var c)) return c;
            return Color.white;
        }

        public static string ShortTime(float seconds)
        {
            if (seconds < 1f) return "xong";
            if (seconds < 60f) return Mathf.CeilToInt(seconds) + " giây";
            int m = Mathf.FloorToInt(seconds / 60f);
            int s = Mathf.CeilToInt(seconds - m * 60f);
            if (s >= 60) { s = 0; m++; }
            if (m < 60) return m + " phút" + (s > 0 ? " " + s + " giây" : "");
            int h = m / 60; m %= 60;
            return h + " giờ" + (m > 0 ? " " + m + " phút" : "");
        }

        public static string Number(int n)
        {
            return n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", ".");
        }
    }
}

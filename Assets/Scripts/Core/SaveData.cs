using System;
using System.Collections.Generic;
using UnityEngine;

namespace SunnyFarm
{
    [Serializable]
    public class FieldState
    {
        public string cropId = "";
        public long plantedTicks;
        public long readyTicks;

        public bool IsEmpty { get { return string.IsNullOrEmpty(cropId); } }
        public bool IsReady { get { return !IsEmpty && DateTime.UtcNow.Ticks >= readyTicks; } }
    }

    [Serializable]
    public class AnimalState
    {
        public string type = "chicken";
        public long readyTicks;
        public bool hasProduct;

        public bool IsProducing { get { return !hasProduct && readyTicks > 0; } }
    }

    [Serializable]
    public class ProductionState
    {
        public string buildingId;
        public string recipeId;
        public long startedTicks;
        public long readyTicks;
        public bool collected;

        public bool IsReady { get { return DateTime.UtcNow.Ticks >= readyTicks; } }
    }

    [Serializable]
    public class OrderItemState
    {
        public string itemId;
        public int count;
    }

    [Serializable]
    public class OrderState
    {
        public int id;
        public string customer;
        public int avatar;
        public List<OrderItemState> items = new List<OrderItemState>();
        public int coins;
        public int xp;
    }

    [Serializable]
    public class ItemStack
    {
        public string itemId;
        public int count;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int coins = 220;
        public int gems = 20;
        public int level = 1;
        public int xp = 0;
        public int fieldCount = 6;
        public int decorCount = 0;
        public int questStep = 0;
        public bool welcomeShown = false;
        public bool muted = false;
        public long createdTicks = 0;
        public long lastSeenTicks = 0;

        public List<FieldState> fields = new List<FieldState>();
        public List<AnimalState> animals = new List<AnimalState>();
        public List<ItemStack> inventory = new List<ItemStack>();
        public List<ProductionState> productions = new List<ProductionState>();
        public List<OrderState> orders = new List<OrderState>();

        public int statWheatPlanted = 0;
        public int statWheatHarvested = 0;
        public int statOrders = 0;
        public int statFeeds = 0;
        public int statCrafts = 0;
        public int statFieldsBought = 0;
        public int statHarvests = 0;
        public int statGoodsSold = 0;
        public int statCoinsEarned = 0;

        public static SaveData CreateNew()
        {
            var s = new SaveData();
            s.createdTicks = DateTime.UtcNow.Ticks;
            s.lastSeenTicks = s.createdTicks;
            for (int i = 0; i < 9; i++) s.fields.Add(new FieldState());
            for (int i = 0; i < 3; i++) s.animals.Add(new AnimalState { type = "chicken" });
            s.animals.Add(new AnimalState { type = "cow" });
            return s;
        }

        public int Count(string itemId)
        {
            if (inventory == null) return 0;
            for (int i = 0; i < inventory.Count; i++)
                if (inventory[i].itemId == itemId) return inventory[i].count;
            return 0;
        }

        public void AddItem(string itemId, int amount)
        {
            if (amount == 0) return;
            if (inventory == null) inventory = new List<ItemStack>();
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].itemId == itemId)
                {
                    inventory[i].count += amount;
                    if (inventory[i].count <= 0) inventory.RemoveAt(i);
                    return;
                }
            }
            if (amount > 0) inventory.Add(new ItemStack { itemId = itemId, count = amount });
        }

        public bool TryRemove(string itemId, int amount)
        {
            if (Count(itemId) < amount) return false;
            AddItem(itemId, -amount);
            return true;
        }

        public FieldState Field(int index)
        {
            if (fields == null) fields = new List<FieldState>();
            while (fields.Count <= index) fields.Add(new FieldState());
            return fields[index];
        }

        public ProductionState ProductionFor(string buildingId)
        {
            if (productions == null) productions = new List<ProductionState>();
            for (int i = 0; i < productions.Count; i++)
                if (productions[i].buildingId == buildingId) return productions[i];
            return null;
        }

        public int CountAnimals(string type)
        {
            int n = 0;
            if (animals != null)
                for (int i = 0; i < animals.Count; i++) if (animals[i].type == type) n++;
            return n;
        }

        /// <summary>Repairs lists and values after loading an older or partial save.</summary>
        public void Normalize()
        {
            if (fields == null) fields = new List<FieldState>();
            if (animals == null) animals = new List<AnimalState>();
            if (inventory == null) inventory = new List<ItemStack>();
            if (productions == null) productions = new List<ProductionState>();
            if (orders == null) orders = new List<OrderState>();
            fieldCount = Mathf.Clamp(fieldCount, 6, 9);
            while (fields.Count < 9) fields.Add(new FieldState());
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].count < 0) inventory[i].count = 0;
                if (GameDB.Item(inventory[i].itemId) == null)
                {
                    inventory.RemoveAt(i);
                    i--;
                }
            }
            if (animals.Count == 0)
            {
                for (int i = 0; i < 3; i++) animals.Add(new AnimalState { type = "chicken" });
                animals.Add(new AnimalState { type = "cow" });
            }
            if (level < 1) level = 1;
            if (coins < 0) coins = 0;
            if (gems < 0) gems = 0;
            if (questStep < 0) questStep = 0;
            if (createdTicks == 0) createdTicks = DateTime.UtcNow.Ticks;
        }

        public int QuestMetric(string metric)
        {
            switch (metric)
            {
                case GameDB.MetricWheatPlanted: return statWheatPlanted;
                case GameDB.MetricWheatHarvested: return statWheatHarvested;
                case GameDB.MetricOrders: return statOrders;
                case GameDB.MetricFeeds: return statFeeds;
                case GameDB.MetricCrafts: return statCrafts;
                case GameDB.MetricFields: return statFieldsBought;
            }
            return 0;
        }

        public int GetOrderNumber()
        {
            if (orders == null) return 1;
            int max = 0;
            for (int i = 0; i < orders.Count; i++) max = Mathf.Max(max, orders[i].id);
            return max + 1;
        }
    }
}

using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace CoreIgnition
{
    [RequireComponent(typeof(InsightManager))]
    public class ModuleManager : MonoBehaviour
    {
        private InsightManager insightManager;

        // --- STATE ---
        public List<Module> InventoryModules { get; private set; } = new List<Module>();
        public List<Module> EquippedModules { get; private set; } = new List<Module>();
        public int ModuleSlots { get; private set; } = 4;

        // --- CONFIGURATION ---
        public float CraftModuleCost { get; private set; } = 10; // Algorithm cost to craft 1 Module

        void Awake()
        {
            insightManager = GetComponent<InsightManager>();
        }

        // --- PUBLIC METHODS ---

        public float GetTotalBonus(ModuleType type)
        {
            float moduleBonus = EquippedModules.Where(m => m.Type == type).Sum(m => m.Value);
            // Apply Insight synergy bonus if purchased
            if (insightManager.IsUpgradePurchased("PWR_03"))
            {
                moduleBonus *= 1.10f;
            }
            return moduleBonus;
        }

        public Module CraftNewModule()
        {
            // 1. Determine Quality (with Insight milestone bonus)
            ModuleQuality quality;
            float legendaryChance = 0.02f + insightManager.GetLegendaryModuleChanceBonus();
            float random = Random.Range(0f, 1f);

            if (random < legendaryChance) quality = ModuleQuality.Legendary;
            else if (random < 0.10f) quality = ModuleQuality.Epic;
            else if (random < 0.30f) quality = ModuleQuality.Rare;
            else if (random < 0.60f) quality = ModuleQuality.Uncommon;
            else quality = ModuleQuality.Common;

            // 2. Determine Type
            var types = System.Enum.GetValues(typeof(ModuleType));
            ModuleType type = (ModuleType)types.GetValue(Random.Range(0, types.Length));

            // 3. Determine Value
            float baseValue = 0;
            switch (type)
            {
                case ModuleType.CycleOptimizer: baseValue = 0.10f; break;
                case ModuleType.DataMiner: baseValue = 0.10f; break;
                case ModuleType.InsightPredictor: baseValue = 0.05f; break;
                case ModuleType.CoreEfficiency: baseValue = 0.02f; break;
                case ModuleType.ThreadOptimizer: baseValue = 0.05f; break;
            }

            float qualityMultiplier = 1f;
            switch (quality)
            {
                case ModuleQuality.Common: qualityMultiplier = 1f; break;
                case ModuleQuality.Uncommon: qualityMultiplier = 2.5f; break;
                case ModuleQuality.Rare: qualityMultiplier = 6f; break;
                case ModuleQuality.Epic: qualityMultiplier = 15f; break;
                case ModuleQuality.Legendary: qualityMultiplier = 40f; break;
            }

            float finalValue = baseValue * qualityMultiplier;

            // 4. Create and add to inventory
            Module newModule = new Module(type, quality, finalValue);
            InventoryModules.Add(newModule);
            return newModule;
        }

        public bool EquipModule(System.Guid moduleId)
        {
            if (EquippedModules.Count >= ModuleSlots) return false;
            Module moduleToEquip = InventoryModules.FirstOrDefault(m => m.Id == moduleId);
            if (moduleToEquip != null)
            {
                InventoryModules.Remove(moduleToEquip);
                EquippedModules.Add(moduleToEquip);
                return true;
            }
            return false;
        }

        public bool UnequipModule(System.Guid moduleId)
        {
            Module moduleToUnequip = EquippedModules.FirstOrDefault(m => m.Id == moduleId);
            if (moduleToUnequip != null)
            {
                EquippedModules.Remove(moduleToUnequip);
                InventoryModules.Add(moduleToUnequip);
                return true;
            }
            return false;
        }

        public float SellModule(System.Guid moduleId)
        {
            Module moduleToSell = InventoryModules.FirstOrDefault(m => m.Id == moduleId);
            if (moduleToSell != null)
            {
                float sellValue = 0;
                switch (moduleToSell.Quality)
                {
                    case ModuleQuality.Common: sellValue = 50; break;
                    case ModuleQuality.Uncommon: sellValue = 200; break;
                    case ModuleQuality.Rare: sellValue = 1000; break;
                    case ModuleQuality.Epic: sellValue = 5000; break;
                    case ModuleQuality.Legendary: sellValue = 25000; break;
                }

                InventoryModules.Remove(moduleToSell);
                return sellValue;
            }
            return 0;
        }
    }
}

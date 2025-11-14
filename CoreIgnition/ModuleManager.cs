using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace CoreIgnition
{
    public class ModuleManager : MonoBehaviour
    {
        // --- STATE ---
        public List<Module> InventoryModules { get; private set; } = new List<Module>();
        public List<Module> EquippedModules { get; private set; } = new List<Module>();
        public int ModuleSlots { get; private set; } = 4;

        // --- CONFIGURATION ---
        public float CraftModuleCost { get; private set; } = 10; // Algorithm cost to craft 1 Module

        // --- PUBLIC METHODS ---

        // Calculates the total bonus from all equipped modules of a specific type.
        public float GetTotalBonus(ModuleType type)
        {
            return EquippedModules.Where(m => m.Type == type).Sum(m => m.Value);
        }

        // Attempts to craft a new module.
        public Module CraftNewModule()
        {
            // 1. Determine Quality (weighted random)
            ModuleQuality quality;
            float random = Random.Range(0f, 1f);
            if (random < 0.02f) quality = ModuleQuality.Legendary; // 2%
            else if (random < 0.10f) quality = ModuleQuality.Epic;      // 8%
            else if (random < 0.30f) quality = ModuleQuality.Rare;       // 20%
            else if (random < 0.60f) quality = ModuleQuality.Uncommon;  // 30%
            else quality = ModuleQuality.Common;                       // 40%

            // 2. Determine Type (equal chance)
            var types = System.Enum.GetValues(typeof(ModuleType));
            ModuleType type = (ModuleType)types.GetValue(Random.Range(0, types.Length));

            // 3. Determine Value based on Quality and Type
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

        // Attempts to equip a module from the inventory.
        public bool EquipModule(System.Guid moduleId)
        {
            if (EquippedModules.Count >= ModuleSlots)
            {
                return false; // No empty slots
            }

            Module moduleToEquip = InventoryModules.FirstOrDefault(m => m.Id == moduleId);
            if (moduleToEquip != null)
            {
                InventoryModules.Remove(moduleToEquip);
                EquippedModules.Add(moduleToEquip);
                return true;
            }
            return false;
        }

        // Attempts to unequip a module back to the inventory.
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

        // Sells a module from the inventory and returns the amount of Data it was sold for.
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
            return 0; // Return 0 if the module wasn't found
        }
    }
}

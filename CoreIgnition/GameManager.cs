using UnityEngine;
using System.Collections.Generic; // Required for Lists
using System.Linq; // Required for LINQ queries like Sum()

namespace CoreIgnition
{
    public class GameManager : MonoBehaviour
    {
        // --- STAGE 1 RESOURCES ---
        public float Cycles { get; private set; }
        public long Threads { get; private set; }
        public long Cores { get; private set; }

        // --- STAGE 2 RESOURCES ---
        public float Data { get; private set; }
        public float Algorithms { get; private set; }

        // --- COSTS ---
        public float ThreadCost { get; private set; } = 10;
        public float CoreCost { get; private set; } = 100;

        // --- PRODUCTION RATES ---
        private float CyclesPerThreadPerSecond = 1;
        private float ThreadsPerCorePerSecond = 0.1f;
        private float DataPerCorePerSecond = 0.5f; // New: Cores now also generate Data

        // --- MANUAL CLICK ---
        public float ManualProcessPower { get; private set; } = 1;

        // --- UPGRADES ---
        public float ManualProcessUpgradeCost { get; private set; } = 50;
        public float ThreadUpgradeCost { get; private set; } = 250;
        public float CoreUpgradeCost { get; private set; } = 1000;

        public float ThreadProductionMultiplier { get; private set; } = 1.0f;
        public float CoreEfficiencyMultiplier { get; private set; } = 1.0f;

        private float threadProductionProgress = 0;

        // --- STAGE 2: MODULE SYSTEM ---
        public List<Module> InventoryModules { get; private set; } = new List<Module>();
        public List<Module> EquippedModules { get; private set; } = new List<Module>();
        public int ModuleSlots { get; private set; } = 4;

        // --- MODULE CRAFTING COSTS ---
        public float CraftAlgorithmCost { get; private set; } = 1000; // Data cost to make 1 Algorithm
        public float CraftModuleCost { get; private set; } = 10; // Algorithm cost to craft 1 Module

        // --- INITIALIZATION ---
        void Start()
        {
            Cycles = 0;
            Threads = 1;
            Cores = 0;
            Data = 0;
            Algorithms = 0;
        }

        // --- GAME LOOP ---
        void Update()
        {
            float deltaTime = Time.deltaTime;

            // Calculate bonuses from equipped modules
            float cycleBonus = GetTotalBonus(ModuleType.CycleOptimizer);
            float dataBonus = GetTotalBonus(ModuleType.DataMiner);
            float threadBonus = GetTotalBonus(ModuleType.ThreadOptimizer);

            // Production with module bonuses
            Cycles += Threads * CyclesPerThreadPerSecond * ThreadProductionMultiplier * (1 + cycleBonus) * deltaTime;
            Data += Cores * DataPerCorePerSecond * (1 + dataBonus) * deltaTime;

            threadProductionProgress += Cores * ThreadsPerCorePerSecond * CoreEfficiencyMultiplier * (1 + threadBonus) * deltaTime;

            if (threadProductionProgress >= 1)
            {
                long newThreads = (long)Mathf.Floor(threadProductionProgress);
                Threads += newThreads;
                threadProductionProgress -= newThreads;
            }
        }

        #region Module Bonus Calculation
        // Helper function to get the summed bonus for a specific module type
        public float GetTotalBonus(ModuleType type)
        {
            // Using LINQ to find all modules of a certain type and sum their values
            return EquippedModules.Where(m => m.Type == type).Sum(m => m.Value);
        }
        #endregion

        #region Stage 1 Actions (Purchase & Upgrades)
        public void RunProcess()
        {
            Cycles += ManualProcessPower;
        }

        public bool BuyThread()
        {
            if (Cycles >= ThreadCost)
            {
                Cycles -= ThreadCost;
                Threads++;
                ThreadCost *= 1.15f;
                return true;
            }
            return false;
        }

        public bool BuyCore()
        {
            float coreCostReduction = GetTotalBonus(ModuleType.CoreEfficiency);
            float finalCost = CoreCost * (1 - coreCostReduction); // Apply discount
            if (Cycles >= finalCost)
            {
                Cycles -= finalCost;
                Cores++;
                CoreCost *= 1.20f;
                return true;
            }
            return false;
        }

        // --- Bulk Purchases with Module Discount ---
        // This calculation is now a loop to correctly apply discounts to each escalating cost step.
        private float CalculateBulkCost(float baseCost, float multiplier, int amount, float discount = 0f)
        {
            float totalCost = 0;
            float currentCost = baseCost;
            for (int i = 0; i < amount; i++)
            {
                totalCost += currentCost * (1 - discount);
                currentCost *= multiplier;
            }
            return totalCost;
        }

        public float GetThreadBulkCost(int amount)
        {
             return CalculateBulkCost(ThreadCost, 1.15f, amount); // No discount for threads in this design
        }

        public float GetCoreBulkCost(int amount)
        {
            float coreCostReduction = GetTotalBonus(ModuleType.CoreEfficiency);
            return CalculateBulkCost(CoreCost, 1.20f, amount, coreCostReduction);
        }

        public bool BuyThreads(int amount)
        {
            float totalCost = GetThreadBulkCost(amount);
            if (Cycles >= totalCost)
            {
                Cycles -= totalCost;
                Threads += amount;
                ThreadCost *= Mathf.Pow(1.15f, amount);
                return true;
            }
            return false;
        }

        public bool BuyCores(int amount)
        {
            float totalCost = GetCoreBulkCost(amount);
            if (Cycles >= totalCost)
            {
                Cycles -= totalCost;
                Cores += amount;
                CoreCost *= Mathf.Pow(1.20f, amount);
                return true;
            }
            return false;
        }

        public bool UpgradeManualProcess()
        {
            if (Cycles >= ManualProcessUpgradeCost)
            {
                Cycles -= ManualProcessUpgradeCost;
                ManualProcessPower *= 1.5f;
                ManualProcessUpgradeCost *= 2.0f;
                return true;
            }
            return false;
        }

        public bool UpgradeThreadProduction()
        {
            if (Cycles >= ThreadUpgradeCost)
            {
                Cycles -= ThreadUpgradeCost;
                ThreadProductionMultiplier += 0.5f;
                ThreadUpgradeCost *= 2.5f;
                return true;
            }
            return false;
        }

        public bool UpgradeCoreEfficiency()
        {
            if (Cycles >= CoreUpgradeCost)
            {
                Cycles -= CoreUpgradeCost;
                CoreEfficiencyMultiplier += 0.5f;
                CoreUpgradeCost *= 3.0f;
                return true;
            }
            return false;
        }
        #endregion

        #region Stage 2 Actions (Modules)

        public bool GenerateAlgorithm()
        {
            if(Data >= CraftAlgorithmCost)
            {
                Data -= CraftAlgorithmCost;
                Algorithms++;
                CraftAlgorithmCost *= 1.05f; // Cost increases slightly
                return true;
            }
            return false;
        }

        public bool CraftModule()
        {
            if (Algorithms >= CraftModuleCost)
            {
                Algorithms -= CraftModuleCost;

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
                switch(type)
                {
                    case ModuleType.CycleOptimizer: baseValue = 0.10f; break; // Base +10%
                    case ModuleType.DataMiner: baseValue = 0.10f; break;      // Base +10%
                    case ModuleType.InsightPredictor: baseValue = 0.05f; break; // Base +5%
                    case ModuleType.CoreEfficiency: baseValue = 0.02f; break;  // Base -2%
                    case ModuleType.ThreadOptimizer: baseValue = 0.05f; break; // Base +5%
                }

                float qualityMultiplier = 1f;
                switch(quality)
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

                return true;
            }
            return false;
        }

        public bool EquipModule(System.Guid moduleId)
        {
            if (EquippedModules.Count < ModuleSlots)
            {
                Module moduleToEquip = InventoryModules.FirstOrDefault(m => m.Id == moduleId);
                if (moduleToEquip != null)
                {
                    InventoryModules.Remove(moduleToEquip);
                    EquippedModules.Add(moduleToEquip);
                    return true;
                }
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

        #endregion
    }
}

using UnityEngine;

namespace CoreIgnition
{
    // GameManager now focuses on core game state and player actions,
    // delegating module-specific logic to the ModuleManager.
    [RequireComponent(typeof(ModuleManager))] // Ensures ModuleManager is on the same GameObject
    public class GameManager : MonoBehaviour
    {
        // --- MODULE MANAGER REFERENCE ---
        public ModuleManager moduleManager { get; private set; }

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
        private float DataPerCorePerSecond = 0.5f;

        // --- MANUAL CLICK ---
        public float ManualProcessPower { get; private set; } = 1;

        // --- UPGRADES ---
        public float ManualProcessUpgradeCost { get; private set; } = 50;
        public float ThreadUpgradeCost { get; private set; } = 250;
        public float CoreUpgradeCost { get; private set; } = 1000;
        public float ThreadProductionMultiplier { get; private set; } = 1.0f;
        public float CoreEfficiencyMultiplier { get; private set; } = 1.0f;
        private float threadProductionProgress = 0;

        // --- STAGE 2 COSTS ---
        public float CraftAlgorithmCost { get; private set; } = 1000;

        // --- INITIALIZATION ---
        void Awake()
        {
            // Get the reference to the ModuleManager on this GameObject
            moduleManager = GetComponent<ModuleManager>();
        }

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

            // Get bonuses by calling the ModuleManager
            float cycleBonus = moduleManager.GetTotalBonus(ModuleType.CycleOptimizer);
            float dataBonus = moduleManager.GetTotalBonus(ModuleType.DataMiner);
            float threadBonus = moduleManager.GetTotalBonus(ModuleType.ThreadOptimizer);

            // Production calculations using bonuses from ModuleManager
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

        #region Actions
        public void RunProcess() => Cycles += ManualProcessPower;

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
            float coreCostReduction = moduleManager.GetTotalBonus(ModuleType.CoreEfficiency);
            float finalCost = CoreCost * (1 - coreCostReduction);
            if (Cycles >= finalCost)
            {
                Cycles -= finalCost;
                Cores++;
                CoreCost *= 1.20f;
                return true;
            }
            return false;
        }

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

        public float GetThreadBulkCost(int amount) => CalculateBulkCost(ThreadCost, 1.15f, amount);
        public float GetCoreBulkCost(int amount)
        {
            float coreCostReduction = moduleManager.GetTotalBonus(ModuleType.CoreEfficiency);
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

        public bool GenerateAlgorithm()
        {
            if (Data >= CraftAlgorithmCost)
            {
                Data -= CraftAlgorithmCost;
                Algorithms++;
                CraftAlgorithmCost *= 1.05f;
                return true;
            }
            return false;
        }

        // Crafting is now delegated to the ModuleManager
        public bool CraftModule()
        {
            if (Algorithms >= moduleManager.CraftModuleCost)
            {
                Algorithms -= moduleManager.CraftModuleCost;
                moduleManager.CraftNewModule(); // GameManager tells ModuleManager to craft
                return true;
            }
            return false;
        }

        // Selling is also delegated
        public void SellModule(System.Guid moduleId)
        {
            float sellValue = moduleManager.SellModule(moduleId);
            Data += sellValue; // Add the returned Data to the player's resources
        }
        #endregion
    }
}

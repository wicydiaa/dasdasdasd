using UnityEngine;

namespace CoreIgnition
{
    // GameManager now also handles the prestige reset mechanic.
    [RequireComponent(typeof(ModuleManager), typeof(InsightManager))] // Ensures all managers are on the same GameObject
    public class GameManager : MonoBehaviour
    {
        // --- MANAGER REFERENCES ---
        public ModuleManager moduleManager { get; private set; }
        public InsightManager insightManager { get; private set; }

        // --- RESOURCES ---
        public float Cycles { get; private set; }
        public long Threads { get; private set; }
        public long Cores { get; private set; }
        public float Data { get; private set; }
        public float Algorithms { get; private set; }

        // --- COSTS & UPGRADES (Initial Values) ---
        private const float INITIAL_THREAD_COST = 10;
        private const float INITIAL_CORE_COST = 100;
        private const float INITIAL_MANUAL_UPGRADE_COST = 50;
        private const float INITIAL_THREAD_UPGRADE_COST = 250;
        private const float INITIAL_CORE_UPGRADE_COST = 1000;
        private const float INITIAL_ALGORITHM_COST = 1000;

        public float ThreadCost { get; private set; }
        public float CoreCost { get; private set; }
        public float ManualProcessUpgradeCost { get; private set; }
        public float ThreadUpgradeCost { get; private set; }
        public float CoreUpgradeCost { get; private set; }
        public float CraftAlgorithmCost { get; private set; }

        // --- PRODUCTION & MANUAL CLICK ---
        private float CyclesPerThreadPerSecond = 1;
        private float ThreadsPerCorePerSecond = 0.1f;
        private float DataPerCorePerSecond = 0.5f;
        public float ManualProcessPower { get; private set; }
        public float ThreadProductionMultiplier { get; private set; }
        public float CoreEfficiencyMultiplier { get; private set; }
        private float threadProductionProgress = 0;

        // --- INITIALIZATION ---
        void Awake()
        {
            moduleManager = GetComponent<ModuleManager>();
            insightManager = GetComponent<InsightManager>();
        }

        void Start()
        {
            // Set up the initial game state
            ResetGameState(isInitialSetup: true);
        }

        // --- PRESTIGE MECHANICS ---

        // Calculates how much Insight will be gained on the next reset.
        public float CalculateInsightGain()
        {
            // Formula: Gain 1 Insight for every 1 Trillion Cycles. (Subject to balancing)
            return Mathf.Floor((float)System.Math.Sqrt(Cycles / 1e12));
        }

        // Resets the game to gain Insight.
        public void PrestigeReset()
        {
            if (CalculateInsightGain() > 0)
            {
                ResetGameState(isInitialSetup: false);
            }
        }

        // Resets all progress, adds insight, and applies start-up bonuses.
        private void ResetGameState(bool isInitialSetup)
        {
            if (!isInitialSetup)
            {
                float insightGained = CalculateInsightGain();
                insightManager.AddInsight(insightGained);
            }

            // Reset resources
            Cycles = 0;
            Data = 0;
            Algorithms = 0;
            threadProductionProgress = 0;

            // Reset costs and multipliers to their initial values
            ThreadCost = INITIAL_THREAD_COST;
            CoreCost = INITIAL_CORE_COST;
            ManualProcessUpgradeCost = INITIAL_MANUAL_UPGRADE_COST;
            ThreadUpgradeCost = INITIAL_THREAD_UPGRADE_COST;
            CraftAlgorithmCost = INITIAL_ALGORITHM_COST;

            ManualProcessPower = 1;
            ThreadProductionMultiplier = 1.0f;

            // Check for the Data Retention upgrade before resetting Core upgrades
            if (!insightManager.IsUpgradePurchased("SPD_03"))
            {
                CoreEfficiencyMultiplier = 1.0f;
                CoreUpgradeCost = INITIAL_CORE_UPGRADE_COST;
            }

            // Apply startup bonuses from Insight upgrades
            Threads = insightManager.IsUpgradePurchased("SPD_01") ? 10 : 1;
            Cores = insightManager.IsUpgradePurchased("SPD_02") ? 1 : 0;

            // Reset the first click flag for the milestone bonus
            firstClickMade = false;
        }

        private float automationTimer = 0f;
        private const float AUTOMATION_INTERVAL = 0.25f; // Run automation 4 times per second

        // --- GAME LOOP ---
        void Update()
        {
            float deltaTime = Time.deltaTime;

            // --- Handle Automation with a Timer ---
            automationTimer += deltaTime;
            if (automationTimer >= AUTOMATION_INTERVAL)
            {
                automationTimer -= AUTOMATION_INTERVAL;
                if (insightManager.IsUpgradePurchased("AUTO_01"))
                {
                    BuyCore();
                }
                if (insightManager.IsUpgradePurchased("AUTO_02"))
                {
                    GenerateAlgorithm();
                }
            }

            // --- Bonus Calculations (now includes Insight bonuses) ---
            float cycleBonus = moduleManager.GetTotalBonus(ModuleType.CycleOptimizer);
            float dataBonus = moduleManager.GetTotalBonus(ModuleType.DataMiner);
            float threadBonus = moduleManager.GetTotalBonus(ModuleType.ThreadOptimizer);

            float cycleMultiplier = insightManager.IsUpgradePurchased("PWR_01") ? 2f : 1f;
            float dataMultiplier = insightManager.IsUpgradePurchased("PWR_02") ? 2f : 1f;

            // --- Production ---
            Cycles += Threads * CyclesPerThreadPerSecond * ThreadProductionMultiplier * (1 + cycleBonus) * cycleMultiplier * deltaTime;
            Data += Cores * DataPerCorePerSecond * (1 + dataBonus) * dataMultiplier * deltaTime;
            threadProductionProgress += Cores * ThreadsPerCorePerSecond * CoreEfficiencyMultiplier * (1 + threadBonus) * deltaTime;

            if (threadProductionProgress >= 1)
            {
                long newThreads = (long)Mathf.Floor(threadProductionProgress);
                Threads += newThreads;
                threadProductionProgress -= newThreads;
            }
        }

        private bool firstClickMade = false;

        #region Actions (unchanged from previous step, but now part of a larger file)

        public void RunProcess()
        {
            float clickPower = ManualProcessPower;
            if (!firstClickMade)
            {
                clickPower *= insightManager.GetFirstClickBonusMultiplier();
                firstClickMade = true;
            }
            Cycles += clickPower;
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

        public bool CraftModule()
        {
            if (Algorithms >= moduleManager.CraftModuleCost)
            {
                Algorithms -= moduleManager.CraftModuleCost;
                moduleManager.CraftNewModule();
                return true;
            }
            return false;
        }

        public void SellModule(System.Guid moduleId)
        {
            float sellValue = moduleManager.SellModule(moduleId);
            Data += sellValue;
        }
        #endregion
    }
}

using UnityEngine;

namespace CoreIgnition
{
    public class GameManager : MonoBehaviour
    {
        // Resources - Using float for Unity compatibility
        public float Cycles { get; private set; }
        public long Threads { get; private set; }
        public long Cores { get; private set; }

        // Costs
        public float ThreadCost { get; private set; } = 10;
        public float CoreCost { get; private set; } = 100;

        // Production rates
        private float CyclesPerThreadPerSecond = 1;
        private float ThreadsPerCorePerSecond = 0.1f;

        // Manual Click Power
        public float ManualProcessPower { get; private set; } = 1;

        // Upgrades
        public float ManualProcessUpgradeCost { get; private set; } = 50;
        public float ThreadUpgradeCost { get; private set; } = 250;
        public float CoreUpgradeCost { get; private set; } = 1000;

        public float ThreadProductionMultiplier { get; private set; } = 1.0f;
        public float CoreEfficiencyMultiplier { get; private set; } = 1.0f;

        private float threadProductionProgress = 0;

        // We can use Awake() or Start() for initialization in Unity
        void Start()
        {
            Cycles = 0;
            Threads = 1; // Start with one thread to generate initial cycles
            Cores = 0;
        }

        // This is called by Unity every frame
        void Update()
        {
            float deltaTime = Time.deltaTime;

            Cycles += Threads * CyclesPerThreadPerSecond * ThreadProductionMultiplier * deltaTime;
            threadProductionProgress += Cores * ThreadsPerCorePerSecond * CoreEfficiencyMultiplier * deltaTime;

            if (threadProductionProgress >= 1)
            {
                long newThreads = (long)Mathf.Floor(threadProductionProgress);
                Threads += newThreads;
                threadProductionProgress -= newThreads;
            }
        }

        // Public functions to be called by UI Buttons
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
            if (Cycles >= CoreCost)
            {
                Cycles -= CoreCost;
                Cores++;
                CoreCost *= 1.20f;
                return true;
            }
            return false;
        }

        // --- Bulk Purchase Methods ---

        private float CalculateBulkCost(float baseCost, float multiplier, int amount)
        {
            // Sum of a geometric series: Cost = baseCost * (multiplier^amount - 1) / (multiplier - 1)
            // This calculates the total cost of buying 'amount' items with an escalating price.
            return baseCost * (Mathf.Pow(multiplier, amount) - 1) / (multiplier - 1);
        }

        public float GetThreadBulkCost(int amount)
        {
            return CalculateBulkCost(ThreadCost, 1.15f, amount);
        }

        public float GetCoreBulkCost(int amount)
        {
            return CalculateBulkCost(CoreCost, 1.20f, amount);
        }

        public bool BuyThreads(int amount)
        {
            float totalCost = GetThreadBulkCost(amount);
            if (Cycles >= totalCost)
            {
                Cycles -= totalCost;
                Threads += amount;
                // Update the cost for the *next* single purchase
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
    }
}

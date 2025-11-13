namespace CoreIgnition
{
    public class GameManager
    {
        // Resources
        public double Cycles { get; private set; }
        public long Threads { get; private set; }
        public long Cores { get; private set; }

        // Costs
        public double ThreadCost { get; private set; } = 10;
        public double CoreCost { get; private set; } = 100;

        // Production rates
        private double CyclesPerThreadPerSecond = 1;
        private double ThreadsPerCorePerSecond = 0.1;

        // Manual Click Power
        public double ManualProcessPower { get; private set; } = 1;

        // Upgrades
        public double ManualProcessUpgradeCost { get; private set; } = 50;
        public double ThreadUpgradeCost { get; private set; } = 250;
        public double CoreUpgradeCost { get; private set; } = 1000;

        public double ThreadProductionMultiplier { get; private set; } = 1.0;
        public double CoreEfficiencyMultiplier { get; private set; } = 1.0;

        private double threadProductionProgress = 0;

        public GameManager()
        {
            Cycles = 0;
            Threads = 1; // Start with one thread to generate initial cycles
            Cores = 0;
        }

        public void RunProcess()
        {
            Cycles += ManualProcessPower;
        }

        public void Update(double deltaTimeInSeconds)
        {
            Cycles += Threads * CyclesPerThreadPerSecond * ThreadProductionMultiplier * deltaTimeInSeconds;
            threadProductionProgress += Cores * ThreadsPerCorePerSecond * CoreEfficiencyMultiplier * deltaTimeInSeconds;

            if (threadProductionProgress >= 1)
            {
                long newThreads = (long)System.Math.Floor(threadProductionProgress);
                Threads += newThreads;
                threadProductionProgress -= newThreads;
            }
        }

        public bool BuyThread()
        {
            if (Cycles >= ThreadCost)
            {
                Cycles -= ThreadCost;
                Threads++;
                ThreadCost *= 1.15;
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
                CoreCost *= 1.20;
                return true;
            }
            return false;
        }

        // Upgrade Methods
        public bool UpgradeManualProcess()
        {
            if (Cycles >= ManualProcessUpgradeCost)
            {
                Cycles -= ManualProcessUpgradeCost;
                ManualProcessPower *= 1.5;
                ManualProcessUpgradeCost *= 2.0;
                return true;
            }
            return false;
        }

        public bool UpgradeThreadProduction()
        {
            if (Cycles >= ThreadUpgradeCost)
            {
                Cycles -= ThreadUpgradeCost;
                ThreadProductionMultiplier += 0.5;
                ThreadUpgradeCost *= 2.5;
                return true;
            }
            return false;
        }

        public bool UpgradeCoreEfficiency()
        {
            if (Cycles >= CoreUpgradeCost)
            {
                Cycles -= CoreUpgradeCost;
                CoreEfficiencyMultiplier += 0.5;
                CoreUpgradeCost *= 3.0;
                return true;
            }
            return false;
        }
    }
}

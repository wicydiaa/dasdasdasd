using System;
using System.Threading;
using System.Diagnostics;

namespace CoreIgnition
{
    class Program
    {
        static void Main(string[] args)
        {
            GameManager gameManager = new GameManager();
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            long lastTimestamp = stopwatch.ElapsedMilliseconds;

            bool running = true;
            while (running)
            {
                long currentTimestamp = stopwatch.ElapsedMilliseconds;
                double deltaTime = (currentTimestamp - lastTimestamp) / 1000.0;
                lastTimestamp = currentTimestamp;

                gameManager.Update(deltaTime);

                // --- UI ---
                Console.Clear();
                Console.WriteLine("--- Core Ignition ---");
                Console.WriteLine($"Cycles: {gameManager.Cycles:F2}");
                Console.WriteLine($"Threads: {gameManager.Threads} (+{gameManager.Threads * gameManager.ThreadProductionMultiplier:F2}/s)");
                Console.WriteLine($"Cores: {gameManager.Cores} (+{gameManager.Cores * gameManager.CoreEfficiencyMultiplier * 0.1:F2} Threads/s)");
                Console.WriteLine("---------------------");
                Console.WriteLine("Buy Units:");
                Console.WriteLine($"1. Buy Thread (Cost: {gameManager.ThreadCost:F2} Cycles)");
                Console.WriteLine($"2. Buy Core (Cost: {gameManager.CoreCost:F2} Cycles)");
                Console.WriteLine("---------------------");
                Console.WriteLine("Upgrades:");
                Console.WriteLine($"3. Manual Process Optimization (Cost: {gameManager.ManualProcessUpgradeCost:F2} Cycles) - Current Power: {gameManager.ManualProcessPower:F2}");
                Console.WriteLine($"4. Thread Optimization (Cost: {gameManager.ThreadUpgradeCost:F2} Cycles) - Current Multiplier: {gameManager.ThreadProductionMultiplier:F2}x");
                Console.WriteLine($"5. Core Efficiency (Cost: {gameManager.CoreUpgradeCost:F2} Cycles) - Current Multiplier: {gameManager.CoreEfficiencyMultiplier:F2}x");
                Console.WriteLine("---------------------");
                Console.WriteLine("Actions:");
                Console.WriteLine("p. Run Process (Manual Click)");
                Console.WriteLine("q. Exit");
                Console.WriteLine("---------------------");
                Console.Write("Choose an action: ");

                // --- Input ---
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    switch (key.KeyChar)
                    {
                        case '1':
                            gameManager.BuyThread();
                            break;
                        case '2':
                            gameManager.BuyCore();
                            break;
                        case '3':
                            gameManager.UpgradeManualProcess();
                            break;
                        case '4':
                            gameManager.UpgradeThreadProduction();
                            break;
                        case '5':
                            gameManager.UpgradeCoreEfficiency();
                            break;
                        case 'p':
                            gameManager.RunProcess();
                            break;
                        case 'q':
                            running = false;
                            break;
                    }
                }

                Thread.Sleep(100);
            }

            Console.WriteLine("Thanks for playing!");
        }
    }
}

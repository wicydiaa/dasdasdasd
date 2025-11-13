using UnityEngine;
using UnityEngine.UI;

namespace CoreIgnition
{
    public class UIManager : MonoBehaviour
    {
        // --- PUBLIC REFERENCES ---
        public GameManager gameManager;

        // --- UI Text Displays ---
        public Text cyclesText;
        public Text threadsText;
        public Text coresText;

        // --- UI Button Texts (to show costs and levels) ---
        // Single Purchase
        public Text threadCostText;
        public Text coreCostText;

        // Bulk Purchase
        public Text threadCost10Text;
        public Text threadCost100Text;
        public Text coreCost10Text;
        public Text coreCost100Text;

        // Upgrades
        public Text manualUpgradeText;
        public Text threadUpgradeText;
        public Text coreUpgradeText;

        void Update()
        {
            if (gameManager == null)
            {
                Debug.LogError("UIManager is missing a reference to the GameManager!");
                return;
            }

            // Update the main resource displays
            cyclesText.text = $"Cycles: {gameManager.Cycles:F2}";
            threadsText.text = $"Threads: {gameManager.Threads} (+{gameManager.Threads * gameManager.ThreadProductionMultiplier:F2}/s)";
            coresText.text = $"Cores: {gameManager.Cores} (+{gameManager.Cores * gameManager.CoreEfficiencyMultiplier * 0.1f:F2} Threads/s)";

            // Update the text on the single purchase buttons
            threadCostText.text = $"Buy 1 Thread\n(Cost: {gameManager.ThreadCost:F2})";
            coreCostText.text = $"Buy 1 Core\n(Cost: {gameManager.CoreCost:F2})";

            // Update the text on the bulk purchase buttons
            threadCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetThreadBulkCost(10):F2})";
            threadCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetThreadBulkCost(100):F2})";
            coreCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetCoreBulkCost(10):F2})";
            coreCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetCoreBulkCost(100):F2})";

            // Update upgrade buttons text
            manualUpgradeText.text = $"Upgrade Manual Process (Power: {gameManager.ManualProcessPower:F2})\n(Cost: {gameManager.ManualProcessUpgradeCost:F2})";
            threadUpgradeText.text = $"Upgrade Threads (Multiplier: {gameManager.ThreadProductionMultiplier:F2}x)\n(Cost: {gameManager.ThreadUpgradeCost:F2})";
            coreUpgradeText.text = $"Upgrade Cores (Multiplier: {gameManager.CoreEfficiencyMultiplier:F2}x)\n(Cost: {gameManager.CoreUpgradeCost:F2})";
        }

        // --- Button OnClick() Events ---

        public void Button_RunProcess() => gameManager.RunProcess();

        // --- Thread Purchase Buttons ---
        public void Button_BuyThread1() => gameManager.BuyThread();
        public void Button_BuyThreads10() => gameManager.BuyThreads(10);
        public void Button_BuyThreads100() => gameManager.BuyThreads(100);

        // --- Core Purchase Buttons ---
        public void Button_BuyCore1() => gameManager.BuyCore();
        public void Button_BuyCores10() => gameManager.BuyCores(10);
        public void Button_BuyCores100() => gameManager.BuyCores(100);

        // --- Upgrade Buttons ---
        public void Button_UpgradeManualProcess() => gameManager.UpgradeManualProcess();
        public void Button_UpgradeThreadProduction() => gameManager.UpgradeThreadProduction();
        public void Button_UpgradeCoreEfficiency() => gameManager.UpgradeCoreEfficiency();
    }
}

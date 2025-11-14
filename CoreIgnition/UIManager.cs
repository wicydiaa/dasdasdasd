using UnityEngine;
using UnityEngine.UI;
using System.Text; // Required for StringBuilder
using System.Linq; // Required for LINQ FirstOrDefault()

namespace CoreIgnition
{
    public class UIManager : MonoBehaviour
    {
        // --- PUBLIC REFERENCES ---
        public GameManager gameManager;

        #region UI Text Displays
        // Stage 1 Resources
        public Text cyclesText;
        public Text threadsText;
        public Text coresText;

        // Stage 2 Resources
        public Text dataText;
        public Text algorithmsText;

        // Purchase Buttons
        public Text threadCostText;
        public Text coreCostText;
        public Text threadCost10Text;
        public Text threadCost100Text;
        public Text coreCost10Text;
        public Text coreCost100Text;

        // Upgrade Buttons
        public Text manualUpgradeText;
        public Text threadUpgradeText;
        public Text coreUpgradeText;

        // Stage 2 Panels
        public Text algorithmCostText;
        public Text moduleCraftCostText;
        public Text equippedModulesText; // For the AI Core display
        public Text inventoryModulesText; // For the Module Inventory display
        #endregion

        // --- GAME LOOP ---
        void Update()
        {
            if (gameManager == null)
            {
                Debug.LogError("UIManager is missing a reference to the GameManager!");
                return;
            }

            // --- Update Resource Displays ---
            cyclesText.text = $"Cycles: {gameManager.Cycles:F2}";
            threadsText.text = $"Threads: {gameManager.Threads} (+{gameManager.Threads * gameManager.ThreadProductionMultiplier * (1 + gameManager.GetTotalBonus(ModuleType.ThreadOptimizer)):F2}/s)";
            coresText.text = $"Cores: {gameManager.Cores} (+{gameManager.Cores * gameManager.CoreEfficiencyMultiplier:F2} Threads/s)"; // Note: This display could be more complex
            dataText.text = $"Data: {gameManager.Data:F2} (+{gameManager.Cores * 0.5f * (1 + gameManager.GetTotalBonus(ModuleType.DataMiner)):F2}/s)";
            algorithmsText.text = $"Algorithms: {gameManager.Algorithms:F0}";

            // --- Update Purchase Button Texts ---
            threadCostText.text = $"Buy 1 Thread\n(Cost: {gameManager.ThreadCost:F2})";
            coreCostText.text = $"Buy 1 Core\n(Cost: {gameManager.CoreCost * (1 - gameManager.GetTotalBonus(ModuleType.CoreEfficiency)):F2})";
            threadCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetThreadBulkCost(10):F2})";
            threadCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetThreadBulkCost(100):F2})";
            coreCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetCoreBulkCost(10):F2})";
            coreCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetCoreBulkCost(100):F2})";

            // --- Update Upgrade Button Texts ---
            manualUpgradeText.text = $"Upgrade Manual Process (Power: {gameManager.ManualProcessPower:F2})\n(Cost: {gameManager.ManualProcessUpgradeCost:F2})";
            threadUpgradeText.text = $"Upgrade Threads (Multiplier: {gameManager.ThreadProductionMultiplier:F2}x)\n(Cost: {gameManager.ThreadUpgradeCost:F2})";
            coreUpgradeText.text = $"Upgrade Cores (Multiplier: {gameManager.CoreEfficiencyMultiplier:F2}x)\n(Cost: {gameManager.CoreUpgradeCost:F2})";

            // --- Update Stage 2 UI Elements ---
            algorithmCostText.text = $"Generate Algorithm\n(Cost: {gameManager.CraftAlgorithmCost:F0} Data)";
            moduleCraftCostText.text = $"Craft Module\n(Cost: {gameManager.CraftModuleCost:F0} Algorithms)";

            // Update Equipped Modules Display (AI Core)
            var equippedBuilder = new StringBuilder();
            equippedBuilder.AppendLine($"AI Çekirdeği ({gameManager.EquippedModules.Count}/{gameManager.ModuleSlots} Yuva Kullanımda)");
            equippedBuilder.AppendLine("----------------------------------------------------");
            for(int i = 0; i < gameManager.ModuleSlots; i++)
            {
                if(i < gameManager.EquippedModules.Count)
                {
                    equippedBuilder.AppendLine($"[ YUVA {i+1} ] {gameManager.EquippedModules[i].GetDescription()}");
                }
                else
                {
                    equippedBuilder.AppendLine($"[ YUVA {i+1} ] --- BOŞ ---");
                }
            }
            equippedModulesText.text = equippedBuilder.ToString();

            // Update Inventory Modules Display
            var inventoryBuilder = new StringBuilder();
            inventoryBuilder.AppendLine($"Envanter ({gameManager.InventoryModules.Count}/100 Dolu)");
            inventoryBuilder.AppendLine("----------------------------------------------------");
            foreach(var module in gameManager.InventoryModules)
            {
                inventoryBuilder.AppendLine(module.GetDescription());
            }
            inventoryModulesText.text = inventoryBuilder.ToString();
        }

        #region Button OnClick() Events

        // --- STAGE 1 ---
        public void Button_RunProcess() => gameManager.RunProcess();
        public void Button_BuyThread1() => gameManager.BuyThread();
        public void Button_BuyThreads10() => gameManager.BuyThreads(10);
        public void Button_BuyThreads100() => gameManager.BuyThreads(100);
        public void Button_BuyCore1() => gameManager.BuyCore();
        public void Button_BuyCores10() => gameManager.BuyCores(10);
        public void Button_BuyCores100() => gameManager.BuyCores(100);
        public void Button_UpgradeManualProcess() => gameManager.UpgradeManualProcess();
        public void Button_UpgradeThreadProduction() => gameManager.UpgradeThreadProduction();
        public void Button_UpgradeCoreEfficiency() => gameManager.UpgradeCoreEfficiency();

        // --- STAGE 2 ---
        public void Button_GenerateAlgorithm() => gameManager.GenerateAlgorithm();
        public void Button_CraftModule() => gameManager.CraftModule();

        // In a real project, you would pass the module's ID from a dynamically created button.
        // For this example, we'll just equip/unequip the first available module.
        public void Button_EquipFirstModule()
        {
            var firstModule = gameManager.InventoryModules.FirstOrDefault();
            if (firstModule != null)
            {
                gameManager.EquipModule(firstModule.Id);
            }
        }

        public void Button_UnequipFirstModule()
        {
            var firstModule = gameManager.EquippedModules.FirstOrDefault();
            if (firstModule != null)
            {
                gameManager.UnequipModule(firstModule.Id);
            }
        }

        #endregion
    }
}

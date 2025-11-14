using UnityEngine;
using UnityEngine.UI;
using System.Text;
using System.Linq;

namespace CoreIgnition
{
    public class UIManager : MonoBehaviour
    {
        // --- PUBLIC REFERENCES ---
        public GameManager gameManager; // The main reference to the game's state
        private ModuleManager moduleManager; // A direct reference for convenience

        void Start()
        {
            // Establish the reference to the ModuleManager through the GameManager
            if (gameManager != null)
            {
                moduleManager = gameManager.moduleManager;
            }
        }

        #region UI Text Displays
        public Text cyclesText, threadsText, coresText, dataText, algorithmsText;
        public Text threadCostText, coreCostText, threadCost10Text, threadCost100Text, coreCost10Text, coreCost100Text;
        public Text manualUpgradeText, threadUpgradeText, coreUpgradeText;
        public Text algorithmCostText, moduleCraftCostText, equippedModulesText, inventoryModulesText;
        #endregion

        // --- GAME LOOP ---
        void Update()
        {
            if (gameManager == null || moduleManager == null)
            {
                Debug.LogError("UIManager is missing a reference to GameManager or ModuleManager!");
                return;
            }

            // --- Update Resource Displays ---
            cyclesText.text = $"Cycles: {gameManager.Cycles:F2}";
            threadsText.text = $"Threads: {gameManager.Threads} (+{gameManager.Threads * gameManager.ThreadProductionMultiplier * (1 + moduleManager.GetTotalBonus(ModuleType.ThreadOptimizer)):F2}/s)";
            coresText.text = $"Cores: {gameManager.Cores}";
            dataText.text = $"Data: {gameManager.Data:F2} (+{gameManager.Cores * 0.5f * (1 + moduleManager.GetTotalBonus(ModuleType.DataMiner)):F2}/s)";
            algorithmsText.text = $"Algorithms: {gameManager.Algorithms:F0}";

            // --- Update Purchase Button Texts ---
            coreCostText.text = $"Buy 1 Core\n(Cost: {gameManager.CoreCost * (1 - moduleManager.GetTotalBonus(ModuleType.CoreEfficiency)):F2})";
            threadCostText.text = $"Buy 1 Thread\n(Cost: {gameManager.ThreadCost:F2})";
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
            moduleCraftCostText.text = $"Craft Module\n(Cost: {moduleManager.CraftModuleCost:F0} Algorithms)";

            // Update Equipped Modules Display (AI Core)
            var equippedBuilder = new StringBuilder();
            equippedBuilder.AppendLine($"AI Çekirdeği ({moduleManager.EquippedModules.Count}/{moduleManager.ModuleSlots} Yuva Kullanımda)");
            equippedBuilder.AppendLine("----------------------------------------------------");
            for (int i = 0; i < moduleManager.ModuleSlots; i++)
            {
                if (i < moduleManager.EquippedModules.Count)
                {
                    equippedBuilder.AppendLine($"[ YUVA {i + 1} ] {moduleManager.EquippedModules[i].GetDescription()}");
                }
                else
                {
                    equippedBuilder.AppendLine($"[ YUVA {i + 1} ] --- BOŞ ---");
                }
            }
            equippedModulesText.text = equippedBuilder.ToString();

            // Update Inventory Modules Display
            var inventoryBuilder = new StringBuilder();
            inventoryBuilder.AppendLine($"Envanter ({moduleManager.InventoryModules.Count}/100 Dolu)");
            inventoryBuilder.AppendLine("----------------------------------------------------");
            foreach (var module in moduleManager.InventoryModules)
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

        public void Button_EquipFirstModule()
        {
            var firstModule = moduleManager.InventoryModules.FirstOrDefault();
            if (firstModule != null)
            {
                moduleManager.EquipModule(firstModule.Id);
            }
        }

        public void Button_UnequipFirstModule()
        {
            var firstModule = moduleManager.EquippedModules.FirstOrDefault();
            if (firstModule != null)
            {
                moduleManager.UnequipModule(firstModule.Id);
            }
        }

        public void Button_SellFirstModule()
        {
            var firstModule = moduleManager.InventoryModules.FirstOrDefault();
            if(firstModule != null)
            {
                gameManager.SellModule(firstModule.Id);
            }
        }
        #endregion
    }
}

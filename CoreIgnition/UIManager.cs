using UnityEngine;
using UnityEngine.UI;
using System.Text;
using System.Linq;

namespace CoreIgnition
{
    public class UIManager : MonoBehaviour
    {
        // --- MANAGER REFERENCES ---
        public GameManager gameManager;
        private ModuleManager moduleManager;
        private InsightManager insightManager;

        #region UI Text Displays
        // --- Resources ---
        public Text cyclesText, threadsText, coresText, dataText, algorithmsText;

        // --- Purchases ---
        public Text threadCostText, coreCostText, threadCost10Text, threadCost100Text, coreCost10Text, coreCost100Text;

        // --- Upgrades ---
        public Text manualUpgradeText, threadUpgradeText, coreUpgradeText;

        // --- Modules ---
        public Text algorithmCostText, moduleCraftCostText, equippedModulesText, inventoryModulesText;

        // --- Insight ---
        public Text insightPointsText;
        public Text prestigeButtonText;
        public Text insightTreeText;
        #endregion

        // --- INITIALIZATION ---
        void Start()
        {
            if (gameManager != null)
            {
                moduleManager = gameManager.moduleManager;
                insightManager = gameManager.insightManager;
            }
        }

        // --- GAME LOOP ---
        void Update()
        {
            if (gameManager == null || moduleManager == null || insightManager == null)
            {
                Debug.LogError("UIManager is missing manager references!");
                return;
            }

            UpdateResourceDisplays();
            UpdatePurchaseButtons();
            UpdateUpgradeButtons();
            UpdateModuleDisplays();
            UpdateInsightDisplays();
        }

        #region UI Update Methods
        private void UpdateResourceDisplays()
        {
            cyclesText.text = $"Cycles: {gameManager.Cycles:F2}";
            threadsText.text = $"Threads: {gameManager.Threads}";
            coresText.text = $"Cores: {gameManager.Cores}";
            dataText.text = $"Data: {gameManager.Data:F2}";
            algorithmsText.text = $"Algorithms: {gameManager.Algorithms:F0}";
        }

        private void UpdatePurchaseButtons()
        {
            threadCostText.text = $"Buy 1 Thread\n(Cost: {gameManager.ThreadCost:F2})";
            coreCostText.text = $"Buy 1 Core\n(Cost: {gameManager.CoreCost * (1 - moduleManager.GetTotalBonus(ModuleType.CoreEfficiency)):F2})";
            threadCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetThreadBulkCost(10):F2})";
            threadCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetThreadBulkCost(100):F2})";
            coreCost10Text.text = $"Buy 10\n(Cost: {gameManager.GetCoreBulkCost(10):F2})";
            coreCost100Text.text = $"Buy 100\n(Cost: {gameManager.GetCoreBulkCost(100):F2})";
        }

        private void UpdateUpgradeButtons()
        {
            manualUpgradeText.text = $"Upgrade Manual Process (Power: {gameManager.ManualProcessPower:F2})\n(Cost: {gameManager.ManualProcessUpgradeCost:F2})";
            threadUpgradeText.text = $"Upgrade Threads (Multiplier: {gameManager.ThreadProductionMultiplier:F2}x)\n(Cost: {gameManager.ThreadUpgradeCost:F2})";
            coreUpgradeText.text = $"Upgrade Cores (Multiplier: {gameManager.CoreEfficiencyMultiplier:F2}x)\n(Cost: {gameManager.CoreUpgradeCost:F2})";
        }

        private void UpdateModuleDisplays()
        {
            algorithmCostText.text = $"Generate Algorithm\n(Cost: {gameManager.CraftAlgorithmCost:F0} Data)";
            moduleCraftCostText.text = $"Craft Module\n(Cost: {moduleManager.CraftModuleCost:F0} Algorithms)";

            var equippedBuilder = new StringBuilder();
            equippedBuilder.AppendLine($"AI Çekirdeği ({moduleManager.EquippedModules.Count}/{moduleManager.ModuleSlots} Yuva)");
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

            var inventoryBuilder = new StringBuilder();
            inventoryBuilder.AppendLine($"Envanter ({moduleManager.InventoryModules.Count}/100)");
            inventoryBuilder.AppendLine("----------------------------------------------------");
            foreach (var module in moduleManager.InventoryModules)
            {
                inventoryBuilder.AppendLine(module.GetDescription());
            }
            inventoryModulesText.text = inventoryBuilder.ToString();
        }

        private void UpdateInsightDisplays()
        {
            insightPointsText.text = $"Insight: {insightManager.CurrentInsight:F0} (Total: {insightManager.TotalInsightGained:F0})";
            prestigeButtonText.text = $"PRESTIGE\nGain {gameManager.CalculateInsightGain():F0} Insight";

            var treeBuilder = new StringBuilder();
            treeBuilder.AppendLine("--- INSIGHT TREE ---");
            foreach (var upgrade in insightManager.UpgradeTree.Values.OrderBy(u => u.Path).ThenBy(u => u.Cost))
            {
                string status = insightManager.IsUpgradePurchased(upgrade.Id) ? "[PURCHASED]" : $"({upgrade.Cost} Insight)";
                string prereq = insightManager.HasPrerequisites(upgrade.Id) ? "" : "[LOCKED]";
                treeBuilder.AppendLine($"{upgrade.Name} - {status} {prereq}");
            }
            insightTreeText.text = treeBuilder.ToString();
        }
        #endregion

        #region Button OnClick() Events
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
        public void Button_GenerateAlgorithm() => gameManager.GenerateAlgorithm();
        public void Button_CraftModule() => gameManager.CraftModule();
        public void Button_PrestigeReset() => gameManager.PrestigeReset();

        public void Button_EquipFirstModule()
        {
            var firstModule = moduleManager.InventoryModules.FirstOrDefault();
            if (firstModule != null) moduleManager.EquipModule(firstModule.Id);
        }

        public void Button_UnequipFirstModule()
        {
            var firstModule = moduleManager.EquippedModules.FirstOrDefault();
            if (firstModule != null) moduleManager.UnequipModule(firstModule.Id);
        }

        public void Button_SellFirstModule()
        {
            var firstModule = moduleManager.InventoryModules.FirstOrDefault();
            if(firstModule != null) gameManager.SellModule(firstModule.Id);
        }

        public void Button_PurchaseInsight(string upgradeId) => insightManager.PurchaseUpgrade(upgradeId);
        #endregion
    }
}

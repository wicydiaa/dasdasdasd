using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace CoreIgnition
{
    public class InsightManager : MonoBehaviour
    {
        // --- STATE ---
        public float CurrentInsight { get; private set; }
        public float TotalInsightGained { get; private set; }
        public HashSet<string> PurchasedUpgrades { get; private set; } = new HashSet<string>();

        // --- THE UPGRADE TREE ---
        // In a real game, this might be loaded from a config file (like JSON).
        public Dictionary<string, InsightUpgrade> UpgradeTree { get; private set; } = new Dictionary<string, InsightUpgrade>();

        void Awake()
        {
            InitializeUpgradeTree();
        }

        private void InitializeUpgradeTree()
        {
            // --- Path of Speed ---
            UpgradeTree.Add("SPD_01", new InsightUpgrade("SPD_01", "Initial Boost", "Start with 10 Threads on reset.", InsightPath.PathOfTheMachine, 1));
            UpgradeTree.Add("SPD_02", new InsightUpgrade("SPD_02", "Core Startup", "Start with 1 Core on reset.", InsightPath.PathOfTheMachine, 5, new List<string> { "SPD_01" }));
            UpgradeTree.Add("SPD_03", new InsightUpgrade("SPD_03", "Data Retention", "Keep Data-related upgrades on reset.", InsightPath.PathOfTheMachine, 20, new List<string> { "SPD_02" }));

            // --- Path of Power ---
            UpgradeTree.Add("PWR_01", new InsightUpgrade("PWR_01", "Cycle Amplification", "All Cycle production is permanently doubled.", InsightPath.PathOfTheArchitect, 2));
            UpgradeTree.Add("PWR_02", new InsightUpgrade("PWR_02", "Data Fortification", "All Data production is permanently doubled.", InsightPath.PathOfTheArchitect, 10, new List<string> { "PWR_01" }));
            UpgradeTree.Add("PWR_03", new InsightUpgrade("PWR_03", "Module Synergy", "All module bonuses are increased by 10%.", InsightPath.PathOfTheArchitect, 50, new List<string> { "PWR_02" }));

            // --- Path of Automation ---
            UpgradeTree.Add("AUTO_01", new InsightUpgrade("AUTO_01", "Core Automation", "Automatically purchases Cores when affordable.", InsightPath.PathOfTheSingularity, 15));
            UpgradeTree.Add("AUTO_02", new InsightUpgrade("AUTO_02", "Algorithm Automation", "Automatically generates Algorithms when affordable.", InsightPath.PathOfTheSingularity, 40, new List<string> { "AUTO_01" }));
        }

        // --- CORE LOGIC ---

        public void AddInsight(float amount)
        {
            CurrentInsight += amount;
            TotalInsightGained += amount;
        }

        public bool CanAfford(string upgradeId)
        {
            return UpgradeTree.ContainsKey(upgradeId) && CurrentInsight >= UpgradeTree[upgradeId].Cost;
        }

        public bool HasPrerequisites(string upgradeId)
        {
            if (!UpgradeTree.ContainsKey(upgradeId)) return false;

            var prerequisites = UpgradeTree[upgradeId].Prerequisites;
            // Check if every prerequisite in the list has been purchased.
            return prerequisites.All(prereqId => PurchasedUpgrades.Contains(prereqId));
        }

        public bool PurchaseUpgrade(string upgradeId)
        {
            if (PurchasedUpgrades.Contains(upgradeId) || !CanAfford(upgradeId) || !HasPrerequisites(upgradeId))
            {
                return false;
            }

            CurrentInsight -= UpgradeTree[upgradeId].Cost;
            PurchasedUpgrades.Add(upgradeId);
            return true;
        }

        public bool IsUpgradePurchased(string upgradeId)
        {
            return PurchasedUpgrades.Contains(upgradeId);
        }

        // --- MILESTONE BONUSES ---
        // These are checked and applied by other managers based on TotalInsightGained.

        public float GetLegendaryModuleChanceBonus()
        {
            if (TotalInsightGained >= 1_000_000) return 0.01f; // +1% chance
            return 0f;
        }

        public float GetFirstClickBonusMultiplier()
        {
            if (TotalInsightGained >= 1_000) return 100f;
            return 1f;
        }
    }
}

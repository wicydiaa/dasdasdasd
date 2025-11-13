using UnityEngine;
using UnityEngine.UI; // Required for UI elements like Text and Button
// If you are using TextMeshPro, you would use: using TMPro;

namespace CoreIgnition
{
    public class UIManager : MonoBehaviour
    {
        // --- PUBLIC REFERENCES ---
        // Drag your GameManager object here in the Unity Inspector
        public GameManager gameManager;

        // --- UI Text Displays ---
        // Drag your Text UI elements here from the hierarchy
        public Text cyclesText;
        public Text threadsText;
        public Text coresText;

        // --- UI Button Texts (to show costs and levels) ---
        public Text threadCostText;
        public Text coreCostText;
        public Text manualUpgradeText;
        public Text threadUpgradeText;
        public Text coreUpgradeText;

        // Update is called once per frame
        void Update()
        {
            // Ensure the gameManager reference is set before trying to access it
            if (gameManager == null)
            {
                Debug.LogError("UIManager is missing a reference to the GameManager!");
                return;
            }

            // Update the main resource displays
            cyclesText.text = $"Cycles: {gameManager.Cycles:F2}";
            threadsText.text = $"Threads: {gameManager.Threads} (+{gameManager.Threads * gameManager.ThreadProductionMultiplier:F2}/s)";
            coresText.text = $"Cores: {gameManager.Cores} (+{gameManager.Cores * gameManager.CoreEfficiencyMultiplier * 0.1f:F2} Threads/s)";

            // Update the text on the buttons to show current costs and levels
            threadCostText.text = $"Buy Thread\n(Cost: {gameManager.ThreadCost:F2})";
            coreCostText.text = $"Buy Core\n(Cost: {gameManager.CoreCost:F2})";
            manualUpgradeText.text = $"Upgrade Manual Process (Power: {gameManager.ManualProcessPower:F2})\n(Cost: {gameManager.ManualProcessUpgradeCost:F2})";
            threadUpgradeText.text = $"Upgrade Threads (Multiplier: {gameManager.ThreadProductionMultiplier:F2}x)\n(Cost: {gameManager.ThreadUpgradeCost:F2})";
            coreUpgradeText.text = $"Upgrade Cores (Multiplier: {gameManager.CoreEfficiencyMultiplier:F2}x)\n(Cost: {gameManager.CoreUpgradeCost:F2})";

        }

        // --- PUBLIC METHODS FOR BUTTON OnClick() EVENTS ---
        // In the Unity Inspector, for each button's OnClick() event:
        // 1. Drag the object with this UIManager script into the slot.
        // 2. From the dropdown, select "UIManager" -> the name of the function you want to call.

        public void Button_RunProcess()
        {
            gameManager.RunProcess();
        }

        public void Button_BuyThread()
        {
            gameManager.BuyThread();
        }

        public void Button_BuyCore()
        {
            gameManager.BuyCore();
        }

        public void Button_UpgradeManualProcess()
        {
            gameManager.UpgradeManualProcess();
        }

        public void Button_UpgradeThreadProduction()
        {
            gameManager.UpgradeThreadProduction();
        }

        public void Button_UpgradeCoreEfficiency()
        {
            gameManager.UpgradeCoreEfficiency();
        }
    }
}

using System;

namespace CoreIgnition
{
    // Enum to define the rarity of a module
    public enum ModuleQuality
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    // Enum to define the type of bonus a module provides
    public enum ModuleType
    {
        CycleOptimizer,     // Increases Cycles per second
        DataMiner,          // Increases Data per second
        InsightPredictor,   // Increases Insight gain on prestige
        CoreEfficiency,     // Reduces the cost of Cores
        ThreadOptimizer     // Increases Thread production (added for variety, matches user UI example)
    }

    // The main class representing a single module
    [Serializable] // This makes it visible in the Unity Inspector and allows it to be saved
    public class Module
    {
        public ModuleType Type { get; private set; }
        public ModuleQuality Quality { get; private set; }
        public float Value { get; private set; } // The actual bonus value (e.g., 0.25 for +25%)

        // A unique identifier for managing modules in lists
        public Guid Id { get; private set; }

        public Module(ModuleType type, ModuleQuality quality, float value)
        {
            Id = Guid.NewGuid();
            Type = type;
            Quality = quality;
            Value = value;
        }

        // Helper method to get a descriptive name for the module
        public string GetDescription()
        {
            string qualityStr = $"[{Quality.ToString().ToUpper()}]";
            string typeStr = "";
            string valueStr = "";

            switch (Type)
            {
                case ModuleType.CycleOptimizer:
                    typeStr = "Cycle Optimizer";
                    valueStr = $"+{Value * 100:F0}% C/s";
                    break;
                case ModuleType.DataMiner:
                    typeStr = "Data Miner";
                    valueStr = $"+{Value * 100:F0}% Data/s";
                    break;
                case ModuleType.InsightPredictor:
                    typeStr = "Insight Predictor";
                    valueStr = $"+{Value * 100:F0}% Insight";
                    break;
                case ModuleType.CoreEfficiency:
                    typeStr = "Core Efficiency";
                    valueStr = $"-{Value * 100:F0}% Core Cost";
                    break;
                case ModuleType.ThreadOptimizer:
                    typeStr = "Thread Optimizer";
                    valueStr = $"+{Value * 100:F0}% T/s";
                    break;
            }

            return $"{qualityStr} {typeStr} {valueStr}";
        }
    }
}

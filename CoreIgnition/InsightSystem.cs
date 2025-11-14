using System.Collections.Generic;

namespace CoreIgnition
{
    // Defines the different categories for Insight upgrades.
    public enum InsightPath
    {
        PathOfTheMachine, // Corresponds to "Path of Speed" - faster restarts
        PathOfTheArchitect, // Corresponds to "Path of Power" - better multipliers
        PathOfTheSingularity // Corresponds to "Path of Automation" - more automation
    }

    // A class to define a single upgrade in the Insight tree.
    public class InsightUpgrade
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public InsightPath Path { get; }
        public int Cost { get; }

        // Prerequisite: a list of upgrade IDs that must be purchased before this one.
        public List<string> Prerequisites { get; }

        public InsightUpgrade(string id, string name, string description, InsightPath path, int cost, List<string> prerequisites = null)
        {
            Id = id;
            Name = name;
            Description = description;
            Path = path;
            Cost = cost;
            Prerequisites = prerequisites ?? new List<string>();
        }
    }
}

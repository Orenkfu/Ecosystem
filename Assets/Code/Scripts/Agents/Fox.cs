using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents.Actions;
using Ecosystem.Genetics;
using Ecosystem.Species;

namespace Ecosystem.Agents
{
    public class Fox : Agent
    {
        public Fox(SpeciesDefinition species, DNA dna, Sex sex, Vector3 position)
            : base(species, dna, sex, position, BuildBehavior()) { }

        private static BehaviorController BuildBehavior() =>
            new BehaviorController(new List<IAction>
            {
                new Hunt(),        // up to 0.90 — hunger (rabbits)
                new SeekWater(),   // up to 0.95 — thirst
                new SleepAction(), // up to 0.70 — fatigue
                new SeekMate(),    // up to 0.60 — reproduction (males only)
                new Wander(),      // 0.05       — default
            });
    }
}

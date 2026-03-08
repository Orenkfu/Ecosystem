using System.Collections.Generic;
using UnityEngine;
using Ecosystem.Agents.Actions;
using Ecosystem.Genetics;
using Ecosystem.Species;

namespace Ecosystem.Agents
{
    public class Rabbit : Agent
    {
        public Rabbit(SpeciesDefinition species, DNA dna, Sex sex, Vector3 position)
            : base(species, dna, sex, position, BuildBehavior()) { }

        private static BehaviorController BuildBehavior() =>
            new BehaviorController(new List<IAction>
            {
                new Flee(),        // up to 1.0  — predator nearby
                new SeekWater(),   // up to 0.95 — thirst
                new SeekFood(),    // up to 0.90 — hunger (grass)
                new SleepAction(), // up to 0.70 — fatigue
                new SeekMate(),    // up to 0.60 — reproduction (males only scores > 0)
                new Wander(),      // 0.05       — default
            });
    }
}
